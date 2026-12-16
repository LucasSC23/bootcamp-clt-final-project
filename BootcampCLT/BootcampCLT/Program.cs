using BootcampCLT.Application;
using BootcampCLT.Application.Policies;
using BootcampCLT.Exceptions;
using BootcampCLT.Infrastructure;
using BootcampCLT.Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;


var builder = WebApplication.CreateBuilder(args);

// Configura el logging estructurado.
builder.Services.AddSerilog((services, configuration) =>
{
    configuration
        .MinimumLevel.Information()
        .MinimumLevel.Override(
            "Microsoft", LogEventLevel.Warning)
        .Enrich.FromLogContext()
        .Enrich.WithProperty(
            "Application", "InventoryAPI")
        .Enrich.WithProperty(
            "Environment", builder.Environment.EnvironmentName)
        .WriteTo.Console();

    // Envia los registros a Seq si esta configurado.
    var seqUrl = builder.Configuration["Seq:ServerUrl"];

    if (!string.IsNullOrWhiteSpace(seqUrl))
    {
        configuration.WriteTo.Seq(seqUrl);
    }
});

// Registra los controladores.
builder.Services.AddControllers();

// Configura OpenAPI.
builder.Services.AddOpenApi();

// Registra el manejo global de excepciones.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Registra las capas de nuestra arquitectura.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Obtiene el stock minimo desde la configuracion.
var minimumStock = builder.Configuration
    .GetValue<int?>("Inventory:MinimumStock")
    ?? throw new InvalidOperationException(
        "Minimum stock is not configured.");

// Registra la politica mediante inyeccion de dependencias.
builder.Services.AddSingleton(
    (IStockPolicy)new StockPolicy(minimumStock));


// Verifica la disponibilidad de PostgreSQL
// y comprueba que exista la tabla Products.
builder.Services.AddHealthChecks()
    .AddDbContextCheck<InventoryDbContext>(
        name: "postgresql",
        tags: new[] { "ready" },
        customTestQuery: async (db, cancellationToken) =>
        {
            await db.Products.AnyAsync(cancellationToken);
            return true;
        });

var app = builder.Build();

// Usa un identificador generado por el servidor para relacionar logs y respuestas.
app.Use(async (context, next) =>
{
    var correlationId = context.TraceIdentifier;
    context.Response.Headers["X-Correlation-ID"] = correlationId;
    using (Serilog.Context.LogContext.PushProperty("CorrelationId", correlationId))
        await next(context);
});

// Clasifica las peticiones HTTP según su resultado.
app.UseSerilogRequestLogging(options =>
{
    options.GetLevel = (context, elapsed, exception) =>
    {
        // Errores internos del servidor.
        if (exception is not null || context.Response.StatusCode >= 500)
            return LogEventLevel.Error;

        // Errores de validacion o peticiones incorrectas.
        if (context.Response.StatusCode >= 400)
            return LogEventLevel.Warning;

        // Peticiones exitosas.
        return LogEventLevel.Information;
    };
});
// Captura las excepciones de manera centralizada.
app.UseExceptionHandler();

// Genera respuestas estandarizadas para errores HTTP.
app.UseStatusCodePages();

// Habilita la documentacion en desarrollo.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Habilita la autorizacion.
app.UseAuthorization();

// Registra las rutas de los controladores.
app.MapControllers();

// Verifica si la aplicacion esta funcionando.
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});

// Verifica si la aplicacion esta preparada
// para recibir peticiones.
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

// Registra el inicio de nuestra aplicacion.
app.Logger.LogInformation(
    "Inventory API iniciada en ambiente {Environment}",
    app.Environment.EnvironmentName);


// Registra el stock minimo configurado.
app.Logger.LogInformation(
    "Minimum stock configured: {MinimumStock}",
    minimumStock);

// Inicia la API.
app.Run();

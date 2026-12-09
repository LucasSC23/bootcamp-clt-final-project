using BootcampCLT.Application;
using BootcampCLT.Infrastructure;
using BootcampCLT.Exceptions;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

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

var app = builder.Build();

// Captura las excepciones de manera centralizada.
app.UseExceptionHandler();

// Genera respuestas estandarizadas para errores HTTP.
app.UseStatusCodePages();

// Habilita la documentación en desarrollo.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Habilita la autorización.
app.UseAuthorization();

// Registra las rutas de los controladores.
app.MapControllers();

// Inicia la API.
app.Run();
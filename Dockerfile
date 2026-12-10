# ETAPA 1: Compilacion y publicacion
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copiamos la configuracion del SDK.
COPY global.json ./

# Copiamos los proyectos para restaurar dependencias.
COPY BootcampCLT/BootcampCLT/BootcampCLT.csproj BootcampCLT/BootcampCLT/
COPY BootcampCLT/BootcampCLT.Domain/BootcampCLT.Domain.csproj BootcampCLT/BootcampCLT.Domain/
COPY BootcampCLT/BootcampCLT.Application/BootcampCLT.Application.csproj BootcampCLT/BootcampCLT.Application/
COPY BootcampCLT/BootcampCLT.Infrastructure/BootcampCLT.Infrastructure.csproj BootcampCLT/BootcampCLT.Infrastructure/

# Restauramos los paquetes NuGet.
RUN dotnet restore BootcampCLT/BootcampCLT/BootcampCLT.csproj

# Copiamos el codigo fuente.
COPY BootcampCLT/ BootcampCLT/

# Publicamos la aplicacion en modo Release.
RUN dotnet publish BootcampCLT/BootcampCLT/BootcampCLT.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# ETAPA 2: Ejecucion de la aplicacion
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

# Copiamos solamente la aplicacion publicada.
COPY --from=build /app/publish .

# Configuramos el puerto HTTP.
ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

# Ejecutamos sin privilegios de administrador.
USER $APP_UID

# Iniciamos nuestra API.
ENTRYPOINT ["dotnet", "BootcampCLT.dll"]
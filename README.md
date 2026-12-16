# Inventory API | Bootcamp CLT

[![CI/CD](https://github.com/LucasSC23/bootcamp-clt-final-project/actions/workflows/ci-cd.yml/badge.svg?branch=main)](https://github.com/LucasSC23/bootcamp-clt-final-project/actions/workflows/ci-cd.yml)

API REST de gestión de productos con ASP.NET Core 10, Clean Architecture, CQRS/MediatR, EF Core y PostgreSQL 17. Incluye Docker Compose, Kubernetes, Helm, Serilog, Seq, health checks y CI/CD con GitHub Actions.

## Arquitectura

```mermaid
flowchart TD
    Client[Cliente / Scalar] --> API[ASP.NET Core API]
    API --> App[Application: Commands y Queries]
    App --> Domain[Domain: Product]
    App --> Contract[IProductReader / IProductWriter / IUnitOfWork]
    Infra[Infrastructure: EF Core] -. implementa .-> Contract
    Infra --> DB[(PostgreSQL)]
    API --> Seq[Serilog / Seq]
```

- **Domain**: entidad Product, reglas invariantes y excepciones.
- **Application**: casos de uso CQRS, DTOs, mapeos, interfaces segregadas, validadores FluentValidation, pipeline MediatR y política configurable de stock mínimo.
- **Infrastructure**: implementación del repositorio, DbContext y migraciones.
- **BootcampCLT**: controladores, composición de dependencias, OpenAPI, manejo global de errores y observabilidad.

## Endpoints

| Método | Ruta | Respuestas esperadas |
|---|---|---|
| GET | /api/v1/products?search=texto | 200 |
| GET | /api/v1/products/{id} | 200, 404 |
| POST | /api/v1/products | 201, 400, 409 |
| PUT | /api/v1/products/{id} | 200, 400, 404, 409 |
| PATCH | /api/v1/products/{id} | 200, 400, 404, 409 |
| DELETE | /api/v1/products/{id} | 204, 404 |
| GET | /health/live | 200 si está viva |
| GET | /health/ready | 200 si está lista, 503 si no |

Los endpoints de productos también documentan 500 para errores inesperados y 503 para fallos transitorios de PostgreSQL. DELETE realiza eliminación lógica (IsActive=false). El stock mínimo predeterminado es 5; se aplica al crear, reemplazar y modificar el stock mediante PATCH.

## Inicio rápido con Docker Compose (PowerShell)

Requisitos: Git, Docker Desktop con Linux containers y Docker Compose. Para Kubernetes, también Minikube, kubectl y Helm. Para compilar fuera de Docker, SDK .NET según global.json (10.0.404, rollForward latestFeature).

```powershell
git clone https://github.com/LucasSC23/bootcamp-clt-final-project.git
cd bootcamp-clt-final-project
Copy-Item .env.example .env
```

Iniciar Docker Desktop. Generar el hash de una contraseña propia para Seq (no compartirla ni versionarla):

```powershell
$OutputEncoding = [System.Text.UTF8Encoding]::new($false)
$secure = Read-Host "Contraseña para Seq" -AsSecureString
$plain = [System.Net.NetworkCredential]::new("", $secure).Password
$hash = ($plain | docker run --rm -i datalust/seq:2026.2.17886 config hash).Trim()
if ($LASTEXITCODE -ne 0 -or -not $hash) { throw "No se generó el hash" }
Remove-Variable plain,secure
$hash | Set-Clipboard
notepad .env
```

En .env, cambiar POSTGRES_PASSWORD por una contraseña propia (alfanumérica robusta para evitar problemas de cadena de conexión) y reemplazar CHANGE_ME de SEQ_ADMIN_PASSWORD_HASH por el hash generado, entre comillas simples para conservar caracteres literales. No copiar la contraseña de Seq en esa variable. Mantener el resto de los valores de ejemplo o ajustarlos según el entorno. Guardar y cerrar. El hash es de inicialización: cambiarlo no restablece una cuenta que ya existe en un volumen.

```powershell
docker compose up -d --build
docker compose ps -a
curl.exe -i http://127.0.0.1:8080/health/ready
```

La migración debe terminar con código 0. PostgreSQL y API deben estar funcionando; si la API aún no está lista, esperar y repetir la consulta.

- Scalar: http://127.0.0.1:8080/scalar/v1
- OpenAPI: http://127.0.0.1:8080/openapi/v1.json
- Seq: http://127.0.0.1:5341 (usuario admin y contraseña original, no el hash)

Ejemplo de alta:

```powershell
$body = @{ name="Monitor"; description="Prueba"; price=1200000; stock=5 } | ConvertTo-Json
Invoke-RestMethod -Uri http://127.0.0.1:8080/api/v1/products -Method Post -ContentType application/json -Body $body
```

Para detener sin eliminar los datos persistentes: `docker compose down`. No utilizar `-v` salvo que se quiera eliminar los volúmenes y sus datos.

## Despliegue completo con Helm y Minikube

Los manifiestos de k8s/ permiten un despliegue manual de PostgreSQL y la API; el chart helm/inventory incluye también Seq y un Job de migraciones. Se recomienda Helm para una instalación completa.

En un entorno nuevo, desde la raíz del repositorio:

```powershell
minikube start --driver=docker
docker build -t bootcamp-inventory-api:1.2.0 .
minikube image load bootcamp-inventory-api:1.2.0
kubectl create namespace inventory-helm
```

Crear los dos Secrets en ese namespace (solo en la primera instalación; para entornos existentes conservar credenciales compatibles con sus volúmenes). Reutilizar el valor de $hash generado anteriormente o generar uno nuevo con el mismo procedimiento.

```powershell
$dbSecure = Read-Host "Contraseña PostgreSQL de Kubernetes" -AsSecureString
$dbPassword = [System.Net.NetworkCredential]::new("", $dbSecure).Password
kubectl create secret generic inventory-secret -n inventory-helm --from-literal=POSTGRES_USER=inventoryuser --from-literal="POSTGRES_PASSWORD=$dbPassword"
kubectl create secret generic inventory-seq-secret -n inventory-helm --from-literal="SEQ_ADMIN_PASSWORD_HASH=$hash"
Remove-Variable dbPassword,dbSecure,hash
helm lint ./helm/inventory
helm upgrade --install inventory ./helm/inventory -n inventory-helm --wait --wait-for-jobs --timeout 8m
kubectl get deployments,pods,services,jobs,pvc -n inventory-helm
```

Abrir dos terminales separadas y mantenerlas abiertas:

```powershell
kubectl port-forward service/inventory-api 8085:8080 -n inventory-helm
```

```powershell
kubectl port-forward service/seq 5342:80 -n inventory-helm
```

Probar desde una tercera terminal:

```powershell
curl.exe -i http://127.0.0.1:8085/health/live
curl.exe -i http://127.0.0.1:8085/health/ready
curl.exe -i http://127.0.0.1:8085/api/v1/products
```

Scalar: http://127.0.0.1:8085/scalar/v1. Seq: http://127.0.0.1:5342.

### Stock mínimo sin recompilar

```powershell
helm upgrade inventory ./helm/inventory -n inventory-helm --set inventory.minimumStock=10 --wait --wait-for-jobs --timeout 8m
kubectl exec -n inventory-helm deployment/inventory-api -- printenv Inventory__MinimumStock
```

Con mínimo 10, una creación o actualización con stock 9 devuelve 400 y con stock 10 se acepta si los demás datos son válidos. El ConfigMap y su checksum en el Deployment provocan el reemplazo de los Pods. Volver al valor predeterminado con el mismo upgrade usando `--set inventory.minimumStock=5`. La política no modifica registros preexistentes.

## Validación y principios SOLID

- Separación de consultas sin tracking, comandos con tracking y confirmación de cambios mediante Unit of Work.
- Los handlers dependen de contratos `IProductReader`, `IProductWriter`, `IUnitOfWork` e `IStockPolicy`.
- FluentValidation ejecuta validaciones de entrada mediante un comportamiento de MediatR. El dominio conserva sus invariantes.
- Nombre obligatorio de hasta 120 caracteres, descripción hasta 1000, precio positivo con un máximo de dos decimales.
- PATCH acepta los campos enviados y conserva los restantes; null representa omisión, y una descripción vacía permite borrarla. No se admite un PATCH vacío.
- Búsqueda por nombre insensible a mayúsculas, con los comodines tratados como texto literal.
- Nombres activos únicos por índice parcial de PostgreSQL, ignorando mayúsculas y espacios exteriores. Un duplicado devuelve 409; el nombre puede reutilizarse tras un borrado lógico.
- En una base existente, si ya hay nombres activos duplicados, la migración se detiene sin borrar datos. Revisar y resolver los duplicados antes de desplegar:
  `SELECT lower(btrim("Name")), count(*) FROM "Products" WHERE "IsActive" GROUP BY 1 HAVING count(*) > 1;`

Ejecutar las pruebas unitarias con:

```powershell
dotnet test BootcampCLT/BootcampCLT.slnx -c Release
```

## CI/CD y observabilidad

El workflow .github/workflows/ci-cd.yml se ejecuta en pushes a main y feature/**, PR a main y manualmente. Restaura, compila, ejecuta pruebas unitarias, valida Helm, genera una imagen y despliega en Minikube temporal con Secrets propios y migraciones. Comprueba health checks, stock inválido y CRUD, incluyendo búsqueda, PATCH, duplicados 409 y DELETE 204 seguido de GET 404.

[Ver ejecuciones de GitHub Actions](https://github.com/LucasSC23/bootcamp-clt-final-project/actions).

Serilog genera eventos estructurados en consola y Seq, con Application, Environment y CorrelationId; las respuestas incluyen X-Correlation-ID. Las peticiones exitosas se registran como Information, 4xx como Warning, 5xx como Error. El inicio registra MinimumStock.

## Alcance y seguridad

Proyecto académico de desarrollo local. El despliegue de CI es temporal, no una API pública permanente. No incluye autenticación de clientes de la API ni TLS de producción. La ingestión de Seq se permite sin autenticación en el entorno local; no exponerla públicamente. Los Secrets de Kubernetes usan Base64 en data (codificación, no cifrado); no publicar .env, contraseñas, hashes reales ni Secrets materializados. La documentación Scalar está habilitada en Development.

Autor: Lucas SC23 | Bootcamp CLT.

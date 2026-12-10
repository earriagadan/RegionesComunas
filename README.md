# Regiones y Comunas

Solución de la prueba técnica para Desarrollador .NET: consulta de regiones y comunas de Chile y actualización de la información adicional de una comuna (Superficie, Población y Densidad, almacenadas como XML).

## Arquitectura

```
Navegador ──HTTPS──► MVC ──HTTPS + X-API-Key (JSON)──► API ──► DataAccess ──ADO.NET──► SQL Server
                                                                             (solo procedimientos almacenados)
```

| Proyecto | Tipo | Responsabilidad |
|---|---|---|
| `DataAccess` | Biblioteca de clases (.dll) | Conexión con SQL Server, ejecución de procedimientos almacenados con parámetros tipados y mapeo de resultados. Las implementaciones son internas: solo expone interfaces y entidades. |
| `API` | ASP.NET Core Web API | Endpoints REST en JSON. Contiene los Controllers, los Services, los DTOs y las validaciones. Está protegida con API Key y usa ProblemDetails para los errores. |
| `MVC` | ASP.NET Core MVC | Interfaz web con Bootstrap. Usa la API **solo** mediante `HttpClient` (IHttpClientFactory) y no tiene referencia a `DataAccess`. |
| `Database/` | Scripts SQL | Tablas, procedimientos almacenados, datos iniciales y usuario de la aplicación con permisos mínimos. |

**Tecnologías:** .NET 8 (LTS), C#, ADO.NET (`Microsoft.Data.SqlClient`), SQL Server 2012 o superior, Bootstrap 5 y Swagger (solo en desarrollo). No usa Entity Framework.

## Requisitos

- .NET SDK 8 (está fijado en `global.json`).
- SQL Server 2012 o superior, o LocalDB, con autenticación mixta habilitada.
- `sqlcmd`.
- Certificado HTTPS de desarrollo de confianza: `dotnet dev-certs https --trust`.

## Puesta en marcha

### 1. Base de datos

Ejecute los scripts en orden desde la carpeta raíz de la solución. `-f 65001` lee los archivos como UTF-8 para conservar las tildes y la "ñ".

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i Database\01_Tablas.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i Database\02_ProcedimientosAlmacenados.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i Database\03_DatosIniciales.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i Database\04_Seguridad.sql -v AppPassword="<contraseña segura>"
```

Los scripts son idempotentes: se pueden volver a ejecutar sin duplicar datos ni perder permisos.

Opcional, demostración de `MERGE` (no forma parte de la instalación). `05_DemoMerge.sql` actualiza 2 comunas e inserta 2 nuevas en una sola instrucción y muestra con `OUTPUT $action` qué hizo con cada fila. `06_DemoMerge_Revertir.sql` deja los datos como estaban usando las ramas `UPDATE` y `DELETE` de un `MERGE`.

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i Database\05_DemoMerge.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i Database\06_DemoMerge_Revertir.sql
```

### 2. Secretos

Los secretos no se guardan en `appsettings.json`. En desarrollo se configuran con User Secrets y en otros ambientes con variables de entorno.

```powershell
# API: conexión con el usuario SQL de la aplicación y API Key (32 caracteres como mínimo)
dotnet user-secrets set "ConnectionStrings:RegionesComunas" "Server=(localdb)\MSSQLLocalDB;Database=RegionesComunas;User Id=RegionesComunasApp;Password=<contraseña>;Encrypt=True;TrustServerCertificate=True" --project API
dotnet user-secrets set "ApiKey:Key" "<api key>" --project API

# MVC: la misma API Key
dotnet user-secrets set "Api:ApiKey" "<api key>" --project MVC
```

| Configuración | Variable de entorno equivalente |
|---|---|
| `ConnectionStrings:RegionesComunas` (API) | `ConnectionStrings__RegionesComunas` |
| `ApiKey:Key` (API) | `ApiKey__Key` |
| `Api:ApiKey` (MVC) | `Api__ApiKey` |
| `Api:BaseUrl` (MVC, en appsettings.json) | `Api__BaseUrl` |

`TrustServerCertificate=True` solo debe usarse en desarrollo (LocalDB usa un certificado autofirmado). Si falta un secreto, o la API Key tiene menos de 32 caracteres, la aplicación no arranca y muestra un mensaje que lo explica.

### 3. Ejecución

Abra dos terminales:

```powershell
dotnet run --project API --launch-profile https   # https://localhost:7126/swagger
dotnet run --project MVC --launch-profile https   # https://localhost:7142
```

En Visual Studio se puede configurar el inicio múltiple de los proyectos **API** y **MVC**.

## API REST

Todas las operaciones exigen el header `X-API-Key` y trabajan con JSON. Los errores se devuelven como ProblemDetails (RFC 7807) e incluyen un `traceId`.

| Método | Ruta | Descripción | Respuestas |
|---|---|---|---|
| GET | `/region` | Listado de regiones | 200 |
| GET | `/region/{idRegion}` | Información de una región | 200, 400, 404 |
| GET | `/region/{idRegion}/comuna` | Comunas de la región | 200, 400, 404 |
| GET | `/region/{idRegion}/comuna/{idComuna}` | Información de una comuna | 200, 400, 404 |
| POST | `/region/{idRegion}/comuna` | Actualiza Superficie, Población y Densidad | 200, 400, 404, 415 |

Todas las operaciones pueden responder además 401 (falta la API Key o es inválida) y 500 (error inesperado).

Ejemplo del cuerpo del POST:

```json
{ "idComuna": 1, "superficie": 4799.4, "poblacion": 247552, "densidad": 51.6 }
```

Si la comuna no pertenece a la región de la ruta, la API responde **404**. Swagger (`/swagger`, solo en desarrollo) incluye el botón **Authorize** para ingresar la API Key, y en `API/API.http` hay ejemplos de cada petición.

## Base de datos

El modelo respeta el diagrama del enunciado: `Region (IdRegion, Region)` y `Comuna (IdComuna, IdRegion, Comuna, InformacionAdicional XML)`. La columna XML guarda este formato:

```xml
<Info><Superficie>4799.4</Superficie><Poblacion Densidad="51.6">247552</Poblacion></Info>
```

| Procedimiento | Uso |
|---|---|
| `usp_Region_Listar` | Lista las regiones |
| `usp_Region_ObtenerPorId` | Obtiene una región |
| `usp_Comuna_ListarPorRegion` | Lista las comunas de una región |
| `usp_Comuna_ObtenerPorId` | Obtiene una comuna, **solo** si pertenece a la región indicada |
| `usp_Comuna_Actualizar` | Actualiza la información con **MERGE**. Devuelve 0 si actualizó, 1 si la región no existe, 2 si la comuna no existe en esa región y 3 si los datos son inválidos |

- **Lectura del XML.** Se hace en un solo lugar, la vista `vw_ComunaDetalle`, con `.value()` y `TRY_CONVERT`, de modo que C# recibe valores tipados.
- **Escritura del XML.** Se arma en el servidor con `FOR XML PATH` a partir de parámetros `DECIMAL(10,2)` e `INT`. Así nunca se concatena XML desde C# y el documento siempre queda bien formado.
- **Pertenencia a la región.** La condición `ON` del `MERGE` incluye `IdComuna` **y** `IdRegion`. Validar y actualizar ocurre en una sola instrucción.

## Seguridad y buenas prácticas

- **Mínimo privilegio en SQL.** El usuario `RegionesComunasApp` solo tiene `EXECUTE` sobre los 5 procedimientos, a través de un rol. No puede leer ni modificar tablas directamente.
- **Sin SQL de texto en C#.** El único punto que ejecuta comandos solo admite `CommandType.StoredProcedure`. Los parámetros tienen tipo, precisión y escala explícitos.
- **API Key.** Se envía en el header `X-API-Key` y se compara en tiempo constante. Su valor nunca se escribe en el log.
- **HTTPS.** Ambas aplicaciones redirigen a HTTPS y usan HSTS fuera del entorno de desarrollo.
- **Antiforgery.** Se valida en todos los POST de MVC con un filtro global. Los datos de solo lectura del formulario no se aceptan desde el navegador (`[BindNever]`): siempre se leen de la API.
- **XSS.** Razor codifica todo lo que muestra y no se usa `Html.Raw`.
- **Validaciones en tres capas.**
  - MVC: en el navegador y en el servidor.
  - API: DataAnnotations y atributos propios. El límite de `DECIMAL(10,2)` se toma de DataAccess, no se repite.
  - Procedimiento almacenado: validación defensiva de los datos recibidos.
- **Manejo de errores.**
  - API: `IExceptionHandler` registra cada error una sola vez y responde 500 sin mostrar detalles internos.
  - MVC: `UseExceptionHandler` muestra una página de error amigable con un código de seguimiento.
- **Logging.** Se usa `ILogger` en los servicios, los middlewares y el cliente HTTP.

## Pruebas realizadas

La solución tiene exactamente tres proyectos, como pide el enunciado, por lo que no incluye un proyecto de pruebas. Las pruebas de integración se hicieron contra las aplicaciones en ejecución:

- **Base de datos:** recreación desde cero con los 4 scripts y verificación de los permisos del usuario de la aplicación.
- **API:** 23 casos por HTTPS (200, 400, 401, 404, 415, 500, redirección a HTTPS y validación de la configuración al arrancar).
- **Punta a punta (MVC → API → SQL):** 12 casos. Incluyen las tres pantallas, el guardado con confirmación, la estructura del XML resultante, los rechazos por validación, la comuna de otra región y el POST sin token antiforgery.
- **Navegador:** validación en el cliente con mensajes en español, protección XSS y la página de error cuando la API no está disponible.

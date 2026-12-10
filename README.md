# Regiones y Comunas

Solución de la prueba técnica para Desarrollador .NET: consulta de regiones y comunas de Chile y actualización de la información adicional de una comuna (Superficie, Población y Densidad, almacenadas como XML).

**Contenido**

1. [Arquitectura](#arquitectura)
2. [Puesta en marcha](#puesta-en-marcha): requisitos y los 6 pasos para levantar la aplicación
3. [Solución de problemas](#solución-de-problemas)
4. [Demostración de MERGE (opcional)](#demostración-de-merge-opcional)
5. [API REST](#api-rest)
6. [Base de datos](#base-de-datos)
7. [Seguridad y buenas prácticas](#seguridad-y-buenas-prácticas)
8. [Pruebas realizadas](#pruebas-realizadas)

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

## Puesta en marcha

Son 6 pasos y toman unos 15 minutos. Todos los comandos se ejecutan en PowerShell, **desde la carpeta raíz del repositorio** (la que contiene `RegionesComunas.sln`).

| Paso | Qué se hace | Se hace una vez |
|---|---|---|
| [1](#paso-1-obtener-el-código) | Obtener el código | Sí |
| [2](#paso-2-crear-la-base-de-datos) | Crear la base de datos con los scripts | Sí |
| [3](#paso-3-generar-la-api-key) | Generar una API Key | Sí |
| [4](#paso-4-configurar-los-secretos) | Configurar los secretos (conexión y API Key) | Sí |
| [5](#paso-5-ejecutar-la-api-y-mvc) | Ejecutar la API y MVC | Cada vez |
| [6](#paso-6-comprobar-que-funciona) | Comprobar que funciona | Sí |

### Requisitos

| Herramienta | Para qué | Cómo comprobarlo |
|---|---|---|
| Visual Studio 2022 17.8 o superior, con la carga de trabajo **Desarrollo de ASP.NET y web** | Abrir y ejecutar la solución. Incluye el SDK de .NET 8 y SQL Server Express LocalDB | Ayuda → Acerca de |
| .NET SDK 8.0.408 o superior dentro de la versión 8.0 (fijado en `global.json`) | Compilar y ejecutar. Necesario aparte solo si no se usa Visual Studio | `dotnet --list-sdks` |
| SQL Server 2012 o superior (Express, Developer, Standard) **o** LocalDB | Base de datos | `sqllocaldb info` muestra `MSSQLLocalDB` |
| `sqlcmd` **o** SQL Server Management Studio (SSMS) | Ejecutar los scripts. `sqlcmd` se instala con `winget install Microsoft.Sqlcmd` | `sqlcmd -?` |
| Git | Obtener el código | `git --version` |

Además, el certificado HTTPS de desarrollo debe ser de confianza. Se hace una sola vez por equipo:

```powershell
dotnet dev-certs https --trust
```

### Paso 1. Obtener el código

```powershell
git clone https://github.com/earriagadan/RegionesComunas.git
cd RegionesComunas
```

### Paso 2. Crear la base de datos

**2.1 Elegir el servidor.** En los ejemplos se usa LocalDB, cuyo nombre de servidor es `(localdb)\MSSQLLocalDB`. Si se usa otra instancia, por ejemplo `localhost\SQLEXPRESS`, reemplace el valor de `-S` en los comandos y el `Server=` de la cadena de conexión del paso 4.

La aplicación se conecta con un **usuario SQL**, no con el usuario de Windows, así que el servidor debe aceptar autenticación de SQL Server:

- **LocalDB:** ya viene habilitada.
- **Otra instancia:** en SSMS, clic derecho sobre el servidor → **Propiedades** → **Seguridad** → marcar **Modo de autenticación de SQL Server y Windows** → reiniciar el servicio de SQL Server.

**2.2 Elegir la contraseña del usuario de la aplicación.** El script 04 crea el login `RegionesComunasApp` con la contraseña que usted indique. Debe cumplir la política de contraseñas de Windows (largo mínimo, mayúsculas, minúsculas, números y símbolos). Anótela: se usa en el paso 4.

**2.3 Ejecutar los scripts en orden.** Se ejecutan con su usuario de Windows (`-E`), que debe ser administrador del servidor. `-f 65001` lee los archivos como UTF-8 para conservar las tildes y la "ñ".

| Script | Qué hace |
|---|---|
| `01_Tablas.sql` | Crea la base de datos `RegionesComunas` y las tablas `Region` y `Comuna` |
| `02_ProcedimientosAlmacenados.sql` | Crea la vista `vw_ComunaDetalle` y los 5 procedimientos almacenados |
| `03_DatosIniciales.sql` | Carga las 16 regiones de Chile y 4 comunas por región |
| `04_Seguridad.sql` | Crea el login y usuario `RegionesComunasApp`, con permiso solo para ejecutar los 5 procedimientos |

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i Database\01_Tablas.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i Database\02_ProcedimientosAlmacenados.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i Database\03_DatosIniciales.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i Database\04_Seguridad.sql -v AppPassword="<contraseña del paso 2.2>"
```

**Con SSMS en lugar de `sqlcmd`:** abra cada script en orden y ejecútelo con F5. El script 04 usa una variable de `sqlcmd`, así que antes de ejecutarlo active **Consulta → Modo SQLCMD** y agregue esta línea al inicio:

```sql
:setvar AppPassword "<contraseña del paso 2.2>"
```

Los scripts son idempotentes: se pueden volver a ejecutar sin duplicar datos ni perder permisos.

**2.4 Comprobar el usuario de la aplicación.** Debe mostrar las 16 regiones:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -U RegionesComunasApp -P "<contraseña del paso 2.2>" -d RegionesComunas -Q "EXEC dbo.usp_Region_Listar"
```

### Paso 3. Generar la API Key

La API Key protege la API y la usa MVC para llamarla. Puede ser cualquier texto de **32 caracteres o más**. Este comando genera una aleatoria:

```powershell
$b = New-Object byte[] 48; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b); [Convert]::ToBase64String($b)
```

### Paso 4. Configurar los secretos

La cadena de conexión y la API Key **no están en el repositorio** ni en `appsettings.json`. En desarrollo se guardan con **User Secrets**:

- **No se generan solos.** El proyecto solo trae su identificador (`UserSecretsId` en el `.csproj`). El archivo `secrets.json` se crea la primera vez que se guarda un secreto con cualquiera de las dos opciones de abajo.
- **Son de cada equipo y cada usuario de Windows.** Quedan en `%APPDATA%\Microsoft\UserSecrets\<UserSecretsId>\secrets.json`, fuera de la carpeta del proyecto.
- **Son obligatorios.** Si falta alguno, o la API Key tiene menos de 32 caracteres, la aplicación no arranca y muestra un mensaje que dice qué falta.

Hay que configurar 3 valores:

| Proyecto | Clave | Valor |
|---|---|---|
| API | `ConnectionStrings:RegionesComunas` | Cadena de conexión con el usuario `RegionesComunasApp` |
| API | `ApiKey:Key` | La API Key del paso 3 |
| MVC | `Api:ApiKey` | **La misma** API Key del paso 3 |

En la cadena de conexión ajuste `Server=` (paso 2.1) y `Password=` (paso 2.2).

**Opción A, en Visual Studio.** Clic derecho sobre el proyecto → **Administrar secretos de usuario**. Se abre el `secrets.json` y se reemplaza su contenido. En JSON la barra invertida se escribe doble (`\\`).

Proyecto **API**:

```json
{
  "ConnectionStrings:RegionesComunas": "Server=(localdb)\\MSSQLLocalDB;Database=RegionesComunas;User Id=RegionesComunasApp;Password=<contraseña del paso 2.2>;Encrypt=True;TrustServerCertificate=True",
  "ApiKey:Key": "<API Key del paso 3>"
}
```

Proyecto **MVC**:

```json
{
  "Api:ApiKey": "<API Key del paso 3>"
}
```

**Opción B, por consola:**

```powershell
dotnet user-secrets set "ConnectionStrings:RegionesComunas" "Server=(localdb)\MSSQLLocalDB;Database=RegionesComunas;User Id=RegionesComunasApp;Password=<contraseña del paso 2.2>;Encrypt=True;TrustServerCertificate=True" --project API
dotnet user-secrets set "ApiKey:Key" "<API Key del paso 3>" --project API
dotnet user-secrets set "Api:ApiKey" "<API Key del paso 3>" --project MVC
```

Para revisar lo guardado: `dotnet user-secrets list --project API` (o `--project MVC`).

**Fuera de desarrollo** (servidores, contenedores) no se usa User Secrets, sino variables de entorno con los mismos nombres, cambiando `:` por `__`:

| Configuración | Variable de entorno equivalente |
|---|---|
| `ConnectionStrings:RegionesComunas` (API) | `ConnectionStrings__RegionesComunas` |
| `ApiKey:Key` (API) | `ApiKey__Key` |
| `Api:ApiKey` (MVC) | `Api__ApiKey` |
| `Api:BaseUrl` (MVC, en appsettings.json) | `Api__BaseUrl` |

`TrustServerCertificate=True` solo debe usarse en desarrollo (LocalDB usa un certificado autofirmado).

### Paso 5. Ejecutar la API y MVC

Ambos proyectos deben estar en ejecución al mismo tiempo: MVC obtiene todos sus datos de la API.

**Opción A, en Visual Studio.**

1. Abra `RegionesComunas.sln`.
2. Clic derecho sobre la solución → **Configurar proyectos de inicio...** → **Varios proyectos de inicio**.
3. En **API** y en **MVC** elija la acción **Iniciar** y el perfil **https**. Deje **DataAccess** en **Ninguna**. Ponga la API primero.
4. Pulse **F5** (con depuración) o **Ctrl+F5** (sin depuración). Se abren Swagger y la pantalla de Regiones.
5. Para detener ambos: **Shift+F5**.

**Opción B, por consola.** En dos terminales distintas:

```powershell
dotnet run --project API --launch-profile https
```

```powershell
dotnet run --project MVC --launch-profile https
```

Para detener cada uno: **Ctrl+C** en su terminal.

| Aplicación | URL |
|---|---|
| API (Swagger) | https://localhost:7126/swagger |
| MVC | https://localhost:7142 |

### Paso 6. Comprobar que funciona

1. **API:** en Swagger pulse **Authorize**, pegue la API Key y ejecute `GET /region`. Debe responder 200 con las 16 regiones. Sin API Key responde 401.
2. **MVC:** en https://localhost:7142 elija una región, luego **Editar** en una comuna, cambie un valor y guarde. Debe aparecer el mensaje de confirmación con los datos actualizados.

## Solución de problemas

| Síntoma | Causa probable | Solución |
|---|---|---|
| La aplicación no arranca: "No se configuró 'ApiKey:Key'…", "'Api:ApiKey'…" o falta la cadena de conexión | Falta un secreto | Paso 4. Revise con `dotnet user-secrets list --project API` (o `MVC`) |
| "… debe tener al menos 32 caracteres" | API Key demasiado corta | Genere otra con el paso 3 y configúrela en la API y en MVC |
| `Login failed for user 'RegionesComunasApp'` | Contraseña distinta a la del script 04, o la instancia no acepta autenticación de SQL Server | Revise la contraseña de la cadena de conexión y el paso 2.1 |
| `Cannot open database "RegionesComunas"` | No se ejecutaron los scripts o `Server=` apunta a otra instancia | Paso 2 y el valor de `Server=` |
| MVC muestra la página de error con un código de seguimiento | La API no está en ejecución, o la API Key de MVC no coincide con la de la API (la API responde 401) | Inicie la API y compare `Api:ApiKey` (MVC) con `ApiKey:Key` (API) |
| El navegador advierte que el certificado no es seguro | Certificado de desarrollo no confiable | `dotnet dev-certs https --trust` |
| Error al compilar que menciona `global.json` o el SDK | No hay un SDK 8.0.408 o superior dentro de la versión 8.0 | Instale el SDK de .NET 8 más reciente o actualice Visual Studio |
| Nombres con caracteres extraños en lugar de tildes o "ñ" | Los scripts se ejecutaron sin `-f 65001` | Vuelva a crear la base: elimínela y repita el paso 2 |

## Demostración de MERGE (opcional)

No forma parte de la instalación. `05_DemoMerge.sql` actualiza 2 comunas e inserta 2 nuevas en una sola instrucción `MERGE` y muestra con `OUTPUT $action` qué hizo con cada fila; al ejecutarlo de nuevo no afecta filas. `06_DemoMerge_Revertir.sql` deja los datos como estaban usando las ramas `UPDATE` y `DELETE` de un `MERGE`. Se ejecutan con un usuario administrador, no con `RegionesComunasApp`.

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i Database\05_DemoMerge.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i Database\06_DemoMerge_Revertir.sql
```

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

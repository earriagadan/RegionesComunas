/* =============================================================================
   04_Seguridad.sql
   Crea el login y usuario SQL exclusivo de la aplicación, con permiso
   únicamente de EXECUTE sobre los procedimientos almacenados (principio de
   mínimo privilegio). El usuario NO tiene SELECT/INSERT/UPDATE/DELETE sobre
   tablas ni vistas: accede a los datos solo a través de los SPs gracias al
   encadenamiento de propiedad (ownership chaining) del esquema dbo.

   La contraseña NO se guarda en el script: se entrega como variable sqlcmd.

   Requisitos: SQL Server con autenticación mixta habilitada.

   Ejecución:
     sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i 04_Seguridad.sql -v AppPassword="<contraseña segura>"
   ============================================================================= */
SET NOCOUNT ON;
GO

USE master;
GO

IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'RegionesComunasApp')
    CREATE LOGIN RegionesComunasApp
        WITH PASSWORD = N'$(AppPassword)',
             DEFAULT_DATABASE = RegionesComunas,
             CHECK_POLICY = ON,
             CHECK_EXPIRATION = OFF;
GO

USE RegionesComunas;
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'RegionesComunasApp')
    CREATE USER RegionesComunasApp FOR LOGIN RegionesComunasApp WITH DEFAULT_SCHEMA = dbo;
GO

/* Los permisos se asignan a un rol y no directamente al usuario, para
   facilitar su administración. */
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'rol_RegionesComunasApp' AND type = N'R')
    CREATE ROLE rol_RegionesComunasApp;
GO

IF IS_ROLEMEMBER(N'rol_RegionesComunasApp', N'RegionesComunasApp') = 0
    ALTER ROLE rol_RegionesComunasApp ADD MEMBER RegionesComunasApp;
GO

GRANT EXECUTE ON OBJECT::dbo.usp_Region_Listar          TO rol_RegionesComunasApp;
GRANT EXECUTE ON OBJECT::dbo.usp_Region_ObtenerPorId    TO rol_RegionesComunasApp;
GRANT EXECUTE ON OBJECT::dbo.usp_Comuna_ListarPorRegion TO rol_RegionesComunasApp;
GRANT EXECUTE ON OBJECT::dbo.usp_Comuna_ObtenerPorId    TO rol_RegionesComunasApp;
GRANT EXECUTE ON OBJECT::dbo.usp_Comuna_Actualizar      TO rol_RegionesComunasApp;
GO

PRINT N'04_Seguridad.sql ejecutado correctamente.';
GO

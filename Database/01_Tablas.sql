/* =============================================================================
   01_Tablas.sql
   Crea la base de datos, las tablas Region y Comuna y su relación.
   Compatible con SQL Server 2012 o superior. Es idempotente: no elimina ni
   recrea objetos existentes.

   Ejecución:
     sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i 01_Tablas.sql
   ============================================================================= */
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;   -- requerido por índices y métodos del tipo XML
SET ANSI_NULLS ON;
GO

IF DB_ID(N'RegionesComunas') IS NULL
    CREATE DATABASE RegionesComunas;
GO

USE RegionesComunas;
GO

/* ---------------------------------------------------------------------------
   Region
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Region', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Region
    (
        IdRegion INT           IDENTITY(1, 1) NOT NULL,
        Region   NVARCHAR(128) NULL,
        CONSTRAINT PK_Region PRIMARY KEY CLUSTERED (IdRegion)
    );
END
GO

/* ---------------------------------------------------------------------------
   Comuna
   InformacionAdicional guarda Superficie, Población y Densidad con el formato:
     <Info>
       <Superficie>4799.4</Superficie>
       <Poblacion Densidad="51.6">247552</Poblacion>
     </Info>
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Comuna', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Comuna
    (
        IdComuna             INT           IDENTITY(1, 1) NOT NULL,
        IdRegion             INT           NULL,
        Comuna               NVARCHAR(128) NULL,
        InformacionAdicional XML           NULL,
        CONSTRAINT PK_Comuna PRIMARY KEY CLUSTERED (IdComuna),
        CONSTRAINT FK_Comuna_Region FOREIGN KEY (IdRegion)
            REFERENCES dbo.Region (IdRegion)
    );
END
GO

/* Índice para la FK: soporta el listado de comunas por región y la validación
   de pertenencia comuna-región en la actualización. */
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = N'IX_Comuna_IdRegion' AND object_id = OBJECT_ID(N'dbo.Comuna'))
    CREATE NONCLUSTERED INDEX IX_Comuna_IdRegion ON dbo.Comuna (IdRegion);
GO

PRINT N'01_Tablas.sql ejecutado correctamente.';
GO

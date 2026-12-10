/* =============================================================================
   02_ProcedimientosAlmacenados.sql
   Vista de apoyo y procedimientos almacenados. Toda la interacción de la
   aplicación con la base de datos se realiza a través de estos procedimientos.

   Patrón "crear stub + ALTER" (compatible con SQL Server 2012, que no tiene
   CREATE OR ALTER): permite reejecutar el script sin perder los permisos
   EXECUTE otorgados en 04_Seguridad.sql.

   Ejecución:
     sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i 02_ProcedimientosAlmacenados.sql
   ============================================================================= */
SET NOCOUNT ON;
-- Los métodos del tipo XML (.value, FOR XML) exigen QUOTED_IDENTIFIER y
-- ANSI_NULLS en ON. Ambas opciones quedan registradas en cada vista/SP al
-- crearlos, y sqlcmd usa QUOTED_IDENTIFIER OFF por defecto.
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

USE RegionesComunas;
GO

/* ---------------------------------------------------------------------------
   dbo.vw_ComunaDetalle
   Único lugar donde se interpreta (shredding) el XML InformacionAdicional.
   TRY_CONVERT evita que un XML con valores no numéricos haga fallar la
   consulta: en ese caso el dato se devuelve como NULL.
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.vw_ComunaDetalle', N'V') IS NULL
    EXEC (N'CREATE VIEW dbo.vw_ComunaDetalle AS SELECT 1 AS Stub;');
GO

ALTER VIEW dbo.vw_ComunaDetalle
AS
SELECT
    c.IdComuna,
    c.IdRegion,
    c.Comuna,
    TRY_CONVERT(DECIMAL(10, 2),
        c.InformacionAdicional.value(N'(/Info/Superficie/text())[1]', N'NVARCHAR(50)')) AS Superficie,
    TRY_CONVERT(INT,
        c.InformacionAdicional.value(N'(/Info/Poblacion/text())[1]', N'NVARCHAR(50)'))  AS Poblacion,
    TRY_CONVERT(DECIMAL(10, 2),
        c.InformacionAdicional.value(N'(/Info/Poblacion/@Densidad)[1]', N'NVARCHAR(50)')) AS Densidad
FROM dbo.Comuna AS c;
GO

/* ---------------------------------------------------------------------------
   dbo.usp_Region_Listar
   Lista todas las regiones.
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.usp_Region_Listar', N'P') IS NULL
    EXEC (N'CREATE PROCEDURE dbo.usp_Region_Listar AS RETURN 0;');
GO

ALTER PROCEDURE dbo.usp_Region_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT r.IdRegion, r.Region
    FROM dbo.Region AS r
    ORDER BY r.IdRegion;
END
GO

/* ---------------------------------------------------------------------------
   dbo.usp_Region_ObtenerPorId
   Obtiene una región. Sin filas si no existe.
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.usp_Region_ObtenerPorId', N'P') IS NULL
    EXEC (N'CREATE PROCEDURE dbo.usp_Region_ObtenerPorId AS RETURN 0;');
GO

ALTER PROCEDURE dbo.usp_Region_ObtenerPorId
    @IdRegion INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT r.IdRegion, r.Region
    FROM dbo.Region AS r
    WHERE r.IdRegion = @IdRegion;
END
GO

/* ---------------------------------------------------------------------------
   dbo.usp_Comuna_ListarPorRegion
   Lista las comunas de una región. Sin filas si la región no tiene comunas
   o no existe (la API distingue ambos casos consultando la región).
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.usp_Comuna_ListarPorRegion', N'P') IS NULL
    EXEC (N'CREATE PROCEDURE dbo.usp_Comuna_ListarPorRegion AS RETURN 0;');
GO

ALTER PROCEDURE dbo.usp_Comuna_ListarPorRegion
    @IdRegion INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT d.IdComuna, d.IdRegion, d.Comuna, d.Superficie, d.Poblacion, d.Densidad
    FROM dbo.vw_ComunaDetalle AS d
    WHERE d.IdRegion = @IdRegion
    ORDER BY d.Comuna;
END
GO

/* ---------------------------------------------------------------------------
   dbo.usp_Comuna_ObtenerPorId
   Obtiene una comuna SOLO si pertenece a la región indicada.
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.usp_Comuna_ObtenerPorId', N'P') IS NULL
    EXEC (N'CREATE PROCEDURE dbo.usp_Comuna_ObtenerPorId AS RETURN 0;');
GO

ALTER PROCEDURE dbo.usp_Comuna_ObtenerPorId
    @IdRegion INT,
    @IdComuna INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT d.IdComuna, d.IdRegion, d.Comuna, d.Superficie, d.Poblacion, d.Densidad
    FROM dbo.vw_ComunaDetalle AS d
    WHERE d.IdComuna = @IdComuna
      AND d.IdRegion = @IdRegion;
END
GO

/* ---------------------------------------------------------------------------
   dbo.usp_Comuna_Actualizar
   Actualiza Superficie, Población y Densidad de una comuna mediante MERGE.
   El XML se construye en el servidor con FOR XML PATH a partir de parámetros
   tipados, lo que garantiza siempre un documento bien formado y con la
   estructura definida.

   Valor de retorno:
     0 = Actualizada correctamente.
     1 = La región no existe.
     2 = La comuna no existe o no pertenece a la región indicada.
     3 = Datos inválidos (nulos o fuera de rango).
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.usp_Comuna_Actualizar', N'P') IS NULL
    EXEC (N'CREATE PROCEDURE dbo.usp_Comuna_Actualizar AS RETURN 0;');
GO

ALTER PROCEDURE dbo.usp_Comuna_Actualizar
    @IdRegion   INT,
    @IdComuna   INT,
    @Superficie DECIMAL(10, 2),
    @Poblacion  INT,
    @Densidad   DECIMAL(10, 2)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- Validación defensiva: la API ya valida, pero el SP no confía en el llamador.
    IF @Superficie IS NULL OR @Superficie <= 0
       OR @Poblacion IS NULL OR @Poblacion < 0
       OR @Densidad IS NULL OR @Densidad < 0
        RETURN 3;

    IF NOT EXISTS (SELECT 1 FROM dbo.Region WHERE IdRegion = @IdRegion)
        RETURN 1;

    DECLARE @Info XML =
    (
        SELECT
            @Superficie AS N'Superficie',
            @Densidad   AS N'Poblacion/@Densidad',
            @Poblacion  AS N'Poblacion/text()'
        FOR XML PATH(N'Info'), TYPE
    );

    -- La condición ON incluye IdRegion: si la comuna no pertenece a la región,
    -- no hay coincidencia y no se actualiza nada.
    MERGE dbo.Comuna AS destino
    USING (SELECT @IdComuna AS IdComuna, @IdRegion AS IdRegion, @Info AS InformacionAdicional) AS origen
        ON  destino.IdComuna = origen.IdComuna
        AND destino.IdRegion = origen.IdRegion
    WHEN MATCHED THEN
        UPDATE SET destino.InformacionAdicional = origen.InformacionAdicional;

    IF @@ROWCOUNT = 0
        RETURN 2;

    RETURN 0;
END
GO

PRINT N'02_ProcedimientosAlmacenados.sql ejecutado correctamente.';
GO

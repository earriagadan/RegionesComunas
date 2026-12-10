/* =============================================================================
   06_DemoMerge_Revertir.sql
   Revierte 05_DemoMerge.sql y deja los datos como los carga 03_DatosIniciales.sql.

   También es un MERGE, ahora con las ramas UPDATE y DELETE:
     - WHEN MATCHED AND Eliminar = 1  -> borra las comunas que agregó la demo
                                         (Providencia y Ñuñoa).
     - WHEN MATCHED AND Cambia = 1    -> devuelve Arica y Santiago a sus valores
                                         originales.
   Solo toca esas 4 comunas. Es idempotente: si no hay nada que revertir, no
   afecta filas.

   Ejecutar con un usuario administrador:
     sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i 06_DemoMerge_Revertir.sql
   ============================================================================= */
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;   -- requerido por FOR XML / métodos del tipo XML
SET ANSI_NULLS ON;
GO

USE RegionesComunas;
GO

-- Valores originales (03_DatosIniciales.sql) y comunas a eliminar.
DECLARE @Origen TABLE
(
    Region      NVARCHAR(128)  NOT NULL,
    Comuna      NVARCHAR(128)  NOT NULL,
    Superficie  DECIMAL(10, 2) NULL,
    Poblacion   INT            NULL,
    Eliminar    BIT            NOT NULL,
    PRIMARY KEY (Region, Comuna)
);

INSERT INTO @Origen (Region, Comuna, Superficie, Poblacion, Eliminar) VALUES
    (N'Arica y Parinacota',        N'Arica',       4799.40, 221364, 0),
    (N'Metropolitana de Santiago', N'Santiago',      22.40, 404495, 0),
    (N'Metropolitana de Santiago', N'Providencia',    NULL,   NULL, 1),
    (N'Metropolitana de Santiago', N'Ñuñoa',          NULL,   NULL, 1);

DECLARE @Resultado TABLE
(
    Accion       NVARCHAR(10)  NOT NULL,
    IdComuna     INT           NOT NULL,
    Comuna       NVARCHAR(128) NULL,
    XmlAnterior  XML           NULL,
    XmlNuevo     XML           NULL
);

BEGIN TRANSACTION;

    MERGE dbo.Comuna AS destino
    USING
    (
        SELECT
            r.IdRegion,
            o.Comuna,
            o.Eliminar,
            CASE WHEN o.Eliminar = 0 AND NOT EXISTS
                      (SELECT o.Superficie, o.Poblacion, d.Densidad
                       INTERSECT
                       SELECT v.Superficie, v.Poblacion, v.Densidad
                       FROM dbo.vw_ComunaDetalle AS v
                       WHERE v.IdRegion = r.IdRegion AND v.Comuna = o.Comuna)
                 THEN 1 ELSE 0 END AS Cambia,
            CASE WHEN o.Eliminar = 0 THEN
            (
                SELECT
                    o.Superficie AS N'Superficie',
                    d.Densidad   AS N'Poblacion/@Densidad',
                    o.Poblacion  AS N'Poblacion/text()'
                FOR XML PATH(N'Info'), TYPE
            ) END AS InformacionAdicional
        FROM @Origen AS o
        INNER JOIN dbo.Region AS r ON r.Region = o.Region
        CROSS APPLY (SELECT CAST(o.Poblacion / o.Superficie AS DECIMAL(10, 2)) AS Densidad) AS d
    ) AS origen
        ON  destino.IdRegion = origen.IdRegion
        AND destino.Comuna   = origen.Comuna
    WHEN MATCHED AND origen.Eliminar = 1 THEN
        DELETE
    WHEN MATCHED AND origen.Cambia = 1 THEN
        UPDATE SET destino.InformacionAdicional = origen.InformacionAdicional
    -- Sin WHEN NOT MATCHED: revertir nunca inserta.
    OUTPUT $action, ISNULL(inserted.IdComuna, deleted.IdComuna),
           ISNULL(inserted.Comuna, deleted.Comuna),
           deleted.InformacionAdicional, inserted.InformacionAdicional
    INTO @Resultado (Accion, IdComuna, Comuna, XmlAnterior, XmlNuevo);

COMMIT TRANSACTION;

IF NOT EXISTS (SELECT 1 FROM @Resultado)
    PRINT N'No había nada que revertir.';

SELECT Accion, IdComuna, Comuna,
       CONVERT(NVARCHAR(200), XmlAnterior) AS XmlAnterior,
       CONVERT(NVARCHAR(200), XmlNuevo)    AS XmlNuevo
FROM @Resultado
ORDER BY Accion, Comuna;
GO

/* =============================================================================
   05_DemoMerge.sql
   Script de DEMOSTRACIÓN (no forma parte de la instalación).

   Muestra un MERGE completo sobre dbo.Comuna en una sola instrucción:
     - WHEN MATCHED      -> actualiza comunas existentes (Arica y Santiago).
     - WHEN NOT MATCHED  -> inserta comunas nuevas (Providencia y Ñuñoa).
   OUTPUT $action informa qué hizo con cada fila (UPDATE o INSERT) y muestra
   el XML antes y después.

   La clave de negocio es (región, nombre de comuna). El XML se genera con
   FOR XML PATH, igual que en usp_Comuna_Actualizar.

   Es idempotente: una fila solo se actualiza si sus valores cambian, así que
   al ejecutarlo por segunda vez el MERGE no afecta ninguna fila.

   Valores de demostración; la exactitud de los datos no es relevante.
   Para dejar los datos como estaban: 06_DemoMerge_Revertir.sql

   Ejecutar con un usuario administrador (no con RegionesComunasApp, que solo
   tiene EXECUTE sobre los 5 procedimientos):
     sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i 05_DemoMerge.sql
   ============================================================================= */
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;   -- requerido por FOR XML / métodos del tipo XML
SET ANSI_NULLS ON;
GO

USE RegionesComunas;
GO

-- 1. Datos de origen: lo que "llega" para sincronizar.
DECLARE @Origen TABLE
(
    Region      NVARCHAR(128)  NOT NULL,
    Comuna      NVARCHAR(128)  NOT NULL,
    Superficie  DECIMAL(10, 2) NOT NULL,   -- km²
    Poblacion   INT            NOT NULL,   -- habitantes
    PRIMARY KEY (Region, Comuna)
);

INSERT INTO @Origen (Region, Comuna, Superficie, Poblacion) VALUES
    (N'Arica y Parinacota',        N'Arica',       4799.40, 247552),  -- existe: se actualiza
    (N'Metropolitana de Santiago', N'Santiago',      22.40, 503147),  -- existe: se actualiza
    (N'Metropolitana de Santiago', N'Providencia',   14.40, 142079),  -- no existe: se inserta
    (N'Metropolitana de Santiago', N'Ñuñoa',         16.90, 208237);  -- no existe: se inserta

-- 2. Se resuelve el IdRegion, se calcula la densidad y se marca si los valores
--    cambian respecto de lo guardado (comparación que acepta NULL con INTERSECT).
DECLARE @Preparado TABLE
(
    IdRegion    INT            NOT NULL,
    Comuna      NVARCHAR(128)  NOT NULL,
    Superficie  DECIMAL(10, 2) NOT NULL,
    Poblacion   INT            NOT NULL,
    Densidad    DECIMAL(10, 2) NOT NULL,
    Cambia      BIT            NOT NULL
);

INSERT INTO @Preparado (IdRegion, Comuna, Superficie, Poblacion, Densidad, Cambia)
SELECT
    r.IdRegion,
    o.Comuna,
    o.Superficie,
    o.Poblacion,
    d.Densidad,
    CASE WHEN EXISTS (SELECT o.Superficie, o.Poblacion, d.Densidad
                      INTERSECT
                      SELECT v.Superficie, v.Poblacion, v.Densidad
                      FROM dbo.vw_ComunaDetalle AS v
                      WHERE v.IdRegion = r.IdRegion AND v.Comuna = o.Comuna)
         THEN 0 ELSE 1 END
FROM @Origen AS o
INNER JOIN dbo.Region AS r ON r.Region = o.Region
CROSS APPLY (SELECT CAST(o.Poblacion / o.Superficie AS DECIMAL(10, 2)) AS Densidad) AS d;

IF (SELECT COUNT(*) FROM @Preparado) <> (SELECT COUNT(*) FROM @Origen)
BEGIN
    RAISERROR (N'Hay filas de origen cuya región no existe. Ejecute antes 01 a 03.', 16, 1);
    RETURN;
END

-- 3. MERGE: actualiza e inserta en una sola instrucción atómica.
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
            p.IdRegion,
            p.Comuna,
            p.Cambia,
            (
                SELECT
                    p.Superficie AS N'Superficie',
                    p.Densidad   AS N'Poblacion/@Densidad',
                    p.Poblacion  AS N'Poblacion/text()'
                FOR XML PATH(N'Info'), TYPE
            ) AS InformacionAdicional
        FROM @Preparado AS p
    ) AS origen
        ON  destino.IdRegion = origen.IdRegion
        AND destino.Comuna   = origen.Comuna
    WHEN MATCHED AND origen.Cambia = 1 THEN
        UPDATE SET destino.InformacionAdicional = origen.InformacionAdicional
    WHEN NOT MATCHED BY TARGET THEN
        INSERT (IdRegion, Comuna, InformacionAdicional)
        VALUES (origen.IdRegion, origen.Comuna, origen.InformacionAdicional)
    -- Sin WHEN NOT MATCHED BY SOURCE: las comunas que no vienen en el origen no se tocan.
    OUTPUT $action, inserted.IdComuna, inserted.Comuna,
           deleted.InformacionAdicional, inserted.InformacionAdicional
    INTO @Resultado (Accion, IdComuna, Comuna, XmlAnterior, XmlNuevo);

COMMIT TRANSACTION;

-- 4. Resultado: qué hizo el MERGE con cada fila.
IF NOT EXISTS (SELECT 1 FROM @Resultado)
    PRINT N'El MERGE no afectó filas: los datos ya estaban actualizados (script idempotente).';

SELECT Accion, IdComuna, Comuna,
       CONVERT(NVARCHAR(200), XmlAnterior) AS XmlAnterior,
       CONVERT(NVARCHAR(200), XmlNuevo)    AS XmlNuevo
FROM @Resultado
ORDER BY Accion DESC, Comuna;

-- 5. Estado final de las comunas involucradas, leído desde la vista.
SELECT v.IdRegion, r.Region, v.IdComuna, v.Comuna, v.Superficie, v.Poblacion, v.Densidad
FROM dbo.vw_ComunaDetalle AS v
INNER JOIN dbo.Region AS r ON r.IdRegion = v.IdRegion
INNER JOIN @Origen    AS o ON o.Region = r.Region AND o.Comuna = v.Comuna
ORDER BY v.IdRegion, v.Comuna;
GO

/* =============================================================================
   03_DatosIniciales.sql
   Datos de prueba: las 16 regiones de Chile y 4 comunas por región.
   Valores aproximados (referencia: Censo 2017 / Wikipedia); según el
   enunciado, la exactitud de los datos no es relevante.

   Solo inserta si la tabla Region está vacía, por lo que puede reejecutarse
   sin duplicar información.

   Ejecución:
     sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i 03_DatosIniciales.sql
   ============================================================================= */
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;   -- requerido por FOR XML / tipo XML
SET ANSI_NULLS ON;
GO

USE RegionesComunas;
GO

IF EXISTS (SELECT 1 FROM dbo.Region)
BEGIN
    PRINT N'03_DatosIniciales.sql: ya existen datos, no se insertó nada.';
    RETURN;
END

DECLARE @Regiones TABLE (Orden INT NOT NULL PRIMARY KEY, Region NVARCHAR(128) NOT NULL);

INSERT INTO @Regiones (Orden, Region) VALUES
    ( 1, N'Arica y Parinacota'),
    ( 2, N'Tarapacá'),
    ( 3, N'Antofagasta'),
    ( 4, N'Atacama'),
    ( 5, N'Coquimbo'),
    ( 6, N'Valparaíso'),
    ( 7, N'Metropolitana de Santiago'),
    ( 8, N'Libertador General Bernardo O''Higgins'),
    ( 9, N'Maule'),
    (10, N'Ñuble'),
    (11, N'Biobío'),
    (12, N'La Araucanía'),
    (13, N'Los Ríos'),
    (14, N'Los Lagos'),
    (15, N'Aysén del General Carlos Ibáñez del Campo'),
    (16, N'Magallanes y de la Antártica Chilena');

DECLARE @Comunas TABLE
(
    OrdenRegion INT            NOT NULL,
    Comuna      NVARCHAR(128)  NOT NULL,
    Superficie  DECIMAL(10, 2) NOT NULL,   -- km²
    Poblacion   INT            NOT NULL    -- habitantes
);

INSERT INTO @Comunas (OrdenRegion, Comuna, Superficie, Poblacion) VALUES
    ( 1, N'Arica',            4799.40, 221364), ( 1, N'Putre',           5902.50,   2765),
    ( 1, N'Camarones',        3927.00,   1255), ( 1, N'General Lagos',   2244.40,    684),
    ( 2, N'Iquique',          2242.10, 191468), ( 2, N'Alto Hospicio',    572.90, 108375),
    ( 2, N'Pozo Almonte',    13765.80,  15711), ( 2, N'Pica',            8934.30,   9296),
    ( 3, N'Antofagasta',     30718.10, 361873), ( 3, N'Calama',         15596.50, 165731),
    ( 3, N'Tocopilla',        4038.80,  25186), ( 3, N'Mejillones',      3803.90,  13467),
    ( 4, N'Copiapó',         16681.30, 153937), ( 4, N'Vallenar',        7083.90,  51917),
    ( 4, N'Caldera',          4666.60,  17662), ( 4, N'Chañaral',        5772.20,  12219),
    ( 5, N'La Serena',        1892.80, 221054), ( 5, N'Coquimbo',        1429.30, 227730),
    ( 5, N'Ovalle',           3834.50, 111272), ( 5, N'Illapel',         2629.10,  30848),
    ( 6, N'Valparaíso',        401.60, 296655), ( 6, N'Viña del Mar',     121.60, 334248),
    ( 6, N'Quilpué',           536.90, 151708), ( 6, N'San Antonio',      404.50,  91350),
    ( 7, N'Santiago',           22.40, 404495), ( 7, N'Puente Alto',       88.20, 568106),
    ( 7, N'Maipú',             133.00, 521627), ( 7, N'Las Condes',        99.40, 294838),
    ( 8, N'Rancagua',          260.30, 241774), ( 8, N'San Fernando',    2441.30,  73973),
    ( 8, N'Rengo',             591.50,  58825), ( 8, N'Pichilemu',        749.10,  16394),
    ( 9, N'Talca',             231.50, 220357), ( 9, N'Curicó',          1328.40, 149136),
    ( 9, N'Linares',          1465.70,  93602), ( 9, N'Constitución',    1343.60,  46068),
    (10, N'Chillán',           511.20, 184739), (10, N'Chillán Viejo',    291.80,  30907),
    (10, N'San Carlos',        874.00,  53024), (10, N'Bulnes',           425.40,  21493),
    (11, N'Concepción',        221.60, 223574), (11, N'Talcahuano',        92.30, 151749),
    (11, N'Los Ángeles',      1748.20, 202331), (11, N'Coronel',          279.40, 116262),
    (12, N'Temuco',            464.00, 282415), (12, N'Padre Las Casas',  400.70,  76126),
    (12, N'Villarrica',       1291.10,  55478), (12, N'Angol',           1194.40,  53262),
    (13, N'Valdivia',         1015.60, 166080), (13, N'La Unión',        2137.10,  38036),
    (13, N'Río Bueno',        2211.70,  31372), (13, N'Panguipulli',     3292.00,  34539),
    (14, N'Puerto Montt',     1673.00, 245902), (14, N'Osorno',           951.30, 161460),
    (14, N'Castro',            472.50,  43807), (14, N'Puerto Varas',    4064.90,  44578),
    (15, N'Coyhaique',        7290.20,  57818), (15, N'Aysén',          29796.40,  23959),
    (15, N'Cochrane',         8599.50,   3490), (15, N'Chile Chico',     5922.40,   4865),
    (16, N'Punta Arenas',    17846.30, 131592), (16, N'Natales',        48974.20,  21477),
    (16, N'Porvenir',         6982.60,   7323), (16, N'Cabo de Hornos', 15853.70,   2063);

BEGIN TRANSACTION;

    DECLARE @Mapa TABLE (Orden INT NOT NULL PRIMARY KEY, IdRegion INT NOT NULL);

    -- MERGE con ON 1 = 0 permite capturar en OUTPUT la columna Orden del origen
    -- junto al IdRegion generado (INSERT ... OUTPUT no puede referenciar el origen).
    MERGE dbo.Region AS destino
    USING @Regiones AS origen ON 1 = 0
    WHEN NOT MATCHED THEN
        INSERT (Region) VALUES (origen.Region)
    OUTPUT origen.Orden, inserted.IdRegion INTO @Mapa (Orden, IdRegion);

    -- El XML se genera con la misma estructura que produce usp_Comuna_Actualizar.
    INSERT INTO dbo.Comuna (IdRegion, Comuna, InformacionAdicional)
    SELECT
        m.IdRegion,
        c.Comuna,
        (
            SELECT
                c.Superficie AS N'Superficie',
                CAST(c.Poblacion / c.Superficie AS DECIMAL(10, 2)) AS N'Poblacion/@Densidad',
                c.Poblacion AS N'Poblacion/text()'
            FOR XML PATH(N'Info'), TYPE
        )
    FROM @Comunas AS c
    INNER JOIN @Mapa AS m ON m.Orden = c.OrdenRegion
    ORDER BY c.OrdenRegion, c.Comuna;

COMMIT TRANSACTION;

PRINT N'03_DatosIniciales.sql ejecutado correctamente.';
GO

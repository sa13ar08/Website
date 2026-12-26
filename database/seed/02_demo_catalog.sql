-- Beispieldaten für den Katalog. Vor dem Livegang durch echte Produkte, Stoffe und Preise ersetzen.
-- Kann beliebig oft ausgeführt werden: Vorhandene Datensätze bleiben unverändert.
-- Preise in einer vorhandenen Datenbank ändert database\queries\set_prices.sql.
--
-- Bewusst ohne USE und GO, denn auch die Integrationstests führen dieses Skript aus.
-- Aufruf im Hauptordner:
--   sqlcmd -S localhost\SQLEXPRESS -d Masskonfektion -E -C -b -I -f 65001 -i database\seed\02_demo_catalog.sql
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

INSERT INTO catalog.Categories (Name, Slug, SortOrder)
SELECT v.Name, v.Slug, v.SortOrder
FROM (VALUES
    (N'Hosen',  N'hosen',   1),
    (N'Mäntel', N'maentel', 2),
    (N'Westen', N'westen',  3)
) AS v (Name, Slug, SortOrder)
WHERE NOT EXISTS (SELECT 1 FROM catalog.Categories AS c WHERE c.Slug = v.Slug);

INSERT INTO catalog.GarmentTypes (Code, Name, RequiredFabricMeters)
SELECT v.Code, v.Name, v.RequiredFabricMeters
FROM (VALUES
    (N'trousers',  N'Hose',   1.50),
    (N'coat',      N'Mantel', 3.20),
    (N'waistcoat', N'Weste',  0.90)
) AS v (Code, Name, RequiredFabricMeters)
WHERE NOT EXISTS (SELECT 1 FROM catalog.GarmentTypes AS g WHERE g.Code = v.Code);

INSERT INTO catalog.FabricPriceGroups (Code)
SELECT v.Code
FROM (VALUES (N'A'), (N'B')) AS v (Code)
WHERE NOT EXISTS (SELECT 1 FROM catalog.FabricPriceGroups AS g WHERE g.Code = v.Code);

INSERT INTO catalog.GarmentFabricPrices (GarmentTypeId, FabricPriceGroupId, Surcharge)
SELECT g.Id, pg.Id, v.Surcharge
FROM (VALUES
    (N'trousers',  N'A',  0.00),
    (N'trousers',  N'B', 15.00),
    (N'coat',      N'A',  0.00),
    (N'coat',      N'B', 30.00),
    (N'waistcoat', N'A',  0.00),
    (N'waistcoat', N'B', 10.00)
) AS v (GarmentCode, GroupCode, Surcharge)
INNER JOIN catalog.GarmentTypes AS g ON g.Code = v.GarmentCode
INNER JOIN catalog.FabricPriceGroups AS pg ON pg.Code = v.GroupCode
WHERE NOT EXISTS (
    SELECT 1
    FROM catalog.GarmentFabricPrices AS p
    WHERE p.GarmentTypeId = g.Id AND p.FabricPriceGroupId = pg.Id
);

INSERT INTO catalog.Materials (Name)
SELECT v.Name
FROM (VALUES (N'Schurwolle')) AS v (Name)
WHERE NOT EXISTS (SELECT 1 FROM catalog.Materials AS m WHERE m.Name = v.Name);

INSERT INTO catalog.Fabrics
    (FabricPriceGroupId, Code, Name, Description, Color, Pattern, WeightGsm, StockMeters, IsActive)
SELECT pg.Id, v.Code, v.Name, v.Description, v.Color, v.Pattern, v.WeightGsm, v.StockMeters, 1
FROM (VALUES
    (N'A', N'flanell-grau',        N'Flanell, grau',        N'Weich, leicht aufgeraut.',       N'Grey',  N'Melange',     280, 50.00),
    (N'B', N'fischgrat-anthrazit', N'Fischgrat, anthrazit', N'Dicht gewebt, feine Zeichnung.', N'Grey',  N'Herringbone', 340, 50.00),
    (N'B', N'loden-dunkelgruen',   N'Loden, dunkelgrün',    N'Warm und wetterfest.',           N'Green', N'Plain',       420, 50.00),
    (N'B', N'tweed-braun',         N'Tweed, braun',         N'Griffig, mit farbigen Noppen.',  N'Brown', N'Melange',     380, 50.00)
) AS v (GroupCode, Code, Name, Description, Color, Pattern, WeightGsm, StockMeters)
INNER JOIN catalog.FabricPriceGroups AS pg ON pg.Code = v.GroupCode
WHERE NOT EXISTS (SELECT 1 FROM catalog.Fabrics AS f WHERE f.Code = v.Code);

INSERT INTO catalog.FabricMaterials (FabricId, MaterialId, Percentage)
SELECT f.Id, m.Id, 100
FROM catalog.Fabrics AS f
INNER JOIN catalog.Materials AS m ON m.Name = N'Schurwolle'
WHERE f.Code IN (N'flanell-grau', N'fischgrat-anthrazit', N'loden-dunkelgruen', N'tweed-braun')
  AND NOT EXISTS (SELECT 1 FROM catalog.FabricMaterials AS fm WHERE fm.FabricId = f.Id);

INSERT INTO catalog.Products
    (CategoryId, GarmentTypeId, Name, Slug, ShortDescription, Description, BasePrice, IsActive, SortOrder)
SELECT c.Id, g.Id, v.Name, v.Slug, v.ShortDescription, v.Description, v.BasePrice, 1, v.SortOrder
FROM (VALUES
    (N'hosen', N'trousers', N'Die Maßhose', N'masshose',
        N'Bund, Taschen und Saum nach Wahl.',
        N'Eine Hose, die nur nach Ihren Maßen zugeschnitten wird. Bund, Taschen und Saum bestimmen Sie selbst.',
        120.00, 1),
    (N'maentel', N'coat', N'Der Maßmantel', N'massmantel',
        N'Revers, Taschen und Länge nach Wahl.',
        N'Ein Mantel, der nur nach Ihren Maßen zugeschnitten wird. Revers, Taschen und Knöpfe bestimmen Sie selbst.',
        290.00, 2),
    (N'westen', N'waistcoat', N'Die Maßweste', N'massweste',
        N'Knopfleiste, Taschen und Rücken nach Wahl.',
        N'Eine Weste, die nur nach Ihren Maßen zugeschnitten wird. Knopfleiste, Taschen und Rücken bestimmen Sie selbst.',
        90.00, 3)
) AS v (CategorySlug, GarmentCode, Name, Slug, ShortDescription, Description, BasePrice, SortOrder)
INNER JOIN catalog.Categories AS c ON c.Slug = v.CategorySlug
INNER JOIN catalog.GarmentTypes AS g ON g.Code = v.GarmentCode
WHERE NOT EXISTS (SELECT 1 FROM catalog.Products AS p WHERE p.Slug = v.Slug);

-- Loden gibt es nur für den Mantel.
INSERT INTO catalog.ProductFabrics (ProductId, FabricId, IsDefault)
SELECT p.Id, f.Id, v.IsDefault
FROM (VALUES
    (N'masshose',   N'flanell-grau',        1),
    (N'masshose',   N'fischgrat-anthrazit', 0),
    (N'masshose',   N'tweed-braun',         0),
    (N'massmantel', N'fischgrat-anthrazit', 1),
    (N'massmantel', N'flanell-grau',        0),
    (N'massmantel', N'loden-dunkelgruen',   0),
    (N'massmantel', N'tweed-braun',         0),
    (N'massweste',  N'tweed-braun',         1),
    (N'massweste',  N'flanell-grau',        0),
    (N'massweste',  N'fischgrat-anthrazit', 0)
) AS v (ProductSlug, FabricCode, IsDefault)
INNER JOIN catalog.Products AS p ON p.Slug = v.ProductSlug
INNER JOIN catalog.Fabrics AS f ON f.Code = v.FabricCode
WHERE NOT EXISTS (SELECT 1 FROM catalog.ProductFabrics AS pf WHERE pf.ProductId = p.Id);

COMMIT TRANSACTION;

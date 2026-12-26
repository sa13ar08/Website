-- Setzt alle Preise in Euro. Kann beliebig oft ausgeführt werden.
-- Zahlen unten anpassen, dann in SSMS mit F5 ausführen. Die Website zeigt sie mit "ca." an.
USE Masskonfektion;
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- Grundpreis je Kleidungsstück
UPDATE p
SET p.BasePrice = v.Price
FROM catalog.Products AS p
INNER JOIN (VALUES
    (N'masshose',   120.00),
    (N'massmantel', 290.00),
    (N'massweste',   90.00)
) AS v (Slug, Price) ON v.Slug = p.Slug;

-- Aufpreis je Stoffgruppe: A = Flanell, B = Fischgrat, Loden und Tweed
UPDATE gp
SET gp.Surcharge = v.Surcharge
FROM catalog.GarmentFabricPrices AS gp
INNER JOIN catalog.GarmentTypes AS g ON g.Id = gp.GarmentTypeId
INNER JOIN catalog.FabricPriceGroups AS pg ON pg.Id = gp.FabricPriceGroupId
INNER JOIN (VALUES
    (N'trousers',  N'A',  0.00),
    (N'trousers',  N'B', 15.00),
    (N'coat',      N'A',  0.00),
    (N'coat',      N'B', 30.00),
    (N'waistcoat', N'A',  0.00),
    (N'waistcoat', N'B', 10.00)
) AS v (GarmentCode, GroupCode, Surcharge) ON v.GarmentCode = g.Code AND v.GroupCode = pg.Code;

-- Aufpreis je Option. Was hier nicht steht, behält seinen Preis.
UPDATE ov
SET ov.Surcharge = v.Surcharge
FROM configurator.OptionValues AS ov
INNER JOIN configurator.OptionGroups AS og ON og.Id = ov.GroupId
INNER JOIN configurator.ConfigurationSteps AS s ON s.Id = og.StepId
INNER JOIN configurator.ConfigurationTemplates AS t ON t.Id = s.TemplateId AND t.Status = N'Published'
INNER JOIN catalog.GarmentTypes AS g ON g.Id = t.GarmentTypeId
INNER JOIN (VALUES
    (N'trousers', N'front', N'pleated', 5.00),
    (N'trousers', N'waistband', N'side-adjusters', 8.00),
    (N'trousers', N'hem', N'cuffed', 8.00),
    (N'coat', N'length', N'calf', 25.00),
    (N'coat', N'closure', N'double-breasted', 20.00),
    (N'coat', N'lapel', N'peak', 10.00),
    (N'coat', N'buttons', N'horn', 8.00),
    (N'waistcoat', N'closure', N'double-breasted', 15.00),
    (N'waistcoat', N'lapel', N'notch', 10.00),
    (N'waistcoat', N'pockets', N'four', 5.00),
    (N'waistcoat', N'back', N'fabric', 10.00)
) AS v (GarmentCode, GroupCode, ValueCode, Surcharge)
    ON v.GarmentCode = g.Code AND v.GroupCode = og.Code AND v.ValueCode = ov.Code;

-- Aufpreis für das Monogramm
UPDATE og
SET og.TextSurcharge = 5.00
FROM configurator.OptionGroups AS og
INNER JOIN configurator.ConfigurationSteps AS s ON s.Id = og.StepId
INNER JOIN configurator.ConfigurationTemplates AS t ON t.Id = s.TemplateId AND t.Status = N'Published'
WHERE og.Code = N'monogram';

COMMIT TRANSACTION;

SELECT Name AS Kleidungsstück, BasePrice AS Grundpreis FROM catalog.Products ORDER BY SortOrder;

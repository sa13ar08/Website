-- Beispieldaten für den Konfigurator. Optionen, Aufpreise und Grenzwerte vor dem Livegang fachlich prüfen.
-- Kann beliebig oft ausgeführt werden: Kleidungsarten mit vorhandener Vorlage bleiben unverändert.
-- Braucht den Katalog aus 02_demo_catalog.sql.
--
-- Bewusst ohne USE und GO, denn auch die Integrationstests führen dieses Skript aus.
-- Aufruf im Hauptordner:
--   sqlcmd -S localhost\SQLEXPRESS -d Masskonfektion -E -C -b -I -f 65001 -i database\seed\03_demo_configurator.sql
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

INSERT INTO configurator.MeasurementDefinitions (Code, Name, Instruction)
SELECT v.Code, v.Name, v.Instruction
FROM (VALUES
    (N'chest',       N'Brustumfang',        N'Waagrecht um die stärkste Stelle der Brust messen, die Arme hängen locker.'),
    (N'waist',       N'Taillenumfang',      N'Dort messen, wo der Bund sitzen soll. Ein Finger passt noch unter das Maßband.'),
    (N'hip',         N'Hüftumfang',         N'Waagrecht um die stärkste Stelle des Gesäßes messen, die Füße stehen zusammen.'),
    (N'thigh',       N'Oberschenkelumfang', N'Waagrecht um die stärkste Stelle des Oberschenkels messen.'),
    (N'inseam',      N'Schrittlänge',       N'Innen am Bein vom Schritt bis zum Boden messen, ohne Schuhe.'),
    (N'shoulder',    N'Schulterbreite',     N'Am Rücken von einem Schulterknochen zum anderen messen.'),
    (N'sleeve',      N'Ärmellänge',         N'Vom Schulterknochen über den leicht gebeugten Ellbogen bis zum Handgelenk messen.'),
    (N'back-length', N'Rückenlänge',        N'Vom vorstehenden Nackenwirbel gerade hinunter bis zur Taille messen.')
) AS v (Code, Name, Instruction)
WHERE NOT EXISTS (SELECT 1 FROM configurator.MeasurementDefinitions AS m WHERE m.Code = v.Code);

-- Alles Weitere gilt nur für die hier neu angelegten Vorlagen.
DECLARE @new TABLE (TemplateId BIGINT NOT NULL, GarmentTypeId BIGINT NOT NULL);

INSERT INTO configurator.ConfigurationTemplates (GarmentTypeId, Version, Status)
OUTPUT inserted.Id, inserted.GarmentTypeId INTO @new (TemplateId, GarmentTypeId)
SELECT g.Id, 1, N'Published'
FROM catalog.GarmentTypes AS g
WHERE g.Code IN (N'trousers', N'coat', N'waistcoat')
  AND NOT EXISTS (SELECT 1 FROM configurator.ConfigurationTemplates AS t WHERE t.GarmentTypeId = g.Id);

INSERT INTO configurator.ConfigurationSteps (TemplateId, Type, Title, SortOrder)
SELECT n.TemplateId, v.Type, v.Title, v.SortOrder
FROM @new AS n
CROSS JOIN (VALUES
    (N'Fabric',       N'Stoff',        1),
    (N'Options',      N'Schnitt',      2),
    (N'Options',      N'Details',      3),
    (N'Options',      N'Persönliches', 4),
    (N'Measurements', N'Maße',         5)
) AS v (Type, Title, SortOrder);

INSERT INTO configurator.OptionGroups
    (StepId, Code, Name, Hint, Input, IsRequired, TextSurcharge, TextMaxLength, SortOrder)
SELECT s.Id, v.Code, v.Name, NULL, N'Choice', 1, 0, NULL, v.SortOrder
FROM (VALUES
    (N'trousers',  N'Schnitt', N'fit',       N'Passform',    1),
    (N'trousers',  N'Schnitt', N'front',     N'Vorderseite', 2),
    (N'trousers',  N'Details', N'waistband', N'Bund',        1),
    (N'trousers',  N'Details', N'pockets',   N'Taschen',     2),
    (N'trousers',  N'Details', N'hem',       N'Saum',        3),
    (N'coat',      N'Schnitt', N'fit',       N'Passform',    1),
    (N'coat',      N'Schnitt', N'length',    N'Länge',       2),
    (N'coat',      N'Schnitt', N'closure',   N'Verschluss',  3),
    (N'coat',      N'Details', N'lapel',     N'Revers',      1),
    (N'coat',      N'Details', N'pockets',   N'Taschen',     2),
    (N'coat',      N'Details', N'buttons',   N'Knöpfe',      3),
    (N'waistcoat', N'Schnitt', N'closure',   N'Knopfleiste', 1),
    (N'waistcoat', N'Schnitt', N'lapel',     N'Revers',      2),
    (N'waistcoat', N'Details', N'pockets',   N'Taschen',     1),
    (N'waistcoat', N'Details', N'back',      N'Rücken',      2)
) AS v (GarmentCode, StepTitle, Code, Name, SortOrder)
INNER JOIN catalog.GarmentTypes AS g ON g.Code = v.GarmentCode
INNER JOIN @new AS n ON n.GarmentTypeId = g.Id
INNER JOIN configurator.ConfigurationSteps AS s ON s.TemplateId = n.TemplateId AND s.Title = v.StepTitle;

INSERT INTO configurator.OptionGroups
    (StepId, Code, Name, Hint, Input, IsRequired, TextSurcharge, TextMaxLength, SortOrder)
SELECT s.Id, N'monogram', N'Monogramm', N'Bis zu 3 Zeichen, innen eingestickt. Leer lassen, wenn Sie keines möchten.',
    N'Text', 0, 12.00, 3, 1
FROM @new AS n
INNER JOIN configurator.ConfigurationSteps AS s ON s.TemplateId = n.TemplateId AND s.Title = N'Persönliches';

INSERT INTO configurator.OptionValues (GroupId, Code, Name, Surcharge, IsDefault, SortOrder)
SELECT og.Id, v.Code, v.Name, v.Surcharge, v.IsDefault, v.SortOrder
FROM (VALUES
    (N'trousers',  N'fit',       N'slim',            N'Schmal',                0.00, 0, 1),
    (N'trousers',  N'fit',       N'straight',        N'Gerade',                0.00, 1, 2),
    (N'trousers',  N'fit',       N'wide',            N'Weit',                  0.00, 0, 3),
    (N'trousers',  N'front',     N'flat',            N'Ohne Falten',           0.00, 1, 1),
    (N'trousers',  N'front',     N'pleated',         N'Mit Bundfalten',       10.00, 0, 2),
    (N'trousers',  N'waistband', N'belt-loops',      N'Gürtelschlaufen',       0.00, 1, 1),
    (N'trousers',  N'waistband', N'side-adjusters',  N'Seitliche Versteller', 15.00, 0, 2),
    (N'trousers',  N'pockets',   N'slanted',         N'Schräg',                0.00, 1, 1),
    (N'trousers',  N'pockets',   N'seam',            N'In der Seitennaht',     0.00, 0, 2),
    (N'trousers',  N'hem',       N'plain',           N'Glatt',                 0.00, 1, 1),
    (N'trousers',  N'hem',       N'cuffed',          N'Mit Umschlag',         15.00, 0, 2),
    (N'coat',      N'fit',       N'slim',            N'Schmal',                0.00, 0, 1),
    (N'coat',      N'fit',       N'straight',        N'Gerade',                0.00, 1, 2),
    (N'coat',      N'fit',       N'wide',            N'Weit',                  0.00, 0, 3),
    (N'coat',      N'length',    N'knee',            N'Bis zum Knie',          0.00, 1, 1),
    (N'coat',      N'length',    N'calf',            N'Bis zur Wade',         60.00, 0, 2),
    (N'coat',      N'closure',   N'single-breasted', N'Einreihig',             0.00, 1, 1),
    (N'coat',      N'closure',   N'double-breasted', N'Zweireihig',           40.00, 0, 2),
    (N'coat',      N'lapel',     N'notch',           N'Fallend',               0.00, 1, 1),
    (N'coat',      N'lapel',     N'peak',            N'Steigend',             20.00, 0, 2),
    (N'coat',      N'pockets',   N'flap',            N'Mit Patte',             0.00, 1, 1),
    (N'coat',      N'pockets',   N'patch',           N'Aufgesetzt',            0.00, 0, 2),
    (N'coat',      N'buttons',   N'corozo',          N'Steinnuss',             0.00, 1, 1),
    (N'coat',      N'buttons',   N'horn',            N'Horn',                 18.00, 0, 2),
    (N'waistcoat', N'closure',   N'single-breasted', N'Einreihig',             0.00, 1, 1),
    (N'waistcoat', N'closure',   N'double-breasted', N'Zweireihig',           30.00, 0, 2),
    (N'waistcoat', N'lapel',     N'none',            N'Ohne',                  0.00, 1, 1),
    (N'waistcoat', N'lapel',     N'notch',           N'Mit Revers',           20.00, 0, 2),
    (N'waistcoat', N'pockets',   N'two',             N'Zwei',                  0.00, 1, 1),
    (N'waistcoat', N'pockets',   N'four',            N'Vier',                 10.00, 0, 2),
    (N'waistcoat', N'back',      N'lining',          N'Aus Futterstoff',       0.00, 1, 1),
    (N'waistcoat', N'back',      N'fabric',          N'Aus Oberstoff',        25.00, 0, 2)
) AS v (GarmentCode, GroupCode, Code, Name, Surcharge, IsDefault, SortOrder)
INNER JOIN catalog.GarmentTypes AS g ON g.Code = v.GarmentCode
INNER JOIN @new AS n ON n.GarmentTypeId = g.Id
INNER JOIN configurator.ConfigurationSteps AS s ON s.TemplateId = n.TemplateId
INNER JOIN configurator.OptionGroups AS og ON og.StepId = s.Id AND og.Code = v.GroupCode;

-- Kombinationen, die nicht zusammenpassen.
WITH TemplateValues AS (
    SELECT n.TemplateId, g.Code AS GarmentCode, og.Code AS GroupCode, ov.Code AS ValueCode, ov.Id AS ValueId
    FROM @new AS n
    INNER JOIN catalog.GarmentTypes AS g ON g.Id = n.GarmentTypeId
    INNER JOIN configurator.ConfigurationSteps AS s ON s.TemplateId = n.TemplateId
    INNER JOIN configurator.OptionGroups AS og ON og.StepId = s.Id
    INNER JOIN configurator.OptionValues AS ov ON ov.GroupId = og.Id
)
INSERT INTO configurator.OptionExclusions (TemplateId, ValueId, OtherValueId, Message)
SELECT a.TemplateId, a.ValueId, b.ValueId, v.Message
FROM (VALUES
    (N'trousers',  N'fit',     N'slim',            N'front', N'pleated', N'Bundfalten brauchen Weite und passen nicht zur schmalen Hose.'),
    (N'coat',      N'closure', N'double-breasted', N'lapel', N'notch',   N'Zum zweireihigen Mantel gehört das steigende Revers.'),
    (N'waistcoat', N'closure', N'double-breasted', N'lapel', N'none',    N'Zur zweireihigen Weste gehört ein Revers.')
) AS v (GarmentCode, GroupCode, ValueCode, OtherGroupCode, OtherValueCode, Message)
INNER JOIN TemplateValues AS a
    ON a.GarmentCode = v.GarmentCode AND a.GroupCode = v.GroupCode AND a.ValueCode = v.ValueCode
INNER JOIN TemplateValues AS b
    ON b.GarmentCode = v.GarmentCode AND b.GroupCode = v.OtherGroupCode AND b.ValueCode = v.OtherValueCode;

INSERT INTO configurator.TemplateMeasurements (TemplateId, MeasurementDefinitionId, MinCm, MaxCm, SortOrder)
SELECT n.TemplateId, m.Id, v.MinCm, v.MaxCm, v.SortOrder
FROM (VALUES
    (N'trousers',  N'waist',       60.0, 150.0, 1),
    (N'trousers',  N'hip',         75.0, 160.0, 2),
    (N'trousers',  N'thigh',       40.0,  90.0, 3),
    (N'trousers',  N'inseam',      55.0, 100.0, 4),
    (N'coat',      N'chest',       75.0, 150.0, 1),
    (N'coat',      N'waist',       60.0, 150.0, 2),
    (N'coat',      N'hip',         75.0, 160.0, 3),
    (N'coat',      N'shoulder',    34.0,  60.0, 4),
    (N'coat',      N'sleeve',      50.0,  75.0, 5),
    (N'coat',      N'back-length', 35.0,  60.0, 6),
    (N'waistcoat', N'chest',       75.0, 150.0, 1),
    (N'waistcoat', N'waist',       60.0, 150.0, 2),
    (N'waistcoat', N'back-length', 35.0,  60.0, 3)
) AS v (GarmentCode, MeasurementCode, MinCm, MaxCm, SortOrder)
INNER JOIN catalog.GarmentTypes AS g ON g.Code = v.GarmentCode
INNER JOIN @new AS n ON n.GarmentTypeId = g.Id
INNER JOIN configurator.MeasurementDefinitions AS m ON m.Code = v.MeasurementCode;

COMMIT TRANSACTION;

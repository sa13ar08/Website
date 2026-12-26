-- Zeigt alle kommenden Termine, der nächste steht oben. Ändert nichts.
-- In SSMS öffnen und mit F5 ausführen.
USE Masskonfektion;

SELECT
    Id,
    [Date] AS Tag,
    [Time] AS Uhrzeit,
    CASE Topic
        WHEN N'Measuring'    THEN N'Maße nehmen'
        WHEN N'Consultation' THEN N'Beratung'
        WHEN N'Fitting'      THEN N'Anprobe'
        WHEN N'Alteration'   THEN N'Änderung'
        ELSE N'Etwas anderes'
    END AS Anliegen,
    [Message] AS Beschreibung,
    [Name],
    Email,
    Phone AS Telefon
FROM scheduling.Appointments
WHERE [Date] >= CAST(SYSDATETIME() AS date)
ORDER BY [Date], [Time];

-- Termin absagen: Die Zeit ist danach wieder frei. Zeile markieren, Id anpassen, dann F5.
-- DELETE FROM scheduling.Appointments WHERE Id = 0;

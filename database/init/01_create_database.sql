-- Legt die Datenbank an. Kann beliebig oft ausgeführt werden.
IF DB_ID(N'Masskonfektion') IS NULL
    CREATE DATABASE Masskonfektion COLLATE Latin1_General_100_CI_AS_SC;
GO

-- Express schließt ungenutzte Datenbanken sonst nach jeder Verbindung und öffnet sie langsam neu.
ALTER DATABASE Masskonfektion SET AUTO_CLOSE OFF;
GO

-- Lesende Abfragen blockieren keine schreibenden (und umgekehrt).
IF EXISTS (
    SELECT 1
    FROM sys.databases
    WHERE name = N'Masskonfektion' AND is_read_committed_snapshot_on = 0
)
    ALTER DATABASE Masskonfektion SET READ_COMMITTED_SNAPSHOT ON WITH ROLLBACK IMMEDIATE;
GO

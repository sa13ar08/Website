-- Zwei getrennte Logins. Kann beliebig oft ausgeführt werden.
--   shop_app:      Laufzeitkonto der API, darf nur mit Daten arbeiten
--   shop_migrator: Konto für Migrationen, darf das Schema ändern
-- Nur für Testumgebung und Produktion. Lokal genügt die Windows-Anmeldung.
-- Die Passwörter werden beim Aufruf mit sqlcmd -v übergeben.
USE master;
GO

IF SUSER_ID(N'shop_app') IS NULL
    CREATE LOGIN shop_app WITH PASSWORD = N'$(AppPassword)', DEFAULT_DATABASE = Masskonfektion;
ELSE
    ALTER LOGIN shop_app WITH PASSWORD = N'$(AppPassword)';
GO

IF SUSER_ID(N'shop_migrator') IS NULL
    CREATE LOGIN shop_migrator WITH PASSWORD = N'$(MigratorPassword)', DEFAULT_DATABASE = Masskonfektion;
ELSE
    ALTER LOGIN shop_migrator WITH PASSWORD = N'$(MigratorPassword)';
GO

USE Masskonfektion;
GO

IF USER_ID(N'shop_app') IS NULL
    CREATE USER shop_app FOR LOGIN shop_app;
IF USER_ID(N'shop_migrator') IS NULL
    CREATE USER shop_migrator FOR LOGIN shop_migrator;
GO

GRANT SELECT, INSERT, UPDATE, DELETE, EXECUTE TO shop_app;
ALTER ROLE db_owner ADD MEMBER shop_migrator;
GO

-- Macht ein bereits registriertes Konto zum Administrator.
-- E-Mail-Adresse eintragen und ausführen. Kann beliebig oft ausgeführt werden.
USE Masskonfektion;
GO

DECLARE @Email NVARCHAR(256) = N'test@example.com';

DECLARE @UserId BIGINT = (SELECT Id FROM [identity].Users WHERE NormalizedEmail = UPPER(@Email));
DECLARE @RoleId BIGINT = (SELECT Id FROM [identity].Roles WHERE NormalizedName = N'ADMIN');

IF @UserId IS NULL
    THROW 50001, N'Zu dieser E-Mail-Adresse gibt es kein Konto.', 1;

IF NOT EXISTS (SELECT 1 FROM [identity].UserRoles WHERE UserId = @UserId AND RoleId = @RoleId)
    INSERT INTO [identity].UserRoles (UserId, RoleId) VALUES (@UserId, @RoleId);

SELECT u.Email, r.Name AS Rolle
FROM [identity].Users AS u
INNER JOIN [identity].UserRoles AS ur ON ur.UserId = u.Id
INNER JOIN [identity].Roles AS r ON r.Id = ur.RoleId
WHERE u.Id = @UserId;
GO

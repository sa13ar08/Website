IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    IF SCHEMA_ID(N'customer') IS NULL EXEC(N'CREATE SCHEMA [customer];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    IF SCHEMA_ID(N'identity') IS NULL EXEC(N'CREATE SCHEMA [identity];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    CREATE TABLE [identity].[Roles] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(64) NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    CREATE TABLE [identity].[Users] (
        [Id] bigint NOT NULL IDENTITY,
        [CreatedAt] datetime2(3) NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(256) NULL,
        [SecurityStamp] nvarchar(64) NULL,
        [ConcurrencyStamp] nvarchar(64) NULL,
        [PhoneNumber] nvarchar(30) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    CREATE TABLE [identity].[RoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] bigint NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_RoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoleClaims_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [identity].[Roles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    CREATE TABLE [customer].[CustomerProfiles] (
        [UserId] bigint NOT NULL,
        [FirstName] nvarchar(100) NOT NULL,
        [LastName] nvarchar(100) NOT NULL,
        [Phone] nvarchar(30) NULL,
        CONSTRAINT [PK_CustomerProfiles] PRIMARY KEY ([UserId]),
        CONSTRAINT [FK_CustomerProfiles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    CREATE TABLE [identity].[RefreshTokens] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] bigint NOT NULL,
        [SessionId] uniqueidentifier NOT NULL,
        [TokenHash] char(64) NOT NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        [ExpiresAt] datetime2(3) NOT NULL,
        [UsedAt] datetime2(3) NULL,
        [RevokedAt] datetime2(3) NULL,
        CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RefreshTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    CREATE TABLE [identity].[UserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] bigint NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_UserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserClaims_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    CREATE TABLE [identity].[UserLogins] (
        [LoginProvider] nvarchar(128) NOT NULL,
        [ProviderKey] nvarchar(128) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] bigint NOT NULL,
        CONSTRAINT [PK_UserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_UserLogins_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    CREATE TABLE [identity].[UserRoles] (
        [UserId] bigint NOT NULL,
        [RoleId] bigint NOT NULL,
        CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [identity].[Roles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    CREATE TABLE [identity].[UserTokens] (
        [UserId] bigint NOT NULL,
        [LoginProvider] nvarchar(128) NOT NULL,
        [Name] nvarchar(128) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_UserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_UserTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ConcurrencyStamp', N'Name', N'NormalizedName') AND [object_id] = OBJECT_ID(N'[identity].[Roles]'))
        SET IDENTITY_INSERT [identity].[Roles] ON;
    EXEC(N'INSERT INTO [identity].[Roles] ([Id], [ConcurrencyStamp], [Name], [NormalizedName])
    VALUES (CAST(1 AS bigint), N''6f3b0c1e-7a52-4c1d-9d0e-1b6a5f0c2a01'', N''Customer'', N''CUSTOMER''),
    (CAST(2 AS bigint), N''6f3b0c1e-7a52-4c1d-9d0e-1b6a5f0c2a02'', N''Staff'', N''STAFF''),
    (CAST(3 AS bigint), N''6f3b0c1e-7a52-4c1d-9d0e-1b6a5f0c2a03'', N''Admin'', N''ADMIN'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ConcurrencyStamp', N'Name', N'NormalizedName') AND [object_id] = OBJECT_ID(N'[identity].[Roles]'))
        SET IDENTITY_INSERT [identity].[Roles] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    CREATE INDEX [IX_RefreshTokens_ExpiresAt] ON [identity].[RefreshTokens] ([ExpiresAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    CREATE INDEX [IX_RefreshTokens_SessionId] ON [identity].[RefreshTokens] ([SessionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RefreshTokens_TokenHash] ON [identity].[RefreshTokens] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    CREATE INDEX [IX_RefreshTokens_UserId] ON [identity].[RefreshTokens] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    CREATE INDEX [IX_RoleClaims_RoleId] ON [identity].[RoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [identity].[Roles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    CREATE INDEX [IX_UserClaims_UserId] ON [identity].[UserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    CREATE INDEX [IX_UserLogins_UserId] ON [identity].[UserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    CREATE INDEX [IX_UserRoles_RoleId] ON [identity].[UserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [identity].[Users] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [identity].[Users] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226151705_InitialIdentity'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261226151705_InitialIdentity', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226155040_AddAddresses'
)
BEGIN
    CREATE TABLE [customer].[Addresses] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] bigint NOT NULL,
        [FirstName] nvarchar(100) NOT NULL,
        [LastName] nvarchar(100) NOT NULL,
        [Company] nvarchar(150) NULL,
        [Street] nvarchar(150) NOT NULL,
        [AddressLine2] nvarchar(150) NULL,
        [PostalCode] nvarchar(10) NOT NULL,
        [City] nvarchar(100) NOT NULL,
        [CountryCode] char(2) NOT NULL,
        [IsDefault] bit NOT NULL,
        CONSTRAINT [PK_Addresses] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Addresses_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226155040_AddAddresses'
)
BEGIN
    CREATE INDEX [IX_Addresses_UserId] ON [customer].[Addresses] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226155040_AddAddresses'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UX_Addresses_UserId_Default] ON [customer].[Addresses] ([UserId]) WHERE [IsDefault] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226155040_AddAddresses'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261226155040_AddAddresses', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    IF SCHEMA_ID(N'catalog') IS NULL EXEC(N'CREATE SCHEMA [catalog];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE TABLE [catalog].[Categories] (
        [Id] bigint NOT NULL IDENTITY,
        [ParentCategoryId] bigint NULL,
        [Name] nvarchar(100) NOT NULL,
        [Slug] nvarchar(100) NOT NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Categories_Categories_ParentCategoryId] FOREIGN KEY ([ParentCategoryId]) REFERENCES [catalog].[Categories] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE TABLE [catalog].[FabricPriceGroups] (
        [Id] bigint NOT NULL IDENTITY,
        [Code] nvarchar(10) NOT NULL,
        CONSTRAINT [PK_FabricPriceGroups] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE TABLE [catalog].[GarmentTypes] (
        [Id] bigint NOT NULL IDENTITY,
        [Code] nvarchar(50) NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [RequiredFabricMeters] decimal(5,2) NOT NULL,
        CONSTRAINT [PK_GarmentTypes] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_GarmentTypes_RequiredFabricMeters] CHECK ([RequiredFabricMeters] > 0)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE TABLE [catalog].[Materials] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_Materials] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE TABLE [catalog].[Fabrics] (
        [Id] bigint NOT NULL IDENTITY,
        [FabricPriceGroupId] bigint NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        [Color] nvarchar(20) NOT NULL,
        [Pattern] nvarchar(20) NOT NULL,
        [WeightGsm] int NOT NULL,
        [StockMeters] decimal(8,2) NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Fabrics] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Fabrics_StockMeters] CHECK ([StockMeters] >= 0),
        CONSTRAINT [CK_Fabrics_WeightGsm] CHECK ([WeightGsm] > 0),
        CONSTRAINT [FK_Fabrics_FabricPriceGroups_FabricPriceGroupId] FOREIGN KEY ([FabricPriceGroupId]) REFERENCES [catalog].[FabricPriceGroups] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE TABLE [catalog].[GarmentFabricPrices] (
        [GarmentTypeId] bigint NOT NULL,
        [FabricPriceGroupId] bigint NOT NULL,
        [Surcharge] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_GarmentFabricPrices] PRIMARY KEY ([GarmentTypeId], [FabricPriceGroupId]),
        CONSTRAINT [CK_GarmentFabricPrices_Surcharge] CHECK ([Surcharge] >= 0),
        CONSTRAINT [FK_GarmentFabricPrices_FabricPriceGroups_FabricPriceGroupId] FOREIGN KEY ([FabricPriceGroupId]) REFERENCES [catalog].[FabricPriceGroups] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_GarmentFabricPrices_GarmentTypes_GarmentTypeId] FOREIGN KEY ([GarmentTypeId]) REFERENCES [catalog].[GarmentTypes] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE TABLE [catalog].[Products] (
        [Id] bigint NOT NULL IDENTITY,
        [CategoryId] bigint NOT NULL,
        [GarmentTypeId] bigint NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Slug] nvarchar(150) NOT NULL,
        [ShortDescription] nvarchar(300) NOT NULL,
        [Description] nvarchar(4000) NOT NULL,
        [BasePrice] decimal(18,2) NOT NULL,
        [IsActive] bit NOT NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_Products] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Products_BasePrice] CHECK ([BasePrice] >= 0),
        CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [catalog].[Categories] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Products_GarmentTypes_GarmentTypeId] FOREIGN KEY ([GarmentTypeId]) REFERENCES [catalog].[GarmentTypes] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE TABLE [catalog].[FabricMaterials] (
        [FabricId] bigint NOT NULL,
        [MaterialId] bigint NOT NULL,
        [Percentage] int NOT NULL,
        CONSTRAINT [PK_FabricMaterials] PRIMARY KEY ([FabricId], [MaterialId]),
        CONSTRAINT [CK_FabricMaterials_Percentage] CHECK ([Percentage] BETWEEN 1 AND 100),
        CONSTRAINT [FK_FabricMaterials_Fabrics_FabricId] FOREIGN KEY ([FabricId]) REFERENCES [catalog].[Fabrics] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_FabricMaterials_Materials_MaterialId] FOREIGN KEY ([MaterialId]) REFERENCES [catalog].[Materials] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE TABLE [catalog].[ProductFabrics] (
        [ProductId] bigint NOT NULL,
        [FabricId] bigint NOT NULL,
        [IsDefault] bit NOT NULL,
        CONSTRAINT [PK_ProductFabrics] PRIMARY KEY ([ProductId], [FabricId]),
        CONSTRAINT [FK_ProductFabrics_Fabrics_FabricId] FOREIGN KEY ([FabricId]) REFERENCES [catalog].[Fabrics] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ProductFabrics_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [catalog].[Products] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE INDEX [IX_Categories_ParentCategoryId] ON [catalog].[Categories] ([ParentCategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Categories_Slug] ON [catalog].[Categories] ([Slug]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE INDEX [IX_FabricMaterials_MaterialId] ON [catalog].[FabricMaterials] ([MaterialId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE UNIQUE INDEX [IX_FabricPriceGroups_Code] ON [catalog].[FabricPriceGroups] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Fabrics_Code] ON [catalog].[Fabrics] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE INDEX [IX_Fabrics_FabricPriceGroupId] ON [catalog].[Fabrics] ([FabricPriceGroupId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE INDEX [IX_GarmentFabricPrices_FabricPriceGroupId] ON [catalog].[GarmentFabricPrices] ([FabricPriceGroupId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE UNIQUE INDEX [IX_GarmentTypes_Code] ON [catalog].[GarmentTypes] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Materials_Name] ON [catalog].[Materials] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE INDEX [IX_ProductFabrics_FabricId] ON [catalog].[ProductFabrics] ([FabricId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UX_ProductFabrics_ProductId_Default] ON [catalog].[ProductFabrics] ([ProductId]) WHERE [IsDefault] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE INDEX [IX_Products_CategoryId_IsActive] ON [catalog].[Products] ([CategoryId], [IsActive]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE INDEX [IX_Products_GarmentTypeId] ON [catalog].[Products] ([GarmentTypeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Products_Slug] ON [catalog].[Products] ([Slug]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160410_AddCatalog'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261226160410_AddCatalog', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226180944_AddAppointments'
)
BEGIN
    IF SCHEMA_ID(N'scheduling') IS NULL EXEC(N'CREATE SCHEMA [scheduling];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226180944_AddAppointments'
)
BEGIN
    CREATE TABLE [scheduling].[Appointments] (
        [Id] bigint NOT NULL IDENTITY,
        [Date] date NOT NULL,
        [Time] time(0) NOT NULL,
        [Topic] nvarchar(20) NOT NULL,
        [Message] nvarchar(1000) NULL,
        [Name] nvarchar(200) NOT NULL,
        [Email] nvarchar(256) NOT NULL,
        [Phone] nvarchar(30) NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_Appointments] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226180944_AddAppointments'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Appointments_Date_Time] ON [scheduling].[Appointments] ([Date], [Time]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226180944_AddAppointments'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261226180944_AddAppointments', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185642_AddConfigurator'
)
BEGIN
    IF SCHEMA_ID(N'configurator') IS NULL EXEC(N'CREATE SCHEMA [configurator];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185642_AddConfigurator'
)
BEGIN
    CREATE TABLE [configurator].[ConfigurationTemplates] (
        [Id] bigint NOT NULL IDENTITY,
        [GarmentTypeId] bigint NOT NULL,
        [Version] int NOT NULL,
        [Status] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_ConfigurationTemplates] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ConfigurationTemplates_GarmentTypes_GarmentTypeId] FOREIGN KEY ([GarmentTypeId]) REFERENCES [catalog].[GarmentTypes] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185642_AddConfigurator'
)
BEGIN
    CREATE TABLE [configurator].[MeasurementDefinitions] (
        [Id] bigint NOT NULL IDENTITY,
        [Code] nvarchar(50) NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [Instruction] nvarchar(500) NOT NULL,
        CONSTRAINT [PK_MeasurementDefinitions] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185642_AddConfigurator'
)
BEGIN
    CREATE TABLE [configurator].[ConfigurationSteps] (
        [Id] bigint NOT NULL IDENTITY,
        [TemplateId] bigint NOT NULL,
        [Type] nvarchar(20) NOT NULL,
        [Title] nvarchar(100) NOT NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_ConfigurationSteps] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ConfigurationSteps_ConfigurationTemplates_TemplateId] FOREIGN KEY ([TemplateId]) REFERENCES [configurator].[ConfigurationTemplates] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185642_AddConfigurator'
)
BEGIN
    CREATE TABLE [configurator].[TemplateMeasurements] (
        [TemplateId] bigint NOT NULL,
        [MeasurementDefinitionId] bigint NOT NULL,
        [MinCm] decimal(5,1) NOT NULL,
        [MaxCm] decimal(5,1) NOT NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_TemplateMeasurements] PRIMARY KEY ([TemplateId], [MeasurementDefinitionId]),
        CONSTRAINT [CK_TemplateMeasurements_Range] CHECK ([MinCm] > 0 AND [MinCm] < [MaxCm]),
        CONSTRAINT [FK_TemplateMeasurements_ConfigurationTemplates_TemplateId] FOREIGN KEY ([TemplateId]) REFERENCES [configurator].[ConfigurationTemplates] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_TemplateMeasurements_MeasurementDefinitions_MeasurementDefinitionId] FOREIGN KEY ([MeasurementDefinitionId]) REFERENCES [configurator].[MeasurementDefinitions] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185642_AddConfigurator'
)
BEGIN
    CREATE TABLE [configurator].[OptionGroups] (
        [Id] bigint NOT NULL IDENTITY,
        [StepId] bigint NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [Hint] nvarchar(300) NULL,
        [Input] nvarchar(20) NOT NULL,
        [IsRequired] bit NOT NULL,
        [TextSurcharge] decimal(18,2) NOT NULL,
        [TextMaxLength] int NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_OptionGroups] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_OptionGroups_TextMaxLength] CHECK (([Input] = N'Text' AND [TextMaxLength] > 0) OR ([Input] = N'Choice' AND [TextMaxLength] IS NULL)),
        CONSTRAINT [CK_OptionGroups_TextSurcharge] CHECK ([TextSurcharge] >= 0),
        CONSTRAINT [FK_OptionGroups_ConfigurationSteps_StepId] FOREIGN KEY ([StepId]) REFERENCES [configurator].[ConfigurationSteps] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185642_AddConfigurator'
)
BEGIN
    CREATE TABLE [configurator].[OptionValues] (
        [Id] bigint NOT NULL IDENTITY,
        [GroupId] bigint NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [Surcharge] decimal(18,2) NOT NULL,
        [IsDefault] bit NOT NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_OptionValues] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_OptionValues_Surcharge] CHECK ([Surcharge] >= 0),
        CONSTRAINT [FK_OptionValues_OptionGroups_GroupId] FOREIGN KEY ([GroupId]) REFERENCES [configurator].[OptionGroups] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185642_AddConfigurator'
)
BEGIN
    CREATE TABLE [configurator].[OptionExclusions] (
        [ValueId] bigint NOT NULL,
        [OtherValueId] bigint NOT NULL,
        [TemplateId] bigint NOT NULL,
        [Message] nvarchar(300) NOT NULL,
        CONSTRAINT [PK_OptionExclusions] PRIMARY KEY ([ValueId], [OtherValueId]),
        CONSTRAINT [CK_OptionExclusions_Values] CHECK ([ValueId] <> [OtherValueId]),
        CONSTRAINT [FK_OptionExclusions_ConfigurationTemplates_TemplateId] FOREIGN KEY ([TemplateId]) REFERENCES [configurator].[ConfigurationTemplates] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_OptionExclusions_OptionValues_OtherValueId] FOREIGN KEY ([OtherValueId]) REFERENCES [configurator].[OptionValues] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_OptionExclusions_OptionValues_ValueId] FOREIGN KEY ([ValueId]) REFERENCES [configurator].[OptionValues] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185642_AddConfigurator'
)
BEGIN
    CREATE INDEX [IX_ConfigurationSteps_TemplateId] ON [configurator].[ConfigurationSteps] ([TemplateId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185642_AddConfigurator'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ConfigurationTemplates_GarmentTypeId_Version] ON [configurator].[ConfigurationTemplates] ([GarmentTypeId], [Version]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185642_AddConfigurator'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UX_ConfigurationTemplates_GarmentTypeId_Published] ON [configurator].[ConfigurationTemplates] ([GarmentTypeId]) WHERE [Status] = N''Published''');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185642_AddConfigurator'
)
BEGIN
    CREATE UNIQUE INDEX [IX_MeasurementDefinitions_Code] ON [configurator].[MeasurementDefinitions] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185642_AddConfigurator'
)
BEGIN
    CREATE INDEX [IX_OptionExclusions_OtherValueId] ON [configurator].[OptionExclusions] ([OtherValueId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185642_AddConfigurator'
)
BEGIN
    CREATE INDEX [IX_OptionExclusions_TemplateId] ON [configurator].[OptionExclusions] ([TemplateId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185642_AddConfigurator'
)
BEGIN
    CREATE UNIQUE INDEX [IX_OptionGroups_StepId_Code] ON [configurator].[OptionGroups] ([StepId], [Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185642_AddConfigurator'
)
BEGIN
    CREATE UNIQUE INDEX [IX_OptionValues_GroupId_Code] ON [configurator].[OptionValues] ([GroupId], [Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185642_AddConfigurator'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UX_OptionValues_GroupId_Default] ON [configurator].[OptionValues] ([GroupId]) WHERE [IsDefault] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185642_AddConfigurator'
)
BEGIN
    CREATE INDEX [IX_TemplateMeasurements_MeasurementDefinitionId] ON [configurator].[TemplateMeasurements] ([MeasurementDefinitionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185642_AddConfigurator'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261226185642_AddConfigurator', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226211309_AddConfigurations'
)
BEGIN
    CREATE TABLE [configurator].[Configurations] (
        [Id] bigint NOT NULL IDENTITY,
        [PublicId] uniqueidentifier NOT NULL,
        [UserId] bigint NULL,
        [GuestTokenHash] char(64) NULL,
        [ProductId] bigint NOT NULL,
        [FabricId] bigint NULL,
        [EstimatedPrice] decimal(18,2) NOT NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        [UpdatedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_Configurations] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Configurations_Owner] CHECK (([UserId] IS NOT NULL AND [GuestTokenHash] IS NULL) OR ([UserId] IS NULL AND [GuestTokenHash] IS NOT NULL)),
        CONSTRAINT [FK_Configurations_Fabrics_FabricId] FOREIGN KEY ([FabricId]) REFERENCES [catalog].[Fabrics] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Configurations_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [catalog].[Products] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Configurations_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226211309_AddConfigurations'
)
BEGIN
    CREATE TABLE [configurator].[ConfigurationMeasurements] (
        [ConfigurationId] bigint NOT NULL,
        [MeasurementDefinitionId] bigint NOT NULL,
        [ValueCm] decimal(5,1) NOT NULL,
        CONSTRAINT [PK_ConfigurationMeasurements] PRIMARY KEY ([ConfigurationId], [MeasurementDefinitionId]),
        CONSTRAINT [CK_ConfigurationMeasurements_ValueCm] CHECK ([ValueCm] > 0),
        CONSTRAINT [FK_ConfigurationMeasurements_Configurations_ConfigurationId] FOREIGN KEY ([ConfigurationId]) REFERENCES [configurator].[Configurations] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_ConfigurationMeasurements_MeasurementDefinitions_MeasurementDefinitionId] FOREIGN KEY ([MeasurementDefinitionId]) REFERENCES [configurator].[MeasurementDefinitions] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226211309_AddConfigurations'
)
BEGIN
    CREATE TABLE [configurator].[ConfigurationSelections] (
        [ConfigurationId] bigint NOT NULL,
        [OptionGroupId] bigint NOT NULL,
        [OptionValueId] bigint NULL,
        [TextValue] nvarchar(500) NULL,
        CONSTRAINT [PK_ConfigurationSelections] PRIMARY KEY ([ConfigurationId], [OptionGroupId]),
        CONSTRAINT [CK_ConfigurationSelections_Answer] CHECK (([OptionValueId] IS NOT NULL AND [TextValue] IS NULL) OR ([OptionValueId] IS NULL AND [TextValue] IS NOT NULL)),
        CONSTRAINT [FK_ConfigurationSelections_Configurations_ConfigurationId] FOREIGN KEY ([ConfigurationId]) REFERENCES [configurator].[Configurations] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_ConfigurationSelections_OptionGroups_OptionGroupId] FOREIGN KEY ([OptionGroupId]) REFERENCES [configurator].[OptionGroups] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ConfigurationSelections_OptionValues_OptionValueId] FOREIGN KEY ([OptionValueId]) REFERENCES [configurator].[OptionValues] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226211309_AddConfigurations'
)
BEGIN
    CREATE INDEX [IX_ConfigurationMeasurements_MeasurementDefinitionId] ON [configurator].[ConfigurationMeasurements] ([MeasurementDefinitionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226211309_AddConfigurations'
)
BEGIN
    CREATE INDEX [IX_Configurations_FabricId] ON [configurator].[Configurations] ([FabricId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226211309_AddConfigurations'
)
BEGIN
    CREATE INDEX [IX_Configurations_GuestTokenHash] ON [configurator].[Configurations] ([GuestTokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226211309_AddConfigurations'
)
BEGIN
    CREATE INDEX [IX_Configurations_ProductId] ON [configurator].[Configurations] ([ProductId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226211309_AddConfigurations'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Configurations_PublicId] ON [configurator].[Configurations] ([PublicId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226211309_AddConfigurations'
)
BEGIN
    CREATE INDEX [IX_Configurations_UserId] ON [configurator].[Configurations] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226211309_AddConfigurations'
)
BEGIN
    CREATE INDEX [IX_ConfigurationSelections_OptionGroupId] ON [configurator].[ConfigurationSelections] ([OptionGroupId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226211309_AddConfigurations'
)
BEGIN
    CREATE INDEX [IX_ConfigurationSelections_OptionValueId] ON [configurator].[ConfigurationSelections] ([OptionValueId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226211309_AddConfigurations'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261226211309_AddConfigurations', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226214519_RemoveAddresses'
)
BEGIN
    DROP TABLE [customer].[Addresses];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226214519_RemoveAddresses'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261226214519_RemoveAddresses', N'10.0.16');
END;

COMMIT;
GO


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
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(128) NOT NULL,
        [ProviderKey] nvarchar(128) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(128) NOT NULL,
        [Name] nvarchar(128) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'00000000000000_CreateIdentitySchema', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205215235_CreateReservations'
)
BEGIN
    CREATE TABLE [Reservations] (
        [IdReservation] int NOT NULL IDENTITY,
        [Reference] nvarchar(max) NOT NULL,
        [ClientId] nvarchar(max) NOT NULL,
        [IdChambre] int NOT NULL,
        [DateReservation] datetime2 NOT NULL,
        [DateArrivee] datetime2 NOT NULL,
        [DateDepart] datetime2 NOT NULL,
        [NombrePersonnes] int NOT NULL,
        [MontantTotal] decimal(18,2) NOT NULL,
        [Statut] nvarchar(max) NOT NULL,
        [QrCode] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Reservations] PRIMARY KEY ([IdReservation])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205215235_CreateReservations'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261205215235_CreateReservations', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207174857_CreateChambres'
)
BEGIN
    CREATE TABLE [Chambres] (
        [IdChambre] int NOT NULL IDENTITY,
        [Numero] nvarchar(max) NOT NULL,
        [Etage] int NOT NULL,
        [Capacite] int NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [Statut] nvarchar(max) NOT NULL,
        [TypeChambre] nvarchar(max) NOT NULL,
        [PrixParNuit] decimal(18,2) NOT NULL,
        [ImageUrl] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Chambres] PRIMARY KEY ([IdChambre])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207174857_CreateChambres'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261207174857_CreateChambres', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207182553_CreateHotelTables'
)
BEGIN
    CREATE TABLE [Alertes] (
        [IdAlerte] int NOT NULL IDENTITY,
        [Titre] nvarchar(max) NOT NULL,
        [Message] nvarchar(max) NOT NULL,
        [Type] nvarchar(max) NOT NULL,
        [DateCreation] datetime2 NOT NULL,
        [EstLue] bit NOT NULL,
        [IdReservation] int NULL,
        CONSTRAINT [PK_Alertes] PRIMARY KEY ([IdAlerte]),
        CONSTRAINT [FK_Alertes_Reservations_IdReservation] FOREIGN KEY ([IdReservation]) REFERENCES [Reservations] ([IdReservation]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207182553_CreateHotelTables'
)
BEGIN
    CREATE TABLE [Employes] (
        [IdEmploye] int NOT NULL IDENTITY,
        [UtilisateurId] nvarchar(max) NOT NULL,
        [Nom] nvarchar(max) NOT NULL,
        [Prenom] nvarchar(max) NOT NULL,
        [Email] nvarchar(max) NOT NULL,
        [Telephone] nvarchar(max) NOT NULL,
        [Poste] nvarchar(max) NOT NULL,
        [DateEmbauche] datetime2 NOT NULL,
        [EstActif] bit NOT NULL,
        CONSTRAINT [PK_Employes] PRIMARY KEY ([IdEmploye])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207182553_CreateHotelTables'
)
BEGIN
    CREATE TABLE [ImagesChambres] (
        [IdImage] int NOT NULL IDENTITY,
        [IdChambre] int NOT NULL,
        [ImageUrl] nvarchar(max) NOT NULL,
        [EstPrincipale] bit NOT NULL,
        CONSTRAINT [PK_ImagesChambres] PRIMARY KEY ([IdImage]),
        CONSTRAINT [FK_ImagesChambres_Chambres_IdChambre] FOREIGN KEY ([IdChambre]) REFERENCES [Chambres] ([IdChambre]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207182553_CreateHotelTables'
)
BEGIN
    CREATE TABLE [Paiements] (
        [IdPaiement] int NOT NULL IDENTITY,
        [IdReservation] int NOT NULL,
        [Montant] decimal(18,2) NOT NULL,
        [DatePaiement] datetime2 NOT NULL,
        [ModePaiement] nvarchar(max) NOT NULL,
        [Reference] nvarchar(max) NOT NULL,
        [Statut] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Paiements] PRIMARY KEY ([IdPaiement]),
        CONSTRAINT [FK_Paiements_Reservations_IdReservation] FOREIGN KEY ([IdReservation]) REFERENCES [Reservations] ([IdReservation]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207182553_CreateHotelTables'
)
BEGIN
    CREATE TABLE [TypesChambres] (
        [IdTypeChambre] int NOT NULL IDENTITY,
        [Nom] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [Capacite] int NOT NULL,
        CONSTRAINT [PK_TypesChambres] PRIMARY KEY ([IdTypeChambre])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207182553_CreateHotelTables'
)
BEGIN
    CREATE TABLE [Tarifs] (
        [IdTarif] int NOT NULL IDENTITY,
        [IdTypeChambre] int NOT NULL,
        [PrixParNuit] decimal(18,2) NOT NULL,
        [DateDebut] datetime2 NOT NULL,
        [DateFin] datetime2 NOT NULL,
        CONSTRAINT [PK_Tarifs] PRIMARY KEY ([IdTarif]),
        CONSTRAINT [FK_Tarifs_TypesChambres_IdTypeChambre] FOREIGN KEY ([IdTypeChambre]) REFERENCES [TypesChambres] ([IdTypeChambre]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207182553_CreateHotelTables'
)
BEGIN
    CREATE INDEX [IX_Alertes_IdReservation] ON [Alertes] ([IdReservation]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207182553_CreateHotelTables'
)
BEGIN
    CREATE INDEX [IX_ImagesChambres_IdChambre] ON [ImagesChambres] ([IdChambre]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207182553_CreateHotelTables'
)
BEGIN
    CREATE INDEX [IX_Paiements_IdReservation] ON [Paiements] ([IdReservation]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207182553_CreateHotelTables'
)
BEGIN
    CREATE INDEX [IX_Tarifs_IdTypeChambre] ON [Tarifs] ([IdTypeChambre]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207182553_CreateHotelTables'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261207182553_CreateHotelTables', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207182848_LinkChambreType'
)
BEGIN
    ALTER TABLE [Chambres] ADD [IdTypeChambre] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207182848_LinkChambreType'
)
BEGIN
    CREATE INDEX [IX_Chambres_IdTypeChambre] ON [Chambres] ([IdTypeChambre]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207182848_LinkChambreType'
)
BEGIN
    ALTER TABLE [Chambres] ADD CONSTRAINT [FK_Chambres_TypesChambres_IdTypeChambre] FOREIGN KEY ([IdTypeChambre]) REFERENCES [TypesChambres] ([IdTypeChambre]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207182848_LinkChambreType'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261207182848_LinkChambreType', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207212643_CreateClients'
)
BEGIN
    CREATE TABLE [Clients] (
        [IdClient] int NOT NULL IDENTITY,
        [UtilisateurId] nvarchar(450) NULL,
        [Nom] nvarchar(max) NOT NULL,
        [Prenom] nvarchar(max) NOT NULL,
        [Email] nvarchar(max) NOT NULL,
        [Telephone] nvarchar(max) NOT NULL,
        [Adresse] nvarchar(max) NOT NULL,
        [Ville] nvarchar(max) NOT NULL,
        [Pays] nvarchar(max) NOT NULL,
        [DateInscription] datetime2 NOT NULL,
        [EstActif] bit NOT NULL,
        CONSTRAINT [PK_Clients] PRIMARY KEY ([IdClient]),
        CONSTRAINT [FK_Clients_AspNetUsers_UtilisateurId] FOREIGN KEY ([UtilisateurId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207212643_CreateClients'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Clients_UtilisateurId] ON [Clients] ([UtilisateurId]) WHERE [UtilisateurId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207212643_CreateClients'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261207212643_CreateClients', N'10.0.16');
END;

COMMIT;
GO


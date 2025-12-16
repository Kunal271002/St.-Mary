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
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    IF SCHEMA_ID(N'stmary') IS NULL EXEC(N'CREATE SCHEMA [stmary];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[Activity] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(max) NOT NULL,
        [Heading] nvarchar(max) NOT NULL,
        [WriteUp] nvarchar(max) NOT NULL,
        [Url] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Activity] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[AspNetRoles] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[AspNetUsers] (
        [Id] int NOT NULL IDENTITY,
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
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[Authors] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [Designation] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [ImageUrl] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Authors] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[Contents] (
        [Id] int NOT NULL IDENTITY,
        [Url] nvarchar(max) NOT NULL,
        [Type] int NOT NULL,
        [Post] nvarchar(max) NOT NULL,
        [IsDeleted] bit NOT NULL,
        [Created] datetime2 NOT NULL,
        [Modified] datetime2 NOT NULL,
        CONSTRAINT [PK_Contents] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[Article] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(max) NOT NULL,
        [ArticleImageUrl] nvarchar(max) NOT NULL,
        [WriteUp] nvarchar(max) NOT NULL,
        [Author] nvarchar(max) NOT NULL,
        [AuthorImageUrl] nvarchar(max) NOT NULL,
        [Designation] nvarchar(max) NOT NULL,
        [Category] nvarchar(max) NOT NULL,
        [Value] nvarchar(max) NOT NULL,
        [ActivityId] int NOT NULL,
        [Created] datetime2 NULL,
        [Modified] datetime2 NULL,
        CONSTRAINT [PK_Article] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Article_Activity_ActivityId] FOREIGN KEY ([ActivityId]) REFERENCES [stmary].[Activity] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[Benefit] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(max) NOT NULL,
        [ImageUrl] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [BenefitUrl] nvarchar(max) NOT NULL,
        [Brief] nvarchar(max) NOT NULL,
        [ActivityId] int NULL,
        CONSTRAINT [PK_Benefit] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Benefit_Activity_ActivityId] FOREIGN KEY ([ActivityId]) REFERENCES [stmary].[Activity] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[Schedule] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(max) NOT NULL,
        [Heading] nvarchar(max) NOT NULL,
        [Hour] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [ActivityId] int NULL,
        CONSTRAINT [PK_Schedule] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Schedule_Activity_ActivityId] FOREIGN KEY ([ActivityId]) REFERENCES [stmary].[Activity] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] int NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [stmary].[AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[AdmissionForms] (
        [Id] int NOT NULL IDENTITY,
        [AdmissionDate] datetime2 NULL,
        [Phone] nvarchar(max) NOT NULL,
        [Email] nvarchar(max) NOT NULL,
        [EmergencyContact] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NULL,
        [CreatedByUserId] int NOT NULL,
        CONSTRAINT [PK_AdmissionForms] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AdmissionForms_AspNetUsers_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [stmary].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [stmary].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[AspNetUserLogins] (
        [LoginProvider] nvarchar(128) NOT NULL,
        [ProviderKey] nvarchar(128) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] int NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [stmary].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[AspNetUserRoles] (
        [UserId] int NOT NULL,
        [RoleId] int NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [stmary].[AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [stmary].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[AspNetUserTokens] (
        [UserId] int NOT NULL,
        [LoginProvider] nvarchar(128) NOT NULL,
        [Name] nvarchar(128) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [stmary].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[SchoolEvents] (
        [Id] int NOT NULL IDENTITY,
        [DetailId] int NOT NULL,
        [Title] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [ImageUrl] nvarchar(max) NOT NULL,
        [VideoThumbnail] nvarchar(max) NOT NULL,
        [VideoUrl] nvarchar(max) NOT NULL,
        [VideoTitle] nvarchar(max) NOT NULL,
        [VideoDescription] nvarchar(max) NOT NULL,
        [Quote] nvarchar(max) NOT NULL,
        [QuoteAuthor] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [ModifiedAt] datetime2 NOT NULL,
        [AuthorId] int NOT NULL,
        CONSTRAINT [PK_SchoolEvents] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SchoolEvents_Authors_AuthorId] FOREIGN KEY ([AuthorId]) REFERENCES [stmary].[Authors] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[Note] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(max) NOT NULL,
        [WriteUp] nvarchar(max) NOT NULL,
        [ArticleId] int NULL,
        CONSTRAINT [PK_Note] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Note_Article_ArticleId] FOREIGN KEY ([ArticleId]) REFERENCES [stmary].[Article] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[Parents] (
        [Id] int NOT NULL IDENTITY,
        [Surname] nvarchar(max) NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Age] nvarchar(max) NOT NULL,
        [Qualification] nvarchar(max) NOT NULL,
        [Occupation] nvarchar(max) NOT NULL,
        [MonthlyIncome] nvarchar(max) NOT NULL,
        [Mobile] nvarchar(max) NOT NULL,
        [ParentTypeId] int NOT NULL,
        [AdmissionFormId] int NOT NULL,
        CONSTRAINT [PK_Parents] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Parents_AdmissionForms_AdmissionFormId] FOREIGN KEY ([AdmissionFormId]) REFERENCES [stmary].[AdmissionForms] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[Pupils] (
        [Id] int NOT NULL IDENTITY,
        [Surname] nvarchar(max) NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [BirthDate] datetime2 NULL,
        [BirthPlace] nvarchar(max) NOT NULL,
        [Religon] nvarchar(max) NOT NULL,
        [MotherTounge] nvarchar(max) NOT NULL,
        [LastSchool] nvarchar(max) NOT NULL,
        [IsNewAdmission] bit NOT NULL,
        [AdmissionFormId] int NOT NULL,
        CONSTRAINT [PK_Pupils] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Pupils_AdmissionForms_AdmissionFormId] FOREIGN KEY ([AdmissionFormId]) REFERENCES [stmary].[AdmissionForms] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[SocialLinks] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(max) NOT NULL,
        [Icon] nvarchar(max) NOT NULL,
        [Url] nvarchar(max) NOT NULL,
        [SchoolEventId] int NULL,
        CONSTRAINT [PK_SocialLinks] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SocialLinks_SchoolEvents_SchoolEventId] FOREIGN KEY ([SchoolEventId]) REFERENCES [stmary].[SchoolEvents] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE TABLE [stmary].[Tag] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(max) NOT NULL,
        [Url] nvarchar(max) NOT NULL,
        [SchoolEventId] int NULL,
        CONSTRAINT [PK_Tag] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Tag_SchoolEvents_SchoolEventId] FOREIGN KEY ([SchoolEventId]) REFERENCES [stmary].[SchoolEvents] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE INDEX [IX_AdmissionForms_CreatedByUserId] ON [stmary].[AdmissionForms] ([CreatedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE INDEX [IX_Article_ActivityId] ON [stmary].[Article] ([ActivityId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [stmary].[AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [stmary].[AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [stmary].[AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [stmary].[AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [stmary].[AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [stmary].[AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [stmary].[AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE INDEX [IX_Benefit_ActivityId] ON [stmary].[Benefit] ([ActivityId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE INDEX [IX_Note_ArticleId] ON [stmary].[Note] ([ArticleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE INDEX [IX_Parents_AdmissionFormId] ON [stmary].[Parents] ([AdmissionFormId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Pupils_AdmissionFormId] ON [stmary].[Pupils] ([AdmissionFormId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE INDEX [IX_Schedule_ActivityId] ON [stmary].[Schedule] ([ActivityId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE INDEX [IX_SchoolEvents_AuthorId] ON [stmary].[SchoolEvents] ([AuthorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE INDEX [IX_SocialLinks_SchoolEventId] ON [stmary].[SocialLinks] ([SchoolEventId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    CREATE INDEX [IX_Tag_SchoolEventId] ON [stmary].[Tag] ([SchoolEventId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250407170908_Initial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250407170908_Initial', N'9.0.3');
END;

COMMIT;
GO
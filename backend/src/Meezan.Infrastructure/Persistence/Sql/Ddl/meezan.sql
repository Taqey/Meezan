IF OBJECT_ID(N'[app].[__MeezanMigrations]') IS NULL
BEGIN
    IF SCHEMA_ID(N'app') IS NULL EXEC(N'CREATE SCHEMA [app];');
    CREATE TABLE [app].[__MeezanMigrations] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___MeezanMigrations] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    IF SCHEMA_ID(N'app') IS NULL EXEC(N'CREATE SCHEMA [app];');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    IF SCHEMA_ID(N'assistant') IS NULL EXEC(N'CREATE SCHEMA [assistant];');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    IF SCHEMA_ID(N'market') IS NULL EXEC(N'CREATE SCHEMA [market];');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    IF SCHEMA_ID(N'money') IS NULL EXEC(N'CREATE SCHEMA [money];');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    IF SCHEMA_ID(N'identity') IS NULL EXEC(N'CREATE SCHEMA [identity];');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [market].[AssetManagers] (
        [Id] int NOT NULL IDENTITY,
        [Code] nvarchar(40) NOT NULL,
        [NameAr] nvarchar(150) NOT NULL,
        [NameEn] nvarchar(150) NOT NULL,
        [Logo] nvarchar(300) NULL,
        CONSTRAINT [PK_AssetManagers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [assistant].[Assumptions] (
        [Key] nvarchar(60) NOT NULL,
        [Value] decimal(9,4) NOT NULL,
        [AsOf] date NOT NULL,
        [Source] nvarchar(200) NULL,
        [UpdatedAt] datetime2(3) NOT NULL,
        [UpdatedBy] nvarchar(256) NULL,
        CONSTRAINT [PK_Assumptions] PRIMARY KEY ([Key])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [money].[ExpenseCategories] (
        [Id] int NOT NULL IDENTITY,
        [ParentId] int NULL,
        [Slug] nvarchar(60) NOT NULL,
        [NameAr] nvarchar(60) NOT NULL,
        [NameEn] nvarchar(60) NOT NULL,
        [IsEssential] bit NOT NULL,
        [Keywords] nvarchar(1000) NOT NULL,
        [SortOrder] smallint NOT NULL,
        [UsualRank] tinyint NULL,
        [UsualAmount] decimal(18,2) NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_ExpenseCategories] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ExpenseCategories_Parent] CHECK ([ParentId] <> [Id]),
        CONSTRAINT [CK_ExpenseCategories_Usual] CHECK (([UsualRank] IS NULL AND [UsualAmount] IS NULL) OR ([UsualRank] IS NOT NULL AND [UsualAmount] > 0)),
        CONSTRAINT [FK_ExpenseCategories_ExpenseCategories_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [money].[ExpenseCategories] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [market].[FundCategories] (
        [Id] int NOT NULL IDENTITY,
        [ParentId] int NULL,
        [Slug] nvarchar(60) NOT NULL,
        [NameAr] nvarchar(100) NOT NULL,
        [NameEn] nvarchar(100) NOT NULL,
        [NoteAr] nvarchar(200) NULL,
        [NoteEn] nvarchar(200) NULL,
        [SortOrder] smallint NOT NULL,
        CONSTRAINT [PK_FundCategories] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_FundCategories_Parent] CHECK ([ParentId] <> [Id]),
        CONSTRAINT [FK_FundCategories_FundCategories_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [market].[FundCategories] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [market].[GoldQuotes] (
        [Karat] tinyint NOT NULL,
        [PricePerGram] decimal(18,4) NOT NULL,
        [PricedOn] date NOT NULL,
        [Source] nvarchar(100) NOT NULL,
        [UpdatedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_GoldQuotes] PRIMARY KEY ([Karat]),
        CONSTRAINT [CK_GoldQuotes_Karat] CHECK ([Karat] BETWEEN 1 AND 24),
        CONSTRAINT [CK_GoldQuotes_Price] CHECK ([PricePerGram] > 0)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [market].[Indices] (
        [Id] int NOT NULL IDENTITY,
        [Code] nvarchar(16) NOT NULL,
        [OfficialNameAr] nvarchar(200) NOT NULL,
        [NameAr] nvarchar(60) NOT NULL,
        [NameEn] nvarchar(60) NOT NULL,
        [Value] decimal(18,4) NULL,
        [ChangePct] decimal(9,4) NULL,
        [AsOf] datetime2(3) NULL,
        [Source] nvarchar(60) NULL,
        CONSTRAINT [PK_Indices] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [app].[JobSettings] (
        [Name] nvarchar(60) NOT NULL,
        [IsEnabled] bit NOT NULL,
        [Schedule] nvarchar(60) NOT NULL,
        [LastRunAt] datetime2(3) NULL,
        [LastRunSucceeded] bit NULL,
        [UpdatedAt] datetime2(3) NOT NULL,
        [UpdatedBy] nvarchar(256) NULL,
        CONSTRAINT [PK_JobSettings] PRIMARY KEY ([Name])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [app].[LegalDocuments] (
        [Id] int NOT NULL IDENTITY,
        [Kind] nvarchar(24) NOT NULL,
        [Version] int NOT NULL,
        [SectionsAr] nvarchar(max) NOT NULL,
        [SectionsEn] nvarchar(max) NOT NULL,
        [IsDraft] bit NOT NULL,
        [PublishedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_LegalDocuments] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_LegalDocuments_Kind] CHECK ([Kind] IN (N'terms', N'privacy', N'faq')),
        CONSTRAINT [CK_LegalDocuments_Sections] CHECK (ISJSON([SectionsAr]) = 1 AND ISJSON([SectionsEn]) = 1),
        CONSTRAINT [CK_LegalDocuments_Version] CHECK ([Version] >= 1)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [app].[OutboxMessages] (
        [Id] bigint NOT NULL IDENTITY,
        [Type] nvarchar(60) NOT NULL,
        [Payload] nvarchar(max) NOT NULL,
        [OccurredAt] datetime2(3) NOT NULL,
        [ProcessedAt] datetime2(3) NULL,
        [Attempts] int NOT NULL,
        [AvailableAt] datetime2(3) NOT NULL,
        [LastError] nvarchar(1000) NULL,
        CONSTRAINT [PK_OutboxMessages] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_OutboxMessages_Payload] CHECK (ISJSON([Payload]) = 1)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [identity].[Roles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [market].[Sectors] (
        [Id] int NOT NULL IDENTITY,
        [Slug] nvarchar(60) NOT NULL,
        [NameAr] nvarchar(100) NOT NULL,
        [NameEn] nvarchar(100) NOT NULL,
        [Icon] nvarchar(40) NOT NULL,
        [IsFinancial] bit NOT NULL,
        CONSTRAINT [PK_Sectors] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [app].[SystemSettings] (
        [Key] nvarchar(100) NOT NULL,
        [Value] nvarchar(4000) NOT NULL,
        [Description] nvarchar(400) NULL,
        [UpdatedAt] datetime2(3) NOT NULL,
        [UpdatedBy] nvarchar(256) NULL,
        CONSTRAINT [PK_SystemSettings] PRIMARY KEY ([Key])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [identity].[Users] (
        [Id] nvarchar(450) NOT NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(32) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [market].[Funds] (
        [Id] int NOT NULL IDENTITY,
        [Code] nvarchar(16) NOT NULL,
        [OfficialNameAr] nvarchar(250) NOT NULL,
        [OfficialNameEn] nvarchar(250) NULL,
        [DisplayName] nvarchar(100) NULL,
        [DisplayNameEn] nvarchar(100) NULL,
        [NameAr] AS COALESCE([DisplayName], [OfficialNameAr]) PERSISTED,
        [NameEn] AS COALESCE([DisplayNameEn], [OfficialNameEn], [DisplayName], [OfficialNameAr]) PERSISTED,
        [AssetManagerId] int NOT NULL,
        [Logo] nvarchar(300) NULL,
        [Currency] nchar(3) NOT NULL,
        [IsShariah] bit NOT NULL,
        [RiskLevel] tinyint NULL,
        [ManagementFeePct] decimal(9,4) NULL,
        [MinimumAr] nvarchar(60) NULL,
        [MinimumEn] nvarchar(60) NULL,
        [InceptionOn] date NULL,
        [TracksIndexId] int NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Funds] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Funds_Code] CHECK (LEN([Code]) > 0),
        CONSTRAINT [CK_Funds_Fee] CHECK ([ManagementFeePct] > 0 AND [ManagementFeePct] <= 100),
        CONSTRAINT [CK_Funds_RiskLevel] CHECK ([RiskLevel] BETWEEN 1 AND 3),
        CONSTRAINT [FK_Funds_AssetManagers_AssetManagerId] FOREIGN KEY ([AssetManagerId]) REFERENCES [market].[AssetManagers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Funds_Indices_TracksIndexId] FOREIGN KEY ([TracksIndexId]) REFERENCES [market].[Indices] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [identity].[RoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_RoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoleClaims_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [identity].[Roles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [market].[Stocks] (
        [Id] int NOT NULL IDENTITY,
        [Ticker] nvarchar(16) NOT NULL,
        [OfficialNameAr] nvarchar(200) NOT NULL,
        [OfficialNameEn] nvarchar(200) NULL,
        [DisplayName] nvarchar(100) NULL,
        [DisplayNameEn] nvarchar(100) NULL,
        [NameAr] AS COALESCE([DisplayName], [OfficialNameAr]) PERSISTED,
        [NameEn] AS COALESCE([DisplayNameEn], [OfficialNameEn], [DisplayName], [OfficialNameAr]) PERSISTED,
        [SectorId] int NULL,
        [Logo] nvarchar(300) NULL,
        [Currency] nchar(3) NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Stocks] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Stocks_Ticker] CHECK (LEN([Ticker]) > 0),
        CONSTRAINT [FK_Stocks_Sectors_SectorId] FOREIGN KEY ([SectorId]) REFERENCES [market].[Sectors] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [assistant].[Assessments] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Version] int NOT NULL,
        [Answers] nvarchar(2000) NOT NULL,
        [StartedAt] datetime2(3) NOT NULL,
        [UpdatedAt] datetime2(3) NOT NULL,
        [CompletedAt] datetime2(3) NULL,
        [MonthlyAmount] decimal(18,2) NULL,
        [LumpSum] decimal(18,2) NOT NULL,
        [Way] nvarchar(24) NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Assessments] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Assessments_Amounts] CHECK (([MonthlyAmount] IS NULL OR [MonthlyAmount] >= 0) AND [LumpSum] >= 0),
        CONSTRAINT [CK_Assessments_Answers] CHECK (ISJSON([Answers]) = 1),
        CONSTRAINT [CK_Assessments_Way] CHECK ([Way] IN (N'funds', N'stocks')),
        CONSTRAINT [FK_Assessments_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [money].[Commitments] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Type] nvarchar(24) NOT NULL,
        [Name] nvarchar(100) NULL,
        [Amount] decimal(18,2) NOT NULL,
        [EveryMonths] tinyint NOT NULL,
        [NextDue] date NOT NULL,
        [DueDayKnown] bit NOT NULL,
        [PaymentsLeft] smallint NULL,
        [PaymentsTotal] smallint NULL,
        [YearlyRatePct] decimal(9,4) NULL,
        [CashPrice] decimal(18,2) NULL,
        [AlreadyReserved] decimal(18,2) NOT NULL,
        [ReservedFrom] date NOT NULL,
        [GameyaStartMonth] date NULL,
        [GameyaPayout] decimal(18,2) NULL,
        [GameyaPayoutMonth] date NULL,
        [PayoutReceivedOn] date NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        [RemovedAt] datetime2(3) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Commitments] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Commitments_Amounts] CHECK ([Amount] > 0 AND [AlreadyReserved] >= 0),
        CONSTRAINT [CK_Commitments_CashPrice] CHECK ([CashPrice] > 0),
        CONSTRAINT [CK_Commitments_EveryMonths] CHECK ([EveryMonths] BETWEEN 0 AND 60),
        CONSTRAINT [CK_Commitments_Gameya] CHECK (([Type] = N'gameya' AND [GameyaStartMonth] IS NOT NULL AND [GameyaPayout] > 0 AND [GameyaPayout] IS NOT NULL AND [GameyaPayoutMonth] >= [GameyaStartMonth] AND [GameyaPayoutMonth] IS NOT NULL) OR ([Type] <> N'gameya' AND [GameyaStartMonth] IS NULL AND [GameyaPayout] IS NULL AND [GameyaPayoutMonth] IS NULL AND [PayoutReceivedOn] IS NULL)),
        CONSTRAINT [CK_Commitments_PaymentsLeft] CHECK ([PaymentsLeft] >= 0 AND ([PaymentsTotal] IS NULL OR [PaymentsLeft] <= [PaymentsTotal])),
        CONSTRAINT [CK_Commitments_Rate] CHECK ([YearlyRatePct] BETWEEN 0 AND 1000),
        CONSTRAINT [CK_Commitments_Type] CHECK ([Type] IN (N'school', N'gameya', N'mobile', N'appliances', N'fittings', N'car', N'flat', N'loan', N'creditCard', N'borrowed', N'carLicence', N'insurance', N'eid', N'ramadan', N'summer', N'other')),
        CONSTRAINT [FK_Commitments_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [app].[DeviceTokens] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Token] nvarchar(300) NOT NULL,
        [Platform] nvarchar(24) NOT NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        [LastSeenAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_DeviceTokens] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_DeviceTokens_Platform] CHECK ([Platform] IN (N'android', N'ios')),
        CONSTRAINT [FK_DeviceTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [money].[Expenses] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClientId] nvarchar(64) NOT NULL,
        [CategoryId] int NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [SpentOn] date NOT NULL,
        [Note] nvarchar(200) NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        [UpdatedAt] datetime2(3) NULL,
        CONSTRAINT [PK_Expenses] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Expenses_Amount] CHECK ([Amount] > 0),
        CONSTRAINT [FK_Expenses_ExpenseCategories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [money].[ExpenseCategories] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Expenses_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [money].[IncomeSources] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Kind] nvarchar(24) NOT NULL,
        [UsualAmount] decimal(18,2) NULL,
        [FromDay] tinyint NULL,
        [ToDay] tinyint NULL,
        [UpdatedAt] datetime2(3) NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_IncomeSources] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_IncomeSources_Amount] CHECK ([UsualAmount] >= 0),
        CONSTRAINT [CK_IncomeSources_Kind] CHECK ([Kind] IN (N'salary', N'freelance', N'daily', N'business')),
        CONSTRAINT [CK_IncomeSources_Payday] CHECK (([FromDay] IS NULL AND [ToDay] IS NULL) OR ([Kind] = N'salary' AND [FromDay] IS NOT NULL AND [ToDay] IS NOT NULL AND [FromDay] BETWEEN 1 AND 31 AND [ToDay] BETWEEN 1 AND 31)),
        CONSTRAINT [FK_IncomeSources_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [app].[LegalAcceptances] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [LegalDocumentId] int NOT NULL,
        [AcceptedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_LegalAcceptances] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LegalAcceptances_LegalDocuments_LegalDocumentId] FOREIGN KEY ([LegalDocumentId]) REFERENCES [app].[LegalDocuments] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LegalAcceptances_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [app].[LessonProgress] (
        [UserId] nvarchar(450) NOT NULL,
        [LessonSlug] nvarchar(120) NOT NULL,
        [CompletedAt] datetime2(3) NOT NULL,
        [QuizScorePct] tinyint NULL,
        CONSTRAINT [PK_LessonProgress] PRIMARY KEY ([UserId], [LessonSlug]),
        CONSTRAINT [CK_LessonProgress_QuizScore] CHECK ([QuizScorePct] <= 100),
        CONSTRAINT [FK_LessonProgress_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [money].[MoneySetups] (
        [UserId] nvarchar(450) NOT NULL,
        [SetupOn] date NOT NULL,
        [SalaryArrivedOn] date NULL,
        [PlannedEssentials] decimal(18,2) NULL,
        [CommitmentsDone] bit NOT NULL,
        [SavingsDone] bit NOT NULL,
        [UpdatedAt] datetime2(3) NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_MoneySetups] PRIMARY KEY ([UserId]),
        CONSTRAINT [CK_MoneySetups_Essentials] CHECK ([PlannedEssentials] >= 0),
        CONSTRAINT [FK_MoneySetups_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [money].[Payments] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClientId] nvarchar(64) NOT NULL,
        [Kind] nvarchar(24) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [ReceivedOn] date NOT NULL,
        [StartsPeriod] bit NOT NULL,
        [Destination] nvarchar(24) NOT NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_Payments] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Payments_Amount] CHECK ([Amount] > 0),
        CONSTRAINT [CK_Payments_Destination] CHECK ([Destination] IN (N'keep', N'savings', N'debt')),
        CONSTRAINT [CK_Payments_Kind] CHECK ([Kind] IN (N'salary', N'bonus', N'job', N'daily', N'ownerDraw', N'other')),
        CONSTRAINT [FK_Payments_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [money].[Periods] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [StartOn] date NOT NULL,
        [EndOn] date NULL,
        [StartedBy] nvarchar(24) NOT NULL,
        [CarriedIn] decimal(18,2) NOT NULL,
        [LeftoverTo] nvarchar(24) NULL,
        [LeftoverAmount] decimal(18,2) NULL,
        [ClosedAt] datetime2(3) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Periods] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Periods_Dates] CHECK ([EndOn] > [StartOn]),
        CONSTRAINT [CK_Periods_Leftover] CHECK (([LeftoverTo] IS NULL AND [LeftoverAmount] IS NULL) OR ([LeftoverTo] IS NOT NULL AND [LeftoverAmount] IS NOT NULL)),
        CONSTRAINT [CK_Periods_LeftoverTo] CHECK ([LeftoverTo] IN (N'savings', N'keep')),
        CONSTRAINT [CK_Periods_StartedBy] CHECK ([StartedBy] IN (N'calendar', N'payment')),
        CONSTRAINT [FK_Periods_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [identity].[PersonalDetails] (
        [UserId] nvarchar(450) NOT NULL,
        [FirstName] nvarchar(60) NOT NULL,
        [LastName] nvarchar(60) NOT NULL,
        [BirthYear] smallint NOT NULL,
        [Gender] nvarchar(24) NOT NULL,
        [Dependants] tinyint NOT NULL,
        [HasSecondIncome] bit NULL,
        [UpdatedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_PersonalDetails] PRIMARY KEY ([UserId]),
        CONSTRAINT [CK_PersonalDetails_BirthYear] CHECK ([BirthYear] BETWEEN 1900 AND 2100),
        CONSTRAINT [CK_PersonalDetails_Dependants] CHECK ([Dependants] <= 30),
        CONSTRAINT [CK_PersonalDetails_Gender] CHECK ([Gender] IN (N'male', N'female')),
        CONSTRAINT [FK_PersonalDetails_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [identity].[RecoveryCodes] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [CodeHash] nvarchar(128) NOT NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        [UsedAt] datetime2(3) NULL,
        CONSTRAINT [PK_RecoveryCodes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RecoveryCodes_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [identity].[RefreshTokens] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [TokenHash] nvarchar(88) NOT NULL,
        [FamilyId] uniqueidentifier NOT NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        [ExpiresAt] datetime2(3) NOT NULL,
        [RevokedAt] datetime2(3) NULL,
        CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_RefreshTokens_Expiry] CHECK ([ExpiresAt] > [CreatedAt]),
        CONSTRAINT [FK_RefreshTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [assistant].[SavedDecisions] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Tool] nvarchar(40) NOT NULL,
        [Inputs] nvarchar(2000) NOT NULL,
        [SavedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_SavedDecisions] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_SavedDecisions_Inputs] CHECK (ISJSON([Inputs]) = 1),
        CONSTRAINT [FK_SavedDecisions_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [money].[SavingsAccounts] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Kind] nvarchar(24) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Place] nvarchar(100) NULL,
        [MaturesOn] date NULL,
        [CountsForEmergency] bit NOT NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        [UpdatedAt] datetime2(3) NOT NULL,
        [RemovedAt] datetime2(3) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_SavingsAccounts] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_SavingsAccounts_Amount] CHECK ([Amount] >= 0),
        CONSTRAINT [CK_SavingsAccounts_Kind] CHECK ([Kind] IN (N'cash', N'certificate', N'gold', N'funds', N'currency')),
        CONSTRAINT [FK_SavingsAccounts_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [app].[SupportMessages] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Topic] nvarchar(24) NOT NULL,
        [Message] nvarchar(2000) NOT NULL,
        [About] nvarchar(200) NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        [HandledAt] datetime2(3) NULL,
        CONSTRAINT [PK_SupportMessages] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_SupportMessages_Message] CHECK (LEN([Message]) > 0),
        CONSTRAINT [CK_SupportMessages_Topic] CHECK ([Topic] IN (N'bug', N'wrongNumber', N'idea', N'other')),
        CONSTRAINT [FK_SupportMessages_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [identity].[UserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_UserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserClaims_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [identity].[UserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_UserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_UserLogins_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [identity].[UserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [identity].[Roles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [app].[UserSettings] (
        [UserId] nvarchar(450) NOT NULL,
        [Language] nvarchar(24) NOT NULL,
        [Theme] nvarchar(24) NOT NULL,
        [HideAmounts] bit NOT NULL,
        [NotifyDueDates] bit NOT NULL,
        [NotifyOverspend] bit NOT NULL,
        [NotifyPayday] bit NOT NULL,
        [UpdatedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_UserSettings] PRIMARY KEY ([UserId]),
        CONSTRAINT [CK_UserSettings_Language] CHECK ([Language] IN (N'ar', N'en')),
        CONSTRAINT [CK_UserSettings_Theme] CHECK ([Theme] IN (N'light', N'dark', N'system')),
        CONSTRAINT [FK_UserSettings_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [identity].[UserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_UserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_UserTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [market].[FundCategoryAssignments] (
        [FundId] int NOT NULL,
        [FundCategoryId] int NOT NULL,
        [Origin] nvarchar(24) NOT NULL,
        [AssignedBy] nvarchar(256) NULL,
        [AssignedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_FundCategoryAssignments] PRIMARY KEY ([FundId]),
        CONSTRAINT [CK_FundCategoryAssignments_Origin] CHECK ([Origin] IN (N'auto', N'manual')),
        CONSTRAINT [FK_FundCategoryAssignments_FundCategories_FundCategoryId] FOREIGN KEY ([FundCategoryId]) REFERENCES [market].[FundCategories] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_FundCategoryAssignments_Funds_FundId] FOREIGN KEY ([FundId]) REFERENCES [market].[Funds] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [market].[FundPerformance] (
        [FundId] int NOT NULL,
        [Price] decimal(18,4) NOT NULL,
        [ChangePct] decimal(9,4) NULL,
        [Return1M] decimal(9,4) NULL,
        [Return3M] decimal(9,4) NULL,
        [Return6M] decimal(9,4) NULL,
        [Return1Y] decimal(9,4) NULL,
        [Return3Y] decimal(9,4) NULL,
        [Volatility] decimal(9,4) NULL,
        [MaxDrawdown] decimal(9,4) NULL,
        [Consistency] decimal(9,4) NULL,
        [Score] decimal(9,4) NULL,
        [Size] decimal(18,2) NULL,
        [PriceOn] date NOT NULL,
        [UpdatedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_FundPerformance] PRIMARY KEY ([FundId]),
        CONSTRAINT [CK_FundPerformance_Price] CHECK ([Price] > 0),
        CONSTRAINT [CK_FundPerformance_Risk] CHECK ([Volatility] >= 0 AND [MaxDrawdown] BETWEEN 0 AND 100),
        CONSTRAINT [CK_FundPerformance_Size] CHECK ([Size] >= 0),
        CONSTRAINT [FK_FundPerformance_Funds_FundId] FOREIGN KEY ([FundId]) REFERENCES [market].[Funds] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [app].[Alerts] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [StockId] int NULL,
        [FundId] int NULL,
        [Rule] nvarchar(24) NOT NULL,
        [Threshold] decimal(18,4) NULL,
        [IsOn] bit NOT NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        [LastTriggeredAt] datetime2(3) NULL,
        CONSTRAINT [PK_Alerts] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Alerts_Rule] CHECK ([Rule] IN (N'priceAbove', N'priceBelow', N'belowFairValue', N'shariahChanged')),
        CONSTRAINT [CK_Alerts_Target] CHECK (([StockId] IS NULL AND [FundId] IS NOT NULL) OR ([StockId] IS NOT NULL AND [FundId] IS NULL)),
        CONSTRAINT [CK_Alerts_Threshold] CHECK (([Rule] IN (N'priceAbove', N'priceBelow') AND [Threshold] IS NOT NULL AND [Threshold] > 0) OR ([Rule] NOT IN (N'priceAbove', N'priceBelow') AND [Threshold] IS NULL)),
        CONSTRAINT [FK_Alerts_Funds_FundId] FOREIGN KEY ([FundId]) REFERENCES [market].[Funds] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Alerts_Stocks_StockId] FOREIGN KEY ([StockId]) REFERENCES [market].[Stocks] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Alerts_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [app].[Favourites] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [StockId] int NULL,
        [FundId] int NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_Favourites] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Favourites_Target] CHECK (([StockId] IS NULL AND [FundId] IS NOT NULL) OR ([StockId] IS NOT NULL AND [FundId] IS NULL)),
        CONSTRAINT [FK_Favourites_Funds_FundId] FOREIGN KEY ([FundId]) REFERENCES [market].[Funds] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Favourites_Stocks_StockId] FOREIGN KEY ([StockId]) REFERENCES [market].[Stocks] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Favourites_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [market].[IndexConstituents] (
        [IndexId] int NOT NULL,
        [StockId] int NOT NULL,
        [WeightPct] decimal(9,4) NULL,
        CONSTRAINT [PK_IndexConstituents] PRIMARY KEY ([IndexId], [StockId]),
        CONSTRAINT [CK_IndexConstituents_Weight] CHECK ([WeightPct] BETWEEN 0 AND 100),
        CONSTRAINT [FK_IndexConstituents_Indices_IndexId] FOREIGN KEY ([IndexId]) REFERENCES [market].[Indices] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_IndexConstituents_Stocks_StockId] FOREIGN KEY ([StockId]) REFERENCES [market].[Stocks] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [money].[PortfolioPicks] (
        [UserId] nvarchar(450) NOT NULL,
        [StockId] int NOT NULL,
        [AddedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_PortfolioPicks] PRIMARY KEY ([UserId], [StockId]),
        CONSTRAINT [FK_PortfolioPicks_Stocks_StockId] FOREIGN KEY ([StockId]) REFERENCES [market].[Stocks] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_PortfolioPicks_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [market].[ShariahOpinions] (
        [Id] int NOT NULL IDENTITY,
        [StockId] int NOT NULL,
        [Source] nvarchar(40) NOT NULL,
        [State] nvarchar(24) NOT NULL,
        [Percentage] decimal(9,4) NULL,
        [Note] nvarchar(1000) NULL,
        [DocumentUrl] nvarchar(400) NULL,
        [SourceUpdatedOn] date NULL,
        [FetchedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_ShariahOpinions] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ShariahOpinions_State] CHECK ([State] IN (N'compliant', N'nonCompliant', N'mixed', N'unknown')),
        CONSTRAINT [FK_ShariahOpinions_Stocks_StockId] FOREIGN KEY ([StockId]) REFERENCES [market].[Stocks] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [market].[ShariahVerdicts] (
        [StockId] int NOT NULL,
        [State] nvarchar(24) NOT NULL,
        [DecidedBy] nvarchar(400) NOT NULL,
        [ActivityOk] bit NULL,
        [ActivityAr] nvarchar(200) NULL,
        [ActivityEn] nvarchar(200) NULL,
        [HasBoard] bit NOT NULL,
        [ProhibitedIncomePct] decimal(9,4) NULL,
        [InterestDebtPct] decimal(9,4) NULL,
        [MusaffaRatePct] decimal(9,4) NULL,
        [SpRatePct] decimal(9,4) NULL,
        [AaoifiIncomePerShare] decimal(18,6) NULL,
        [FaisalRatePct] decimal(9,4) NULL,
        [IsManual] bit NOT NULL,
        [DecidedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_ShariahVerdicts] PRIMARY KEY ([StockId]),
        CONSTRAINT [CK_ShariahVerdicts_DecidedBy] CHECK (ISJSON([DecidedBy]) = 1 AND ([State] <> N'compliant' OR [IsManual] = 1 OR [DecidedBy] <> N'[]')),
        CONSTRAINT [CK_ShariahVerdicts_State] CHECK ([State] IN (N'compliant', N'nonCompliant', N'unknown')),
        CONSTRAINT [FK_ShariahVerdicts_Stocks_StockId] FOREIGN KEY ([StockId]) REFERENCES [market].[Stocks] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [market].[StockFundamentals] (
        [StockId] int NOT NULL,
        [Eps] decimal(18,4) NULL,
        [Bvps] decimal(18,4) NULL,
        [Pe] decimal(9,4) NULL,
        [Pb] decimal(9,4) NULL,
        [Peg] decimal(9,4) NULL,
        [EarningsGrowthPct] decimal(9,4) NULL,
        [RevenueGrowthPct] decimal(9,4) NULL,
        [GrowthAsOf] date NULL,
        [GrowthSource] nvarchar(60) NULL,
        [SharesOutstanding] bigint NULL,
        [NominalValue] decimal(18,4) NULL,
        [AsOf] date NOT NULL,
        [Source] nvarchar(60) NOT NULL,
        CONSTRAINT [PK_StockFundamentals] PRIMARY KEY ([StockId]),
        CONSTRAINT [CK_StockFundamentals_Shares] CHECK ([SharesOutstanding] > 0),
        CONSTRAINT [FK_StockFundamentals_Stocks_StockId] FOREIGN KEY ([StockId]) REFERENCES [market].[Stocks] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [market].[StockLevels] (
        [StockId] int NOT NULL,
        [S2] decimal(18,4) NOT NULL,
        [S1] decimal(18,4) NOT NULL,
        [Pivot] decimal(18,4) NOT NULL,
        [R1] decimal(18,4) NOT NULL,
        [R2] decimal(18,4) NOT NULL,
        [AsOf] datetime2(3) NOT NULL,
        CONSTRAINT [PK_StockLevels] PRIMARY KEY ([StockId]),
        CONSTRAINT [CK_StockLevels_Order] CHECK ([S2] <= [S1] AND [S1] <= [Pivot] AND [Pivot] <= [R1] AND [R1] <= [R2]),
        CONSTRAINT [FK_StockLevels_Stocks_StockId] FOREIGN KEY ([StockId]) REFERENCES [market].[Stocks] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [market].[StockQuotes] (
        [StockId] int NOT NULL,
        [Price] decimal(18,4) NOT NULL,
        [ChangePct] decimal(9,4) NULL,
        [Open] decimal(18,4) NULL,
        [High] decimal(18,4) NULL,
        [Low] decimal(18,4) NULL,
        [MarketCap] decimal(18,2) NULL,
        [AsOf] datetime2(3) NOT NULL,
        [Source] nvarchar(60) NOT NULL,
        CONSTRAINT [PK_StockQuotes] PRIMARY KEY ([StockId]),
        CONSTRAINT [CK_StockQuotes_MarketCap] CHECK ([MarketCap] >= 0),
        CONSTRAINT [CK_StockQuotes_Price] CHECK ([Price] > 0),
        CONSTRAINT [CK_StockQuotes_Range] CHECK ([High] >= [Low]),
        CONSTRAINT [FK_StockQuotes_Stocks_StockId] FOREIGN KEY ([StockId]) REFERENCES [market].[Stocks] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [market].[StockValuations] (
        [StockId] int NOT NULL,
        [PegValue] decimal(18,4) NULL,
        [GrahamValue] decimal(18,4) NULL,
        [Method] nvarchar(24) NULL,
        [Value] decimal(18,4) NULL,
        [GapPct] decimal(9,4) NULL,
        [ComputedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_StockValuations] PRIMARY KEY ([StockId]),
        CONSTRAINT [CK_StockValuations_Chosen] CHECK (([Method] IS NULL AND [Value] IS NULL AND [GapPct] IS NULL) OR ([Method] IS NOT NULL AND [Value] > 0 AND [GapPct] IS NOT NULL)),
        CONSTRAINT [CK_StockValuations_Method] CHECK ([Method] IN (N'peg', N'graham')),
        CONSTRAINT [CK_StockValuations_Positive] CHECK ([PegValue] > 0 AND [GrahamValue] > 0),
        CONSTRAINT [FK_StockValuations_Stocks_StockId] FOREIGN KEY ([StockId]) REFERENCES [market].[Stocks] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [money].[CommitmentPayments] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [CommitmentId] bigint NOT NULL,
        [Kind] nvarchar(24) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [PaidOn] date NOT NULL,
        [DueOn] date NOT NULL,
        [ReservedBefore] decimal(18,2) NOT NULL,
        [ReservedFromBefore] date NOT NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_CommitmentPayments] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_CommitmentPayments_Amount] CHECK ([Amount] > 0 AND [ReservedBefore] >= 0),
        CONSTRAINT [CK_CommitmentPayments_Kind] CHECK ([Kind] IN (N'paid', N'reserved', N'taken')),
        CONSTRAINT [FK_CommitmentPayments_Commitments_CommitmentId] FOREIGN KEY ([CommitmentId]) REFERENCES [money].[Commitments] ([Id]),
        CONSTRAINT [FK_CommitmentPayments_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [money].[Holdings] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [AssetClass] nvarchar(24) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [BoughtOn] date NOT NULL,
        [SavingsAccountId] bigint NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_Holdings] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Holdings_Amount] CHECK ([Amount] > 0),
        CONSTRAINT [CK_Holdings_AssetClass] CHECK ([AssetClass] IN (N'core', N'sat', N'balanced', N'fi', N'capital_preservation', N'gold', N'stocks')),
        CONSTRAINT [FK_Holdings_SavingsAccounts_SavingsAccountId] FOREIGN KEY ([SavingsAccountId]) REFERENCES [money].[SavingsAccounts] ([Id]),
        CONSTRAINT [FK_Holdings_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE TABLE [money].[SavingsMovements] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Kind] nvarchar(24) NOT NULL,
        [InHandChange] decimal(18,2) NOT NULL,
        [SavingsChange] decimal(18,2) NOT NULL,
        [SavingsAccountId] bigint NULL,
        [CommitmentId] bigint NULL,
        [PaymentId] bigint NULL,
        [MovedOn] date NOT NULL,
        [CreatedAt] datetime2(3) NOT NULL,
        CONSTRAINT [PK_SavingsMovements] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_SavingsMovements_Account] CHECK ([SavingsChange] = 0 OR [SavingsAccountId] IS NOT NULL),
        CONSTRAINT [CK_SavingsMovements_Changes] CHECK ([InHandChange] <> 0 OR [SavingsChange] <> 0),
        CONSTRAINT [CK_SavingsMovements_Kind] CHECK ([Kind] IN (N'transfer', N'paymentShare', N'leftover', N'payout', N'cover', N'borrow')),
        CONSTRAINT [FK_SavingsMovements_Commitments_CommitmentId] FOREIGN KEY ([CommitmentId]) REFERENCES [money].[Commitments] ([Id]),
        CONSTRAINT [FK_SavingsMovements_Payments_PaymentId] FOREIGN KEY ([PaymentId]) REFERENCES [money].[Payments] ([Id]),
        CONSTRAINT [FK_SavingsMovements_SavingsAccounts_SavingsAccountId] FOREIGN KEY ([SavingsAccountId]) REFERENCES [money].[SavingsAccounts] ([Id]),
        CONSTRAINT [FK_SavingsMovements_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_Alerts_FundId] ON [app].[Alerts] ([FundId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_Alerts_StockId] ON [app].[Alerts] ([StockId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_Alerts_UserId_CreatedAt] ON [app].[Alerts] ([UserId], [CreatedAt] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Assessments_UserId_Version] ON [assistant].[Assessments] ([UserId], [Version] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AssetManagers_Code] ON [market].[AssetManagers] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_CommitmentPayments_CommitmentId_PaidOn] ON [money].[CommitmentPayments] ([CommitmentId], [PaidOn] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_CommitmentPayments_UserId_PaidOn] ON [money].[CommitmentPayments] ([UserId], [PaidOn] DESC) INCLUDE ([Amount], [Kind], [CommitmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Commitments_UserId_NextDue] ON [money].[Commitments] ([UserId], [NextDue]) WHERE [RemovedAt] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DeviceTokens_Token] ON [app].[DeviceTokens] ([Token]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_DeviceTokens_UserId] ON [app].[DeviceTokens] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_ExpenseCategories_ParentId] ON [money].[ExpenseCategories] ([ParentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ExpenseCategories_Slug] ON [money].[ExpenseCategories] ([Slug]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_ExpenseCategories_UsualRank] ON [money].[ExpenseCategories] ([UsualRank]) WHERE [UsualRank] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_Expenses_CategoryId] ON [money].[Expenses] ([CategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_Expenses_UserId_CategoryId_SpentOn] ON [money].[Expenses] ([UserId], [CategoryId], [SpentOn] DESC) INCLUDE ([Amount]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Expenses_UserId_ClientId] ON [money].[Expenses] ([UserId], [ClientId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_Expenses_UserId_SpentOn] ON [money].[Expenses] ([UserId], [SpentOn] DESC) INCLUDE ([Amount], [CategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_Favourites_FundId] ON [app].[Favourites] ([FundId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_Favourites_StockId] ON [app].[Favourites] ([StockId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_Favourites_UserId_CreatedAt] ON [app].[Favourites] ([UserId], [CreatedAt] DESC) INCLUDE ([StockId], [FundId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Favourites_UserId_FundId] ON [app].[Favourites] ([UserId], [FundId]) WHERE [FundId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Favourites_UserId_StockId] ON [app].[Favourites] ([UserId], [StockId]) WHERE [StockId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_FundCategories_ParentId] ON [market].[FundCategories] ([ParentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE UNIQUE INDEX [IX_FundCategories_Slug] ON [market].[FundCategories] ([Slug]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_FundCategoryAssignments_FundCategoryId] ON [market].[FundCategoryAssignments] ([FundCategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_Funds_AssetManagerId] ON [market].[Funds] ([AssetManagerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Funds_Code] ON [market].[Funds] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_Funds_TracksIndexId] ON [market].[Funds] ([TracksIndexId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_Holdings_SavingsAccountId] ON [money].[Holdings] ([SavingsAccountId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_Holdings_UserId_AssetClass] ON [money].[Holdings] ([UserId], [AssetClass]) INCLUDE ([Amount]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE UNIQUE INDEX [IX_IncomeSources_UserId_Kind] ON [money].[IncomeSources] ([UserId], [Kind]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_IndexConstituents_StockId] ON [market].[IndexConstituents] ([StockId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Indices_Code] ON [market].[Indices] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_LegalAcceptances_LegalDocumentId] ON [app].[LegalAcceptances] ([LegalDocumentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE UNIQUE INDEX [IX_LegalAcceptances_UserId_LegalDocumentId] ON [app].[LegalAcceptances] ([UserId], [LegalDocumentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE UNIQUE INDEX [IX_LegalDocuments_Kind_Version] ON [app].[LegalDocuments] ([Kind], [Version] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_OutboxMessages_AvailableAt_Id] ON [app].[OutboxMessages] ([AvailableAt], [Id]) WHERE [ProcessedAt] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_OutboxMessages_ProcessedAt] ON [app].[OutboxMessages] ([ProcessedAt]) WHERE [ProcessedAt] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Payments_UserId_ClientId] ON [money].[Payments] ([UserId], [ClientId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_Payments_UserId_ReceivedOn] ON [money].[Payments] ([UserId], [ReceivedOn] DESC) INCLUDE ([Amount], [Kind], [Destination]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Periods_UserId_StartOn] ON [money].[Periods] ([UserId], [StartOn] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UX_Periods_OneOpenPerUser] ON [money].[Periods] ([UserId]) WHERE [EndOn] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_PortfolioPicks_StockId] ON [money].[PortfolioPicks] ([StockId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RecoveryCodes_UserId_CodeHash] ON [identity].[RecoveryCodes] ([UserId], [CodeHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RefreshTokens_TokenHash] ON [identity].[RefreshTokens] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_RefreshTokens_UserId_FamilyId] ON [identity].[RefreshTokens] ([UserId], [FamilyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_RoleClaims_RoleId] ON [identity].[RoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [identity].[Roles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_SavedDecisions_UserId_SavedAt] ON [assistant].[SavedDecisions] ([UserId], [SavedAt] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_SavingsAccounts_Active] ON [money].[SavingsAccounts] ([UserId]) INCLUDE ([Kind], [Amount], [CountsForEmergency]) WHERE [RemovedAt] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_SavingsAccounts_UserId_Id] ON [money].[SavingsAccounts] ([UserId], [Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_SavingsMovements_CommitmentId] ON [money].[SavingsMovements] ([CommitmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_SavingsMovements_PaymentId] ON [money].[SavingsMovements] ([PaymentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_SavingsMovements_SavingsAccountId] ON [money].[SavingsMovements] ([SavingsAccountId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_SavingsMovements_UserId_MovedOn] ON [money].[SavingsMovements] ([UserId], [MovedOn] DESC) INCLUDE ([InHandChange], [Kind]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Sectors_Slug] ON [market].[Sectors] ([Slug]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ShariahOpinions_StockId_Source] ON [market].[ShariahOpinions] ([StockId], [Source]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_Stocks_SectorId] ON [market].[Stocks] ([SectorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Stocks_Ticker] ON [market].[Stocks] ([Ticker]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_SupportMessages_CreatedAt] ON [app].[SupportMessages] ([CreatedAt]) WHERE [HandledAt] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_SupportMessages_UserId] ON [app].[SupportMessages] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_UserClaims_UserId] ON [identity].[UserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_UserLogins_UserId] ON [identity].[UserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    CREATE INDEX [IX_UserRoles_RoleId] ON [identity].[UserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [EmailIndex] ON [identity].[Users] ([NormalizedEmail]) WHERE [NormalizedEmail] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [identity].[Users] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261223230027_InitialMeezan'
)
BEGIN
    INSERT INTO [app].[__MeezanMigrations] ([MigrationId], [ProductVersion])
    VALUES (N'20261223230027_InitialMeezan', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224041417_FundReturnSources'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[market].[FundPerformance]') AND [c].[name] = N'Return1M');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [market].[FundPerformance] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [market].[FundPerformance] DROP COLUMN [Return1M];
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224041417_FundReturnSources'
)
BEGIN
    DECLARE @var1 nvarchar(max);
    SELECT @var1 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[market].[FundPerformance]') AND [c].[name] = N'Return3M');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [market].[FundPerformance] DROP CONSTRAINT ' + @var1 + ';');
    ALTER TABLE [market].[FundPerformance] DROP COLUMN [Return3M];
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224041417_FundReturnSources'
)
BEGIN
    DECLARE @var2 nvarchar(max);
    SELECT @var2 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[market].[FundPerformance]') AND [c].[name] = N'Return6M');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [market].[FundPerformance] DROP CONSTRAINT ' + @var2 + ';');
    ALTER TABLE [market].[FundPerformance] DROP COLUMN [Return6M];
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224041417_FundReturnSources'
)
BEGIN
    ALTER TABLE [market].[FundPerformance] ADD [Return1YSource] nvarchar(24) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224041417_FundReturnSources'
)
BEGIN
    ALTER TABLE [market].[FundPerformance] ADD [Return3YSource] nvarchar(24) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224041417_FundReturnSources'
)
BEGIN
    EXEC(N'ALTER TABLE [market].[FundPerformance] ADD CONSTRAINT [CK_FundPerformance_Return1YSource] CHECK ([Return1YSource] IN (N''history'', N''provider''))');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224041417_FundReturnSources'
)
BEGIN
    EXEC(N'ALTER TABLE [market].[FundPerformance] ADD CONSTRAINT [CK_FundPerformance_Return3YSource] CHECK ([Return3YSource] IN (N''history'', N''provider''))');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224041417_FundReturnSources'
)
BEGIN
    INSERT INTO [app].[__MeezanMigrations] ([MigrationId], [ProductVersion])
    VALUES (N'20261224041417_FundReturnSources', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224131111_FundReturnsFromPrices'
)
BEGIN
    ALTER TABLE [market].[FundPerformance] ADD [Return3M] decimal(9,4) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224131111_FundReturnsFromPrices'
)
BEGIN
    ALTER TABLE [market].[FundPerformance] ADD [Return6M] decimal(9,4) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224131111_FundReturnsFromPrices'
)
BEGIN
    ALTER TABLE [market].[FundPerformance] ADD [ReturnYtd] decimal(9,4) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224131111_FundReturnsFromPrices'
)
BEGIN
    INSERT INTO [app].[__MeezanMigrations] ([MigrationId], [ProductVersion])
    VALUES (N'20261224131111_FundReturnsFromPrices', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224141704_NoPayday'
)
BEGIN
    ALTER TABLE [money].[IncomeSources] DROP CONSTRAINT [CK_IncomeSources_Payday];
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224141704_NoPayday'
)
BEGIN
    DECLARE @var3 nvarchar(max);
    SELECT @var3 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[app].[UserSettings]') AND [c].[name] = N'NotifyPayday');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [app].[UserSettings] DROP CONSTRAINT ' + @var3 + ';');
    ALTER TABLE [app].[UserSettings] DROP COLUMN [NotifyPayday];
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224141704_NoPayday'
)
BEGIN
    DECLARE @var4 nvarchar(max);
    SELECT @var4 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[money].[MoneySetups]') AND [c].[name] = N'CommitmentsDone');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [money].[MoneySetups] DROP CONSTRAINT ' + @var4 + ';');
    ALTER TABLE [money].[MoneySetups] DROP COLUMN [CommitmentsDone];
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224141704_NoPayday'
)
BEGIN
    DECLARE @var5 nvarchar(max);
    SELECT @var5 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[money].[MoneySetups]') AND [c].[name] = N'SalaryArrivedOn');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [money].[MoneySetups] DROP CONSTRAINT ' + @var5 + ';');
    ALTER TABLE [money].[MoneySetups] DROP COLUMN [SalaryArrivedOn];
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224141704_NoPayday'
)
BEGIN
    DECLARE @var6 nvarchar(max);
    SELECT @var6 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[money].[MoneySetups]') AND [c].[name] = N'SavingsDone');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [money].[MoneySetups] DROP CONSTRAINT ' + @var6 + ';');
    ALTER TABLE [money].[MoneySetups] DROP COLUMN [SavingsDone];
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224141704_NoPayday'
)
BEGIN
    DECLARE @var7 nvarchar(max);
    SELECT @var7 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[money].[IncomeSources]') AND [c].[name] = N'FromDay');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [money].[IncomeSources] DROP CONSTRAINT ' + @var7 + ';');
    ALTER TABLE [money].[IncomeSources] DROP COLUMN [FromDay];
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224141704_NoPayday'
)
BEGIN
    DECLARE @var8 nvarchar(max);
    SELECT @var8 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[money].[IncomeSources]') AND [c].[name] = N'ToDay');
    IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [money].[IncomeSources] DROP CONSTRAINT ' + @var8 + ';');
    ALTER TABLE [money].[IncomeSources] DROP COLUMN [ToDay];
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224141704_NoPayday'
)
BEGIN
    INSERT INTO [app].[__MeezanMigrations] ([MigrationId], [ProductVersion])
    VALUES (N'20261224141704_NoPayday', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224185531_EmergencyFund'
)
BEGIN
    ALTER TABLE [money].[SavingsMovements] DROP CONSTRAINT [CK_SavingsMovements_Changes];
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224185531_EmergencyFund'
)
BEGIN
    ALTER TABLE [money].[SavingsMovements] DROP CONSTRAINT [CK_SavingsMovements_Kind];
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224185531_EmergencyFund'
)
BEGIN
    ALTER TABLE [money].[SavingsMovements] ADD [EmergencyChange] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224185531_EmergencyFund'
)
BEGIN
    ALTER TABLE [money].[MoneySetups] ADD [EssentialsKept] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224185531_EmergencyFund'
)
BEGIN
    CREATE TABLE [money].[EmergencyAccounts] (
        [UserId] nvarchar(450) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [UpdatedAt] datetime2(3) NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_EmergencyAccounts] PRIMARY KEY ([UserId]),
        CONSTRAINT [CK_EmergencyAccounts_Amount] CHECK ([Amount] >= 0),
        CONSTRAINT [FK_EmergencyAccounts_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [identity].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224185531_EmergencyFund'
)
BEGIN
    EXEC(N'ALTER TABLE [money].[SavingsMovements] ADD CONSTRAINT [CK_SavingsMovements_Changes] CHECK ([InHandChange] <> 0 OR [SavingsChange] <> 0 OR [EmergencyChange] <> 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224185531_EmergencyFund'
)
BEGIN
    EXEC(N'ALTER TABLE [money].[SavingsMovements] ADD CONSTRAINT [CK_SavingsMovements_Kind] CHECK ([Kind] IN (N''transfer'', N''paymentShare'', N''leftover'', N''payout'', N''cover'', N''borrow'', N''shift''))');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224185531_EmergencyFund'
)
BEGIN
    EXEC(N'SELECT a.Id, a.UserId, CASE WHEN SUM(m.SavingsChange) < a.Amount THEN SUM(m.SavingsChange) ELSE a.Amount END AS Moved
    INTO #Moved
    FROM money.SavingsMovements m JOIN money.SavingsAccounts a ON a.Id = m.SavingsAccountId
    WHERE m.Kind = N''transfer'' AND a.RemovedAt IS NULL AND a.Amount > 0
    GROUP BY a.Id, a.UserId, a.Amount;

    INSERT money.EmergencyAccounts (UserId, Amount, UpdatedAt)
    SELECT UserId, SUM(Moved), SYSUTCDATETIME() FROM #Moved GROUP BY UserId;

    UPDATE money.SavingsMovements SET EmergencyChange = SavingsChange, SavingsChange = 0, SavingsAccountId = NULL WHERE Kind = N''transfer'';

    UPDATE a SET Amount = a.Amount - t.Moved, UpdatedAt = SYSUTCDATETIME(),
        RemovedAt = CASE WHEN a.Amount = t.Moved
            AND NOT EXISTS (SELECT 1 FROM money.SavingsMovements m WHERE m.SavingsAccountId = a.Id)
            AND NOT EXISTS (SELECT 1 FROM money.Holdings h WHERE h.SavingsAccountId = a.Id) THEN SYSUTCDATETIME() END
    FROM money.SavingsAccounts a JOIN #Moved t ON t.Id = a.Id;

    DROP TABLE #Moved;');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261224185531_EmergencyFund'
)
BEGIN
    INSERT INTO [app].[__MeezanMigrations] ([MigrationId], [ProductVersion])
    VALUES (N'20261224185531_EmergencyFund', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261225054255_GoldPricesAndGrams'
)
BEGIN
    ALTER TABLE [money].[SavingsMovements] ADD [GramsChange] decimal(9,3) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261225054255_GoldPricesAndGrams'
)
BEGIN
    ALTER TABLE [money].[SavingsAccounts] ADD [Grams] decimal(9,3) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261225054255_GoldPricesAndGrams'
)
BEGIN
    ALTER TABLE [money].[SavingsAccounts] ADD [IsForWearing] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261225054255_GoldPricesAndGrams'
)
BEGIN
    ALTER TABLE [money].[SavingsAccounts] ADD [Karat] tinyint NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261225054255_GoldPricesAndGrams'
)
BEGIN
    ALTER TABLE [market].[GoldQuotes] ADD [BuyPerGram] decimal(18,4) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261225054255_GoldPricesAndGrams'
)
BEGIN
    ALTER TABLE [market].[GoldQuotes] ADD [PricedAt] datetime2(3) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261225054255_GoldPricesAndGrams'
)
BEGIN
    EXEC(N'ALTER TABLE [money].[SavingsAccounts] ADD CONSTRAINT [CK_SavingsAccounts_Gold] CHECK (([Grams] IS NULL AND [Karat] IS NULL) OR ([Grams] >= 0 AND [Grams] IS NOT NULL AND [Karat] IS NOT NULL AND [Karat] IN (24, 22, 21, 18, 14) AND [Kind] = N''gold''))');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261225054255_GoldPricesAndGrams'
)
BEGIN
    EXEC(N'ALTER TABLE [market].[GoldQuotes] ADD CONSTRAINT [CK_GoldQuotes_Buy] CHECK ([BuyPerGram] IS NULL OR ([BuyPerGram] > 0 AND [BuyPerGram] <= [PricePerGram]))');
END;

IF NOT EXISTS (
    SELECT * FROM [app].[__MeezanMigrations]
    WHERE [MigrationId] = N'20261225054255_GoldPricesAndGrams'
)
BEGIN
    INSERT INTO [app].[__MeezanMigrations] ([MigrationId], [ProductVersion])
    VALUES (N'20261225054255_GoldPricesAndGrams', N'10.0.16');
END;

COMMIT;
GO


using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Meezan.Infrastructure.Persistence.Sql.Migrations
{
    /// <inheritdoc />
    public partial class InitialMeezan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "app");

            migrationBuilder.EnsureSchema(
                name: "assistant");

            migrationBuilder.EnsureSchema(
                name: "market");

            migrationBuilder.EnsureSchema(
                name: "money");

            migrationBuilder.EnsureSchema(
                name: "identity");

            migrationBuilder.CreateTable(
                name: "AssetManagers",
                schema: "market",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Logo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetManagers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Assumptions",
                schema: "assistant",
                columns: table => new
                {
                    Key = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Value = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: false),
                    AsOf = table.Column<DateOnly>(type: "date", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assumptions", x => x.Key);
                });

            migrationBuilder.CreateTable(
                name: "ExpenseCategories",
                schema: "money",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    Slug = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    IsEssential = table.Column<bool>(type: "bit", nullable: false),
                    Keywords = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    SortOrder = table.Column<short>(type: "smallint", nullable: false),
                    UsualRank = table.Column<byte>(type: "tinyint", nullable: true),
                    UsualAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpenseCategories", x => x.Id);
                    table.CheckConstraint("CK_ExpenseCategories_Parent", "[ParentId] <> [Id]");
                    table.CheckConstraint("CK_ExpenseCategories_Usual", "([UsualRank] IS NULL AND [UsualAmount] IS NULL) OR ([UsualRank] IS NOT NULL AND [UsualAmount] > 0)");
                    table.ForeignKey(
                        name: "FK_ExpenseCategories_ExpenseCategories_ParentId",
                        column: x => x.ParentId,
                        principalSchema: "money",
                        principalTable: "ExpenseCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FundCategories",
                schema: "market",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    Slug = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NoteAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NoteEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SortOrder = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FundCategories", x => x.Id);
                    table.CheckConstraint("CK_FundCategories_Parent", "[ParentId] <> [Id]");
                    table.ForeignKey(
                        name: "FK_FundCategories_FundCategories_ParentId",
                        column: x => x.ParentId,
                        principalSchema: "market",
                        principalTable: "FundCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GoldQuotes",
                schema: "market",
                columns: table => new
                {
                    Karat = table.Column<byte>(type: "tinyint", nullable: false),
                    PricePerGram = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    PricedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoldQuotes", x => x.Karat);
                    table.CheckConstraint("CK_GoldQuotes_Karat", "[Karat] BETWEEN 1 AND 24");
                    table.CheckConstraint("CK_GoldQuotes_Price", "[PricePerGram] > 0");
                });

            migrationBuilder.CreateTable(
                name: "Indices",
                schema: "market",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    OfficialNameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    ChangePct = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    AsOf = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    Source = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Indices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JobSettings",
                schema: "app",
                columns: table => new
                {
                    Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false),
                    Schedule = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    LastRunAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    LastRunSucceeded = table.Column<bool>(type: "bit", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobSettings", x => x.Name);
                });

            migrationBuilder.CreateTable(
                name: "LegalDocuments",
                schema: "app",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kind = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    SectionsAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SectionsEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDraft = table.Column<bool>(type: "bit", nullable: false),
                    PublishedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LegalDocuments", x => x.Id);
                    table.CheckConstraint("CK_LegalDocuments_Kind", "[Kind] IN (N'terms', N'privacy', N'faq')");
                    table.CheckConstraint("CK_LegalDocuments_Sections", "ISJSON([SectionsAr]) = 1 AND ISJSON([SectionsEn]) = 1");
                    table.CheckConstraint("CK_LegalDocuments_Version", "[Version] >= 1");
                });

            migrationBuilder.CreateTable(
                name: "OutboxMessages",
                schema: "app",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Payload = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OccurredAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    ProcessedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    Attempts = table.Column<int>(type: "int", nullable: false),
                    AvailableAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    LastError = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutboxMessages", x => x.Id);
                    table.CheckConstraint("CK_OutboxMessages_Payload", "ISJSON([Payload]) = 1");
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                schema: "identity",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sectors",
                schema: "market",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Slug = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    IsFinancial = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sectors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemSettings",
                schema: "app",
                columns: table => new
                {
                    Key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSettings", x => x.Key);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                schema: "identity",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Funds",
                schema: "market",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    OfficialNameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    OfficialNameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DisplayNameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false, computedColumnSql: "COALESCE([DisplayName], [OfficialNameAr])", stored: true),
                    NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false, computedColumnSql: "COALESCE([DisplayNameEn], [OfficialNameEn], [DisplayName], [OfficialNameAr])", stored: true),
                    AssetManagerId = table.Column<int>(type: "int", nullable: false),
                    Logo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Currency = table.Column<string>(type: "nchar(3)", fixedLength: true, maxLength: 3, nullable: false),
                    IsShariah = table.Column<bool>(type: "bit", nullable: false),
                    RiskLevel = table.Column<byte>(type: "tinyint", nullable: true),
                    ManagementFeePct = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    MinimumAr = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    MinimumEn = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    InceptionOn = table.Column<DateOnly>(type: "date", nullable: true),
                    TracksIndexId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Funds", x => x.Id);
                    table.CheckConstraint("CK_Funds_Code", "LEN([Code]) > 0");
                    table.CheckConstraint("CK_Funds_Fee", "[ManagementFeePct] > 0 AND [ManagementFeePct] <= 100");
                    table.CheckConstraint("CK_Funds_RiskLevel", "[RiskLevel] BETWEEN 1 AND 3");
                    table.ForeignKey(
                        name: "FK_Funds_AssetManagers_AssetManagerId",
                        column: x => x.AssetManagerId,
                        principalSchema: "market",
                        principalTable: "AssetManagers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Funds_Indices_TracksIndexId",
                        column: x => x.TracksIndexId,
                        principalSchema: "market",
                        principalTable: "Indices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RoleClaims",
                schema: "identity",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleClaims_Roles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "identity",
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Stocks",
                schema: "market",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ticker = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    OfficialNameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    OfficialNameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DisplayNameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, computedColumnSql: "COALESCE([DisplayName], [OfficialNameAr])", stored: true),
                    NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, computedColumnSql: "COALESCE([DisplayNameEn], [OfficialNameEn], [DisplayName], [OfficialNameAr])", stored: true),
                    SectorId = table.Column<int>(type: "int", nullable: true),
                    Logo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Currency = table.Column<string>(type: "nchar(3)", fixedLength: true, maxLength: 3, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stocks", x => x.Id);
                    table.CheckConstraint("CK_Stocks_Ticker", "LEN([Ticker]) > 0");
                    table.ForeignKey(
                        name: "FK_Stocks_Sectors_SectorId",
                        column: x => x.SectorId,
                        principalSchema: "market",
                        principalTable: "Sectors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Assessments",
                schema: "assistant",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    Answers = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    MonthlyAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    LumpSum = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Way = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assessments", x => x.Id);
                    table.CheckConstraint("CK_Assessments_Amounts", "([MonthlyAmount] IS NULL OR [MonthlyAmount] >= 0) AND [LumpSum] >= 0");
                    table.CheckConstraint("CK_Assessments_Answers", "ISJSON([Answers]) = 1");
                    table.CheckConstraint("CK_Assessments_Way", "[Way] IN (N'funds', N'stocks')");
                    table.ForeignKey(
                        name: "FK_Assessments_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Commitments",
                schema: "money",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    EveryMonths = table.Column<byte>(type: "tinyint", nullable: false),
                    NextDue = table.Column<DateOnly>(type: "date", nullable: false),
                    DueDayKnown = table.Column<bool>(type: "bit", nullable: false),
                    PaymentsLeft = table.Column<short>(type: "smallint", nullable: true),
                    PaymentsTotal = table.Column<short>(type: "smallint", nullable: true),
                    YearlyRatePct = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    CashPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    AlreadyReserved = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ReservedFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    GameyaStartMonth = table.Column<DateOnly>(type: "date", nullable: true),
                    GameyaPayout = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    GameyaPayoutMonth = table.Column<DateOnly>(type: "date", nullable: true),
                    PayoutReceivedOn = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    RemovedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Commitments", x => x.Id);
                    table.CheckConstraint("CK_Commitments_Amounts", "[Amount] > 0 AND [AlreadyReserved] >= 0");
                    table.CheckConstraint("CK_Commitments_CashPrice", "[CashPrice] > 0");
                    table.CheckConstraint("CK_Commitments_EveryMonths", "[EveryMonths] BETWEEN 0 AND 60");
                    table.CheckConstraint("CK_Commitments_Gameya", "([Type] = N'gameya' AND [GameyaStartMonth] IS NOT NULL AND [GameyaPayout] > 0 AND [GameyaPayout] IS NOT NULL AND [GameyaPayoutMonth] >= [GameyaStartMonth] AND [GameyaPayoutMonth] IS NOT NULL) OR ([Type] <> N'gameya' AND [GameyaStartMonth] IS NULL AND [GameyaPayout] IS NULL AND [GameyaPayoutMonth] IS NULL AND [PayoutReceivedOn] IS NULL)");
                    table.CheckConstraint("CK_Commitments_PaymentsLeft", "[PaymentsLeft] >= 0 AND ([PaymentsTotal] IS NULL OR [PaymentsLeft] <= [PaymentsTotal])");
                    table.CheckConstraint("CK_Commitments_Rate", "[YearlyRatePct] BETWEEN 0 AND 1000");
                    table.CheckConstraint("CK_Commitments_Type", "[Type] IN (N'school', N'gameya', N'mobile', N'appliances', N'fittings', N'car', N'flat', N'loan', N'creditCard', N'borrowed', N'carLicence', N'insurance', N'eid', N'ramadan', N'summer', N'other')");
                    table.ForeignKey(
                        name: "FK_Commitments_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeviceTokens",
                schema: "app",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Platform = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    LastSeenAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceTokens", x => x.Id);
                    table.CheckConstraint("CK_DeviceTokens_Platform", "[Platform] IN (N'android', N'ios')");
                    table.ForeignKey(
                        name: "FK_DeviceTokens_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Expenses",
                schema: "money",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClientId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SpentOn = table.Column<DateOnly>(type: "date", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expenses", x => x.Id);
                    table.CheckConstraint("CK_Expenses_Amount", "[Amount] > 0");
                    table.ForeignKey(
                        name: "FK_Expenses_ExpenseCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "money",
                        principalTable: "ExpenseCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Expenses_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IncomeSources",
                schema: "money",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Kind = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    UsualAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    FromDay = table.Column<byte>(type: "tinyint", nullable: true),
                    ToDay = table.Column<byte>(type: "tinyint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncomeSources", x => x.Id);
                    table.CheckConstraint("CK_IncomeSources_Amount", "[UsualAmount] >= 0");
                    table.CheckConstraint("CK_IncomeSources_Kind", "[Kind] IN (N'salary', N'freelance', N'daily', N'business')");
                    table.CheckConstraint("CK_IncomeSources_Payday", "([FromDay] IS NULL AND [ToDay] IS NULL) OR ([Kind] = N'salary' AND [FromDay] IS NOT NULL AND [ToDay] IS NOT NULL AND [FromDay] BETWEEN 1 AND 31 AND [ToDay] BETWEEN 1 AND 31)");
                    table.ForeignKey(
                        name: "FK_IncomeSources_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LegalAcceptances",
                schema: "app",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LegalDocumentId = table.Column<int>(type: "int", nullable: false),
                    AcceptedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LegalAcceptances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LegalAcceptances_LegalDocuments_LegalDocumentId",
                        column: x => x.LegalDocumentId,
                        principalSchema: "app",
                        principalTable: "LegalDocuments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LegalAcceptances_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LessonProgress",
                schema: "app",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LessonSlug = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    QuizScorePct = table.Column<byte>(type: "tinyint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LessonProgress", x => new { x.UserId, x.LessonSlug });
                    table.CheckConstraint("CK_LessonProgress_QuizScore", "[QuizScorePct] <= 100");
                    table.ForeignKey(
                        name: "FK_LessonProgress_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MoneySetups",
                schema: "money",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SetupOn = table.Column<DateOnly>(type: "date", nullable: false),
                    SalaryArrivedOn = table.Column<DateOnly>(type: "date", nullable: true),
                    PlannedEssentials = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    CommitmentsDone = table.Column<bool>(type: "bit", nullable: false),
                    SavingsDone = table.Column<bool>(type: "bit", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MoneySetups", x => x.UserId);
                    table.CheckConstraint("CK_MoneySetups_Essentials", "[PlannedEssentials] >= 0");
                    table.ForeignKey(
                        name: "FK_MoneySetups_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                schema: "money",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClientId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Kind = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ReceivedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    StartsPeriod = table.Column<bool>(type: "bit", nullable: false),
                    Destination = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.CheckConstraint("CK_Payments_Amount", "[Amount] > 0");
                    table.CheckConstraint("CK_Payments_Destination", "[Destination] IN (N'keep', N'savings', N'debt')");
                    table.CheckConstraint("CK_Payments_Kind", "[Kind] IN (N'salary', N'bonus', N'job', N'daily', N'ownerDraw', N'other')");
                    table.ForeignKey(
                        name: "FK_Payments_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Periods",
                schema: "money",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StartOn = table.Column<DateOnly>(type: "date", nullable: false),
                    EndOn = table.Column<DateOnly>(type: "date", nullable: true),
                    StartedBy = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    CarriedIn = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    LeftoverTo = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: true),
                    LeftoverAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    ClosedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Periods", x => x.Id);
                    table.CheckConstraint("CK_Periods_Dates", "[EndOn] > [StartOn]");
                    table.CheckConstraint("CK_Periods_Leftover", "([LeftoverTo] IS NULL AND [LeftoverAmount] IS NULL) OR ([LeftoverTo] IS NOT NULL AND [LeftoverAmount] IS NOT NULL)");
                    table.CheckConstraint("CK_Periods_LeftoverTo", "[LeftoverTo] IN (N'savings', N'keep')");
                    table.CheckConstraint("CK_Periods_StartedBy", "[StartedBy] IN (N'calendar', N'payment')");
                    table.ForeignKey(
                        name: "FK_Periods_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PersonalDetails",
                schema: "identity",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    BirthYear = table.Column<short>(type: "smallint", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    Dependants = table.Column<byte>(type: "tinyint", nullable: false),
                    HasSecondIncome = table.Column<bool>(type: "bit", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonalDetails", x => x.UserId);
                    table.CheckConstraint("CK_PersonalDetails_BirthYear", "[BirthYear] BETWEEN 1900 AND 2100");
                    table.CheckConstraint("CK_PersonalDetails_Dependants", "[Dependants] <= 30");
                    table.CheckConstraint("CK_PersonalDetails_Gender", "[Gender] IN (N'male', N'female')");
                    table.ForeignKey(
                        name: "FK_PersonalDetails_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RecoveryCodes",
                schema: "identity",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CodeHash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    UsedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecoveryCodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecoveryCodes_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                schema: "identity",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TokenHash = table.Column<string>(type: "nvarchar(88)", maxLength: 88, nullable: false),
                    FamilyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.CheckConstraint("CK_RefreshTokens_Expiry", "[ExpiresAt] > [CreatedAt]");
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SavedDecisions",
                schema: "assistant",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Tool = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Inputs = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    SavedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavedDecisions", x => x.Id);
                    table.CheckConstraint("CK_SavedDecisions_Inputs", "ISJSON([Inputs]) = 1");
                    table.ForeignKey(
                        name: "FK_SavedDecisions_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SavingsAccounts",
                schema: "money",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Kind = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Place = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MaturesOn = table.Column<DateOnly>(type: "date", nullable: true),
                    CountsForEmergency = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    RemovedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavingsAccounts", x => x.Id);
                    table.CheckConstraint("CK_SavingsAccounts_Amount", "[Amount] >= 0");
                    table.CheckConstraint("CK_SavingsAccounts_Kind", "[Kind] IN (N'cash', N'certificate', N'gold', N'funds', N'currency')");
                    table.ForeignKey(
                        name: "FK_SavingsAccounts_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SupportMessages",
                schema: "app",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Topic = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    About = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    HandledAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupportMessages", x => x.Id);
                    table.CheckConstraint("CK_SupportMessages_Message", "LEN([Message]) > 0");
                    table.CheckConstraint("CK_SupportMessages_Topic", "[Topic] IN (N'bug', N'wrongNumber', N'idea', N'other')");
                    table.ForeignKey(
                        name: "FK_SupportMessages_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserClaims",
                schema: "identity",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserClaims_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserLogins",
                schema: "identity",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_UserLogins_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                schema: "identity",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "identity",
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserSettings",
                schema: "app",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Language = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    Theme = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    HideAmounts = table.Column<bool>(type: "bit", nullable: false),
                    NotifyDueDates = table.Column<bool>(type: "bit", nullable: false),
                    NotifyOverspend = table.Column<bool>(type: "bit", nullable: false),
                    NotifyPayday = table.Column<bool>(type: "bit", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSettings", x => x.UserId);
                    table.CheckConstraint("CK_UserSettings_Language", "[Language] IN (N'ar', N'en')");
                    table.CheckConstraint("CK_UserSettings_Theme", "[Theme] IN (N'light', N'dark', N'system')");
                    table.ForeignKey(
                        name: "FK_UserSettings_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserTokens",
                schema: "identity",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_UserTokens_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FundCategoryAssignments",
                schema: "market",
                columns: table => new
                {
                    FundId = table.Column<int>(type: "int", nullable: false),
                    FundCategoryId = table.Column<int>(type: "int", nullable: false),
                    Origin = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    AssignedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    AssignedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FundCategoryAssignments", x => x.FundId);
                    table.CheckConstraint("CK_FundCategoryAssignments_Origin", "[Origin] IN (N'auto', N'manual')");
                    table.ForeignKey(
                        name: "FK_FundCategoryAssignments_FundCategories_FundCategoryId",
                        column: x => x.FundCategoryId,
                        principalSchema: "market",
                        principalTable: "FundCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FundCategoryAssignments_Funds_FundId",
                        column: x => x.FundId,
                        principalSchema: "market",
                        principalTable: "Funds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FundPerformance",
                schema: "market",
                columns: table => new
                {
                    FundId = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    ChangePct = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    Return1M = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    Return3M = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    Return6M = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    Return1Y = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    Return3Y = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    Volatility = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    MaxDrawdown = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    Consistency = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    Score = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    Size = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    PriceOn = table.Column<DateOnly>(type: "date", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FundPerformance", x => x.FundId);
                    table.CheckConstraint("CK_FundPerformance_Price", "[Price] > 0");
                    table.CheckConstraint("CK_FundPerformance_Risk", "[Volatility] >= 0 AND [MaxDrawdown] BETWEEN 0 AND 100");
                    table.CheckConstraint("CK_FundPerformance_Size", "[Size] >= 0");
                    table.ForeignKey(
                        name: "FK_FundPerformance_Funds_FundId",
                        column: x => x.FundId,
                        principalSchema: "market",
                        principalTable: "Funds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Alerts",
                schema: "app",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StockId = table.Column<int>(type: "int", nullable: true),
                    FundId = table.Column<int>(type: "int", nullable: true),
                    Rule = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    Threshold = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    IsOn = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    LastTriggeredAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alerts", x => x.Id);
                    table.CheckConstraint("CK_Alerts_Rule", "[Rule] IN (N'priceAbove', N'priceBelow', N'belowFairValue', N'shariahChanged')");
                    table.CheckConstraint("CK_Alerts_Target", "([StockId] IS NULL AND [FundId] IS NOT NULL) OR ([StockId] IS NOT NULL AND [FundId] IS NULL)");
                    table.CheckConstraint("CK_Alerts_Threshold", "([Rule] IN (N'priceAbove', N'priceBelow') AND [Threshold] IS NOT NULL AND [Threshold] > 0) OR ([Rule] NOT IN (N'priceAbove', N'priceBelow') AND [Threshold] IS NULL)");
                    table.ForeignKey(
                        name: "FK_Alerts_Funds_FundId",
                        column: x => x.FundId,
                        principalSchema: "market",
                        principalTable: "Funds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Alerts_Stocks_StockId",
                        column: x => x.StockId,
                        principalSchema: "market",
                        principalTable: "Stocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Alerts_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Favourites",
                schema: "app",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StockId = table.Column<int>(type: "int", nullable: true),
                    FundId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favourites", x => x.Id);
                    table.CheckConstraint("CK_Favourites_Target", "([StockId] IS NULL AND [FundId] IS NOT NULL) OR ([StockId] IS NOT NULL AND [FundId] IS NULL)");
                    table.ForeignKey(
                        name: "FK_Favourites_Funds_FundId",
                        column: x => x.FundId,
                        principalSchema: "market",
                        principalTable: "Funds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favourites_Stocks_StockId",
                        column: x => x.StockId,
                        principalSchema: "market",
                        principalTable: "Stocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favourites_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IndexConstituents",
                schema: "market",
                columns: table => new
                {
                    IndexId = table.Column<int>(type: "int", nullable: false),
                    StockId = table.Column<int>(type: "int", nullable: false),
                    WeightPct = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IndexConstituents", x => new { x.IndexId, x.StockId });
                    table.CheckConstraint("CK_IndexConstituents_Weight", "[WeightPct] BETWEEN 0 AND 100");
                    table.ForeignKey(
                        name: "FK_IndexConstituents_Indices_IndexId",
                        column: x => x.IndexId,
                        principalSchema: "market",
                        principalTable: "Indices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IndexConstituents_Stocks_StockId",
                        column: x => x.StockId,
                        principalSchema: "market",
                        principalTable: "Stocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PortfolioPicks",
                schema: "money",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StockId = table.Column<int>(type: "int", nullable: false),
                    AddedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PortfolioPicks", x => new { x.UserId, x.StockId });
                    table.ForeignKey(
                        name: "FK_PortfolioPicks_Stocks_StockId",
                        column: x => x.StockId,
                        principalSchema: "market",
                        principalTable: "Stocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PortfolioPicks_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShariahOpinions",
                schema: "market",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StockId = table.Column<int>(type: "int", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    State = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    Percentage = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DocumentUrl = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    SourceUpdatedOn = table.Column<DateOnly>(type: "date", nullable: true),
                    FetchedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShariahOpinions", x => x.Id);
                    table.CheckConstraint("CK_ShariahOpinions_State", "[State] IN (N'compliant', N'nonCompliant', N'mixed', N'unknown')");
                    table.ForeignKey(
                        name: "FK_ShariahOpinions_Stocks_StockId",
                        column: x => x.StockId,
                        principalSchema: "market",
                        principalTable: "Stocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShariahVerdicts",
                schema: "market",
                columns: table => new
                {
                    StockId = table.Column<int>(type: "int", nullable: false),
                    State = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    DecidedBy = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    ActivityOk = table.Column<bool>(type: "bit", nullable: true),
                    ActivityAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ActivityEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    HasBoard = table.Column<bool>(type: "bit", nullable: false),
                    ProhibitedIncomePct = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    InterestDebtPct = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    MusaffaRatePct = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    SpRatePct = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    AaoifiIncomePerShare = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    FaisalRatePct = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    IsManual = table.Column<bool>(type: "bit", nullable: false),
                    DecidedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShariahVerdicts", x => x.StockId);
                    table.CheckConstraint("CK_ShariahVerdicts_DecidedBy", "ISJSON([DecidedBy]) = 1 AND ([State] <> N'compliant' OR [IsManual] = 1 OR [DecidedBy] <> N'[]')");
                    table.CheckConstraint("CK_ShariahVerdicts_State", "[State] IN (N'compliant', N'nonCompliant', N'unknown')");
                    table.ForeignKey(
                        name: "FK_ShariahVerdicts_Stocks_StockId",
                        column: x => x.StockId,
                        principalSchema: "market",
                        principalTable: "Stocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StockFundamentals",
                schema: "market",
                columns: table => new
                {
                    StockId = table.Column<int>(type: "int", nullable: false),
                    Eps = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    Bvps = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    Pe = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    Pb = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    Peg = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    EarningsGrowthPct = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    RevenueGrowthPct = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    GrowthAsOf = table.Column<DateOnly>(type: "date", nullable: true),
                    GrowthSource = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    SharesOutstanding = table.Column<long>(type: "bigint", nullable: true),
                    NominalValue = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    AsOf = table.Column<DateOnly>(type: "date", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockFundamentals", x => x.StockId);
                    table.CheckConstraint("CK_StockFundamentals_Shares", "[SharesOutstanding] > 0");
                    table.ForeignKey(
                        name: "FK_StockFundamentals_Stocks_StockId",
                        column: x => x.StockId,
                        principalSchema: "market",
                        principalTable: "Stocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StockLevels",
                schema: "market",
                columns: table => new
                {
                    StockId = table.Column<int>(type: "int", nullable: false),
                    S2 = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    S1 = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Pivot = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    R1 = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    R2 = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    AsOf = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockLevels", x => x.StockId);
                    table.CheckConstraint("CK_StockLevels_Order", "[S2] <= [S1] AND [S1] <= [Pivot] AND [Pivot] <= [R1] AND [R1] <= [R2]");
                    table.ForeignKey(
                        name: "FK_StockLevels_Stocks_StockId",
                        column: x => x.StockId,
                        principalSchema: "market",
                        principalTable: "Stocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StockQuotes",
                schema: "market",
                columns: table => new
                {
                    StockId = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    ChangePct = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    Open = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    High = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    Low = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    MarketCap = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    AsOf = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    Source = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockQuotes", x => x.StockId);
                    table.CheckConstraint("CK_StockQuotes_MarketCap", "[MarketCap] >= 0");
                    table.CheckConstraint("CK_StockQuotes_Price", "[Price] > 0");
                    table.CheckConstraint("CK_StockQuotes_Range", "[High] >= [Low]");
                    table.ForeignKey(
                        name: "FK_StockQuotes_Stocks_StockId",
                        column: x => x.StockId,
                        principalSchema: "market",
                        principalTable: "Stocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StockValuations",
                schema: "market",
                columns: table => new
                {
                    StockId = table.Column<int>(type: "int", nullable: false),
                    PegValue = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    GrahamValue = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    Method = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: true),
                    Value = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    GapPct = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: true),
                    ComputedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockValuations", x => x.StockId);
                    table.CheckConstraint("CK_StockValuations_Chosen", "([Method] IS NULL AND [Value] IS NULL AND [GapPct] IS NULL) OR ([Method] IS NOT NULL AND [Value] > 0 AND [GapPct] IS NOT NULL)");
                    table.CheckConstraint("CK_StockValuations_Method", "[Method] IN (N'peg', N'graham')");
                    table.CheckConstraint("CK_StockValuations_Positive", "[PegValue] > 0 AND [GrahamValue] > 0");
                    table.ForeignKey(
                        name: "FK_StockValuations_Stocks_StockId",
                        column: x => x.StockId,
                        principalSchema: "market",
                        principalTable: "Stocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CommitmentPayments",
                schema: "money",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CommitmentId = table.Column<long>(type: "bigint", nullable: false),
                    Kind = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PaidOn = table.Column<DateOnly>(type: "date", nullable: false),
                    DueOn = table.Column<DateOnly>(type: "date", nullable: false),
                    ReservedBefore = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ReservedFromBefore = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommitmentPayments", x => x.Id);
                    table.CheckConstraint("CK_CommitmentPayments_Amount", "[Amount] > 0 AND [ReservedBefore] >= 0");
                    table.CheckConstraint("CK_CommitmentPayments_Kind", "[Kind] IN (N'paid', N'reserved', N'taken')");
                    table.ForeignKey(
                        name: "FK_CommitmentPayments_Commitments_CommitmentId",
                        column: x => x.CommitmentId,
                        principalSchema: "money",
                        principalTable: "Commitments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CommitmentPayments_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Holdings",
                schema: "money",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AssetClass = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BoughtOn = table.Column<DateOnly>(type: "date", nullable: false),
                    SavingsAccountId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Holdings", x => x.Id);
                    table.CheckConstraint("CK_Holdings_Amount", "[Amount] > 0");
                    table.CheckConstraint("CK_Holdings_AssetClass", "[AssetClass] IN (N'core', N'sat', N'balanced', N'fi', N'capital_preservation', N'gold', N'stocks')");
                    table.ForeignKey(
                        name: "FK_Holdings_SavingsAccounts_SavingsAccountId",
                        column: x => x.SavingsAccountId,
                        principalSchema: "money",
                        principalTable: "SavingsAccounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Holdings_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SavingsMovements",
                schema: "money",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Kind = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    InHandChange = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SavingsChange = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SavingsAccountId = table.Column<long>(type: "bigint", nullable: true),
                    CommitmentId = table.Column<long>(type: "bigint", nullable: true),
                    PaymentId = table.Column<long>(type: "bigint", nullable: true),
                    MovedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavingsMovements", x => x.Id);
                    table.CheckConstraint("CK_SavingsMovements_Account", "[SavingsChange] = 0 OR [SavingsAccountId] IS NOT NULL");
                    table.CheckConstraint("CK_SavingsMovements_Changes", "[InHandChange] <> 0 OR [SavingsChange] <> 0");
                    table.CheckConstraint("CK_SavingsMovements_Kind", "[Kind] IN (N'transfer', N'paymentShare', N'leftover', N'payout', N'cover', N'borrow')");
                    table.ForeignKey(
                        name: "FK_SavingsMovements_Commitments_CommitmentId",
                        column: x => x.CommitmentId,
                        principalSchema: "money",
                        principalTable: "Commitments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SavingsMovements_Payments_PaymentId",
                        column: x => x.PaymentId,
                        principalSchema: "money",
                        principalTable: "Payments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SavingsMovements_SavingsAccounts_SavingsAccountId",
                        column: x => x.SavingsAccountId,
                        principalSchema: "money",
                        principalTable: "SavingsAccounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SavingsMovements_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alerts_FundId",
                schema: "app",
                table: "Alerts",
                column: "FundId");

            migrationBuilder.CreateIndex(
                name: "IX_Alerts_StockId",
                schema: "app",
                table: "Alerts",
                column: "StockId");

            migrationBuilder.CreateIndex(
                name: "IX_Alerts_UserId_CreatedAt",
                schema: "app",
                table: "Alerts",
                columns: new[] { "UserId", "CreatedAt" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_Assessments_UserId_Version",
                schema: "assistant",
                table: "Assessments",
                columns: new[] { "UserId", "Version" },
                unique: true,
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_AssetManagers_Code",
                schema: "market",
                table: "AssetManagers",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CommitmentPayments_CommitmentId_PaidOn",
                schema: "money",
                table: "CommitmentPayments",
                columns: new[] { "CommitmentId", "PaidOn" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_CommitmentPayments_UserId_PaidOn",
                schema: "money",
                table: "CommitmentPayments",
                columns: new[] { "UserId", "PaidOn" },
                descending: new[] { false, true })
                .Annotation("SqlServer:Include", new[] { "Amount", "Kind", "CommitmentId" });

            migrationBuilder.CreateIndex(
                name: "IX_Commitments_UserId_NextDue",
                schema: "money",
                table: "Commitments",
                columns: new[] { "UserId", "NextDue" },
                filter: "[RemovedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceTokens_Token",
                schema: "app",
                table: "DeviceTokens",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeviceTokens_UserId",
                schema: "app",
                table: "DeviceTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseCategories_ParentId",
                schema: "money",
                table: "ExpenseCategories",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseCategories_Slug",
                schema: "money",
                table: "ExpenseCategories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseCategories_UsualRank",
                schema: "money",
                table: "ExpenseCategories",
                column: "UsualRank",
                unique: true,
                filter: "[UsualRank] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_CategoryId",
                schema: "money",
                table: "Expenses",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_UserId_CategoryId_SpentOn",
                schema: "money",
                table: "Expenses",
                columns: new[] { "UserId", "CategoryId", "SpentOn" },
                descending: new[] { false, false, true })
                .Annotation("SqlServer:Include", new[] { "Amount" });

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_UserId_ClientId",
                schema: "money",
                table: "Expenses",
                columns: new[] { "UserId", "ClientId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_UserId_SpentOn",
                schema: "money",
                table: "Expenses",
                columns: new[] { "UserId", "SpentOn" },
                descending: new[] { false, true })
                .Annotation("SqlServer:Include", new[] { "Amount", "CategoryId" });

            migrationBuilder.CreateIndex(
                name: "IX_Favourites_FundId",
                schema: "app",
                table: "Favourites",
                column: "FundId");

            migrationBuilder.CreateIndex(
                name: "IX_Favourites_StockId",
                schema: "app",
                table: "Favourites",
                column: "StockId");

            migrationBuilder.CreateIndex(
                name: "IX_Favourites_UserId_CreatedAt",
                schema: "app",
                table: "Favourites",
                columns: new[] { "UserId", "CreatedAt" },
                descending: new[] { false, true })
                .Annotation("SqlServer:Include", new[] { "StockId", "FundId" });

            migrationBuilder.CreateIndex(
                name: "IX_Favourites_UserId_FundId",
                schema: "app",
                table: "Favourites",
                columns: new[] { "UserId", "FundId" },
                unique: true,
                filter: "[FundId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Favourites_UserId_StockId",
                schema: "app",
                table: "Favourites",
                columns: new[] { "UserId", "StockId" },
                unique: true,
                filter: "[StockId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FundCategories_ParentId",
                schema: "market",
                table: "FundCategories",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_FundCategories_Slug",
                schema: "market",
                table: "FundCategories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FundCategoryAssignments_FundCategoryId",
                schema: "market",
                table: "FundCategoryAssignments",
                column: "FundCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Funds_AssetManagerId",
                schema: "market",
                table: "Funds",
                column: "AssetManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_Funds_Code",
                schema: "market",
                table: "Funds",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Funds_TracksIndexId",
                schema: "market",
                table: "Funds",
                column: "TracksIndexId");

            migrationBuilder.CreateIndex(
                name: "IX_Holdings_SavingsAccountId",
                schema: "money",
                table: "Holdings",
                column: "SavingsAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Holdings_UserId_AssetClass",
                schema: "money",
                table: "Holdings",
                columns: new[] { "UserId", "AssetClass" })
                .Annotation("SqlServer:Include", new[] { "Amount" });

            migrationBuilder.CreateIndex(
                name: "IX_IncomeSources_UserId_Kind",
                schema: "money",
                table: "IncomeSources",
                columns: new[] { "UserId", "Kind" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IndexConstituents_StockId",
                schema: "market",
                table: "IndexConstituents",
                column: "StockId");

            migrationBuilder.CreateIndex(
                name: "IX_Indices_Code",
                schema: "market",
                table: "Indices",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LegalAcceptances_LegalDocumentId",
                schema: "app",
                table: "LegalAcceptances",
                column: "LegalDocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_LegalAcceptances_UserId_LegalDocumentId",
                schema: "app",
                table: "LegalAcceptances",
                columns: new[] { "UserId", "LegalDocumentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LegalDocuments_Kind_Version",
                schema: "app",
                table: "LegalDocuments",
                columns: new[] { "Kind", "Version" },
                unique: true,
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_AvailableAt_Id",
                schema: "app",
                table: "OutboxMessages",
                columns: new[] { "AvailableAt", "Id" },
                filter: "[ProcessedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_ProcessedAt",
                schema: "app",
                table: "OutboxMessages",
                column: "ProcessedAt",
                filter: "[ProcessedAt] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_UserId_ClientId",
                schema: "money",
                table: "Payments",
                columns: new[] { "UserId", "ClientId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_UserId_ReceivedOn",
                schema: "money",
                table: "Payments",
                columns: new[] { "UserId", "ReceivedOn" },
                descending: new[] { false, true })
                .Annotation("SqlServer:Include", new[] { "Amount", "Kind", "Destination" });

            migrationBuilder.CreateIndex(
                name: "IX_Periods_UserId_StartOn",
                schema: "money",
                table: "Periods",
                columns: new[] { "UserId", "StartOn" },
                unique: true,
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "UX_Periods_OneOpenPerUser",
                schema: "money",
                table: "Periods",
                column: "UserId",
                unique: true,
                filter: "[EndOn] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioPicks_StockId",
                schema: "money",
                table: "PortfolioPicks",
                column: "StockId");

            migrationBuilder.CreateIndex(
                name: "IX_RecoveryCodes_UserId_CodeHash",
                schema: "identity",
                table: "RecoveryCodes",
                columns: new[] { "UserId", "CodeHash" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_TokenHash",
                schema: "identity",
                table: "RefreshTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId_FamilyId",
                schema: "identity",
                table: "RefreshTokens",
                columns: new[] { "UserId", "FamilyId" });

            migrationBuilder.CreateIndex(
                name: "IX_RoleClaims_RoleId",
                schema: "identity",
                table: "RoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                schema: "identity",
                table: "Roles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_SavedDecisions_UserId_SavedAt",
                schema: "assistant",
                table: "SavedDecisions",
                columns: new[] { "UserId", "SavedAt" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_SavingsAccounts_Active",
                schema: "money",
                table: "SavingsAccounts",
                column: "UserId",
                filter: "[RemovedAt] IS NULL")
                .Annotation("SqlServer:Include", new[] { "Kind", "Amount", "CountsForEmergency" });

            migrationBuilder.CreateIndex(
                name: "IX_SavingsAccounts_UserId_Id",
                schema: "money",
                table: "SavingsAccounts",
                columns: new[] { "UserId", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_SavingsMovements_CommitmentId",
                schema: "money",
                table: "SavingsMovements",
                column: "CommitmentId");

            migrationBuilder.CreateIndex(
                name: "IX_SavingsMovements_PaymentId",
                schema: "money",
                table: "SavingsMovements",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_SavingsMovements_SavingsAccountId",
                schema: "money",
                table: "SavingsMovements",
                column: "SavingsAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_SavingsMovements_UserId_MovedOn",
                schema: "money",
                table: "SavingsMovements",
                columns: new[] { "UserId", "MovedOn" },
                descending: new[] { false, true })
                .Annotation("SqlServer:Include", new[] { "InHandChange", "Kind" });

            migrationBuilder.CreateIndex(
                name: "IX_Sectors_Slug",
                schema: "market",
                table: "Sectors",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ShariahOpinions_StockId_Source",
                schema: "market",
                table: "ShariahOpinions",
                columns: new[] { "StockId", "Source" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Stocks_SectorId",
                schema: "market",
                table: "Stocks",
                column: "SectorId");

            migrationBuilder.CreateIndex(
                name: "IX_Stocks_Ticker",
                schema: "market",
                table: "Stocks",
                column: "Ticker",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupportMessages_CreatedAt",
                schema: "app",
                table: "SupportMessages",
                column: "CreatedAt",
                filter: "[HandledAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_SupportMessages_UserId",
                schema: "app",
                table: "SupportMessages",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserClaims_UserId",
                schema: "identity",
                table: "UserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLogins_UserId",
                schema: "identity",
                table: "UserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                schema: "identity",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                schema: "identity",
                table: "Users",
                column: "NormalizedEmail",
                unique: true,
                filter: "[NormalizedEmail] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                schema: "identity",
                table: "Users",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Alerts",
                schema: "app");

            migrationBuilder.DropTable(
                name: "Assessments",
                schema: "assistant");

            migrationBuilder.DropTable(
                name: "Assumptions",
                schema: "assistant");

            migrationBuilder.DropTable(
                name: "CommitmentPayments",
                schema: "money");

            migrationBuilder.DropTable(
                name: "DeviceTokens",
                schema: "app");

            migrationBuilder.DropTable(
                name: "Expenses",
                schema: "money");

            migrationBuilder.DropTable(
                name: "Favourites",
                schema: "app");

            migrationBuilder.DropTable(
                name: "FundCategoryAssignments",
                schema: "market");

            migrationBuilder.DropTable(
                name: "FundPerformance",
                schema: "market");

            migrationBuilder.DropTable(
                name: "GoldQuotes",
                schema: "market");

            migrationBuilder.DropTable(
                name: "Holdings",
                schema: "money");

            migrationBuilder.DropTable(
                name: "IncomeSources",
                schema: "money");

            migrationBuilder.DropTable(
                name: "IndexConstituents",
                schema: "market");

            migrationBuilder.DropTable(
                name: "JobSettings",
                schema: "app");

            migrationBuilder.DropTable(
                name: "LegalAcceptances",
                schema: "app");

            migrationBuilder.DropTable(
                name: "LessonProgress",
                schema: "app");

            migrationBuilder.DropTable(
                name: "MoneySetups",
                schema: "money");

            migrationBuilder.DropTable(
                name: "OutboxMessages",
                schema: "app");

            migrationBuilder.DropTable(
                name: "Periods",
                schema: "money");

            migrationBuilder.DropTable(
                name: "PersonalDetails",
                schema: "identity");

            migrationBuilder.DropTable(
                name: "PortfolioPicks",
                schema: "money");

            migrationBuilder.DropTable(
                name: "RecoveryCodes",
                schema: "identity");

            migrationBuilder.DropTable(
                name: "RefreshTokens",
                schema: "identity");

            migrationBuilder.DropTable(
                name: "RoleClaims",
                schema: "identity");

            migrationBuilder.DropTable(
                name: "SavedDecisions",
                schema: "assistant");

            migrationBuilder.DropTable(
                name: "SavingsMovements",
                schema: "money");

            migrationBuilder.DropTable(
                name: "ShariahOpinions",
                schema: "market");

            migrationBuilder.DropTable(
                name: "ShariahVerdicts",
                schema: "market");

            migrationBuilder.DropTable(
                name: "StockFundamentals",
                schema: "market");

            migrationBuilder.DropTable(
                name: "StockLevels",
                schema: "market");

            migrationBuilder.DropTable(
                name: "StockQuotes",
                schema: "market");

            migrationBuilder.DropTable(
                name: "StockValuations",
                schema: "market");

            migrationBuilder.DropTable(
                name: "SupportMessages",
                schema: "app");

            migrationBuilder.DropTable(
                name: "SystemSettings",
                schema: "app");

            migrationBuilder.DropTable(
                name: "UserClaims",
                schema: "identity");

            migrationBuilder.DropTable(
                name: "UserLogins",
                schema: "identity");

            migrationBuilder.DropTable(
                name: "UserRoles",
                schema: "identity");

            migrationBuilder.DropTable(
                name: "UserSettings",
                schema: "app");

            migrationBuilder.DropTable(
                name: "UserTokens",
                schema: "identity");

            migrationBuilder.DropTable(
                name: "ExpenseCategories",
                schema: "money");

            migrationBuilder.DropTable(
                name: "FundCategories",
                schema: "market");

            migrationBuilder.DropTable(
                name: "Funds",
                schema: "market");

            migrationBuilder.DropTable(
                name: "LegalDocuments",
                schema: "app");

            migrationBuilder.DropTable(
                name: "Commitments",
                schema: "money");

            migrationBuilder.DropTable(
                name: "Payments",
                schema: "money");

            migrationBuilder.DropTable(
                name: "SavingsAccounts",
                schema: "money");

            migrationBuilder.DropTable(
                name: "Stocks",
                schema: "market");

            migrationBuilder.DropTable(
                name: "Roles",
                schema: "identity");

            migrationBuilder.DropTable(
                name: "AssetManagers",
                schema: "market");

            migrationBuilder.DropTable(
                name: "Indices",
                schema: "market");

            migrationBuilder.DropTable(
                name: "Users",
                schema: "identity");

            migrationBuilder.DropTable(
                name: "Sectors",
                schema: "market");
        }
    }
}

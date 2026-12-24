using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Meezan.Infrastructure.Persistence.Sql.Migrations
{
    /// <summary>The emergency fund gets its own balance, outside savings.</summary>
    public partial class EmergencyFund : Migration
    {
        /// <summary>
        /// What each user moved with the "transfer to emergency" step leaves the cash savings it went to and becomes the fund's balance,
        /// but never more than what is still in that account. A user's total stays the same and other cash is not touched.
        /// An account that held nothing else is removed, unless something still points at it.
        /// </summary>
        private const string MoveIntoFund = """
            SELECT a.Id, a.UserId, CASE WHEN SUM(m.SavingsChange) < a.Amount THEN SUM(m.SavingsChange) ELSE a.Amount END AS Moved
            INTO #Moved
            FROM money.SavingsMovements m JOIN money.SavingsAccounts a ON a.Id = m.SavingsAccountId
            WHERE m.Kind = N'transfer' AND a.RemovedAt IS NULL AND a.Amount > 0
            GROUP BY a.Id, a.UserId, a.Amount;

            INSERT money.EmergencyAccounts (UserId, Amount, UpdatedAt)
            SELECT UserId, SUM(Moved), SYSUTCDATETIME() FROM #Moved GROUP BY UserId;

            UPDATE money.SavingsMovements SET EmergencyChange = SavingsChange, SavingsChange = 0, SavingsAccountId = NULL WHERE Kind = N'transfer';

            UPDATE a SET Amount = a.Amount - t.Moved, UpdatedAt = SYSUTCDATETIME(),
                RemovedAt = CASE WHEN a.Amount = t.Moved
                    AND NOT EXISTS (SELECT 1 FROM money.SavingsMovements m WHERE m.SavingsAccountId = a.Id)
                    AND NOT EXISTS (SELECT 1 FROM money.Holdings h WHERE h.SavingsAccountId = a.Id) THEN SYSUTCDATETIME() END
            FROM money.SavingsAccounts a JOIN #Moved t ON t.Id = a.Id;

            DROP TABLE #Moved;
            """;

        /// <summary>Everything in the fund becomes cash savings again.</summary>
        private const string MoveBackToSavings = """
            INSERT money.SavingsAccounts (UserId, Kind, Amount, CountsForEmergency, CreatedAt, UpdatedAt)
            SELECT u.UserId, N'cash', 0, 1, SYSUTCDATETIME(), SYSUTCDATETIME()
            FROM (SELECT UserId FROM money.EmergencyAccounts UNION SELECT UserId FROM money.SavingsMovements WHERE EmergencyChange <> 0) u
            WHERE NOT EXISTS (SELECT 1 FROM money.SavingsAccounts a WHERE a.UserId = u.UserId AND a.Kind = N'cash' AND a.RemovedAt IS NULL);

            SELECT a.UserId, MIN(a.Id) AS Id INTO #Cash FROM money.SavingsAccounts a WHERE a.Kind = N'cash' AND a.RemovedAt IS NULL GROUP BY a.UserId;

            UPDATE a SET Amount = a.Amount + f.Amount, UpdatedAt = SYSUTCDATETIME()
            FROM money.SavingsAccounts a JOIN #Cash c ON c.Id = a.Id JOIN money.EmergencyAccounts f ON f.UserId = a.UserId;

            DELETE money.SavingsMovements WHERE Kind = N'shift';

            UPDATE m SET SavingsChange = m.EmergencyChange, SavingsAccountId = c.Id
            FROM money.SavingsMovements m JOIN #Cash c ON c.UserId = m.UserId WHERE m.EmergencyChange <> 0;

            DROP TABLE #Cash;
            """;

        private static string Batch(string sql) => $"EXEC(N'{sql.Replace("'", "''")}');";

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_SavingsMovements_Changes",
                schema: "money",
                table: "SavingsMovements");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SavingsMovements_Kind",
                schema: "money",
                table: "SavingsMovements");

            migrationBuilder.AddColumn<decimal>(
                name: "EmergencyChange",
                schema: "money",
                table: "SavingsMovements",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "EssentialsKept",
                schema: "money",
                table: "MoneySetups",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "EmergencyAccounts",
                schema: "money",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmergencyAccounts", x => x.UserId);
                    table.CheckConstraint("CK_EmergencyAccounts_Amount", "[Amount] >= 0");
                    table.ForeignKey(
                        name: "FK_EmergencyAccounts_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_SavingsMovements_Changes",
                schema: "money",
                table: "SavingsMovements",
                sql: "[InHandChange] <> 0 OR [SavingsChange] <> 0 OR [EmergencyChange] <> 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SavingsMovements_Kind",
                schema: "money",
                table: "SavingsMovements",
                sql: "[Kind] IN (N'transfer', N'paymentShare', N'leftover', N'payout', N'cover', N'borrow', N'shift')");

            // Its own batch: the idempotent script would not compile a column that was added above it.
            migrationBuilder.Sql(Batch(MoveIntoFund));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(Batch(MoveBackToSavings));

            migrationBuilder.DropTable(
                name: "EmergencyAccounts",
                schema: "money");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SavingsMovements_Changes",
                schema: "money",
                table: "SavingsMovements");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SavingsMovements_Kind",
                schema: "money",
                table: "SavingsMovements");

            migrationBuilder.DropColumn(
                name: "EmergencyChange",
                schema: "money",
                table: "SavingsMovements");

            migrationBuilder.DropColumn(
                name: "EssentialsKept",
                schema: "money",
                table: "MoneySetups");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SavingsMovements_Changes",
                schema: "money",
                table: "SavingsMovements",
                sql: "[InHandChange] <> 0 OR [SavingsChange] <> 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SavingsMovements_Kind",
                schema: "money",
                table: "SavingsMovements",
                sql: "[Kind] IN (N'transfer', N'paymentShare', N'leftover', N'payout', N'cover', N'borrow')");
        }
    }
}

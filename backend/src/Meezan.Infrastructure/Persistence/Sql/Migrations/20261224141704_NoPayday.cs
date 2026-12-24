using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Meezan.Infrastructure.Persistence.Sql.Migrations
{
    /// <inheritdoc />
    public partial class NoPayday : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_IncomeSources_Payday",
                schema: "money",
                table: "IncomeSources");

            migrationBuilder.DropColumn(
                name: "NotifyPayday",
                schema: "app",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "CommitmentsDone",
                schema: "money",
                table: "MoneySetups");

            migrationBuilder.DropColumn(
                name: "SalaryArrivedOn",
                schema: "money",
                table: "MoneySetups");

            migrationBuilder.DropColumn(
                name: "SavingsDone",
                schema: "money",
                table: "MoneySetups");

            migrationBuilder.DropColumn(
                name: "FromDay",
                schema: "money",
                table: "IncomeSources");

            migrationBuilder.DropColumn(
                name: "ToDay",
                schema: "money",
                table: "IncomeSources");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "NotifyPayday",
                schema: "app",
                table: "UserSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CommitmentsDone",
                schema: "money",
                table: "MoneySetups",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateOnly>(
                name: "SalaryArrivedOn",
                schema: "money",
                table: "MoneySetups",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SavingsDone",
                schema: "money",
                table: "MoneySetups",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<byte>(
                name: "FromDay",
                schema: "money",
                table: "IncomeSources",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "ToDay",
                schema: "money",
                table: "IncomeSources",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_IncomeSources_Payday",
                schema: "money",
                table: "IncomeSources",
                sql: "([FromDay] IS NULL AND [ToDay] IS NULL) OR ([Kind] = N'salary' AND [FromDay] IS NOT NULL AND [ToDay] IS NOT NULL AND [FromDay] BETWEEN 1 AND 31 AND [ToDay] BETWEEN 1 AND 31)");
        }
    }
}

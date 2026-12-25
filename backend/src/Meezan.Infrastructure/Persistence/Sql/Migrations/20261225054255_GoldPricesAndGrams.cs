using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Meezan.Infrastructure.Persistence.Sql.Migrations
{
    /// <summary>
    /// Six new columns and two checks, nothing else: what a shop pays for gold and the moment of the price, gold in savings by weight, jewellery that is worn, and the grams of a movement.
    /// No row changes: every column is empty (worn is "no") until someone writes to it. Going back drops them, and gold by weight stays with its last value in pounds.
    /// </summary>
    public partial class GoldPricesAndGrams : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "GramsChange",
                schema: "money",
                table: "SavingsMovements",
                type: "decimal(9,3)",
                precision: 9,
                scale: 3,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Grams",
                schema: "money",
                table: "SavingsAccounts",
                type: "decimal(9,3)",
                precision: 9,
                scale: 3,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsForWearing",
                schema: "money",
                table: "SavingsAccounts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<byte>(
                name: "Karat",
                schema: "money",
                table: "SavingsAccounts",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BuyPerGram",
                schema: "market",
                table: "GoldQuotes",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PricedAt",
                schema: "market",
                table: "GoldQuotes",
                type: "datetime2(3)",
                precision: 3,
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_SavingsAccounts_Gold",
                schema: "money",
                table: "SavingsAccounts",
                sql: "([Grams] IS NULL AND [Karat] IS NULL) OR ([Grams] >= 0 AND [Grams] IS NOT NULL AND [Karat] IS NOT NULL AND [Karat] IN (24, 22, 21, 18, 14) AND [Kind] = N'gold')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_GoldQuotes_Buy",
                schema: "market",
                table: "GoldQuotes",
                sql: "[BuyPerGram] IS NULL OR ([BuyPerGram] > 0 AND [BuyPerGram] <= [PricePerGram])");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_SavingsAccounts_Gold",
                schema: "money",
                table: "SavingsAccounts");

            migrationBuilder.DropCheckConstraint(
                name: "CK_GoldQuotes_Buy",
                schema: "market",
                table: "GoldQuotes");

            migrationBuilder.DropColumn(
                name: "GramsChange",
                schema: "money",
                table: "SavingsMovements");

            migrationBuilder.DropColumn(
                name: "Grams",
                schema: "money",
                table: "SavingsAccounts");

            migrationBuilder.DropColumn(
                name: "IsForWearing",
                schema: "money",
                table: "SavingsAccounts");

            migrationBuilder.DropColumn(
                name: "Karat",
                schema: "money",
                table: "SavingsAccounts");

            migrationBuilder.DropColumn(
                name: "BuyPerGram",
                schema: "market",
                table: "GoldQuotes");

            migrationBuilder.DropColumn(
                name: "PricedAt",
                schema: "market",
                table: "GoldQuotes");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Meezan.Infrastructure.Persistence.Sql.Migrations
{
    /// <inheritdoc />
    public partial class FundReturnSources : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Return1M",
                schema: "market",
                table: "FundPerformance");

            migrationBuilder.DropColumn(
                name: "Return3M",
                schema: "market",
                table: "FundPerformance");

            migrationBuilder.DropColumn(
                name: "Return6M",
                schema: "market",
                table: "FundPerformance");

            migrationBuilder.AddColumn<string>(
                name: "Return1YSource",
                schema: "market",
                table: "FundPerformance",
                type: "nvarchar(24)",
                maxLength: 24,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Return3YSource",
                schema: "market",
                table: "FundPerformance",
                type: "nvarchar(24)",
                maxLength: 24,
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_FundPerformance_Return1YSource",
                schema: "market",
                table: "FundPerformance",
                sql: "[Return1YSource] IN (N'history', N'provider')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_FundPerformance_Return3YSource",
                schema: "market",
                table: "FundPerformance",
                sql: "[Return3YSource] IN (N'history', N'provider')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_FundPerformance_Return1YSource",
                schema: "market",
                table: "FundPerformance");

            migrationBuilder.DropCheckConstraint(
                name: "CK_FundPerformance_Return3YSource",
                schema: "market",
                table: "FundPerformance");

            migrationBuilder.DropColumn(
                name: "Return1YSource",
                schema: "market",
                table: "FundPerformance");

            migrationBuilder.DropColumn(
                name: "Return3YSource",
                schema: "market",
                table: "FundPerformance");

            migrationBuilder.AddColumn<decimal>(
                name: "Return1M",
                schema: "market",
                table: "FundPerformance",
                type: "decimal(9,4)",
                precision: 9,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Return3M",
                schema: "market",
                table: "FundPerformance",
                type: "decimal(9,4)",
                precision: 9,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Return6M",
                schema: "market",
                table: "FundPerformance",
                type: "decimal(9,4)",
                precision: 9,
                scale: 4,
                nullable: true);
        }
    }
}

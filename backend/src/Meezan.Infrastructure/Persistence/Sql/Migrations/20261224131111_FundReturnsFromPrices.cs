using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Meezan.Infrastructure.Persistence.Sql.Migrations
{
    /// <inheritdoc />
    public partial class FundReturnsFromPrices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.AddColumn<decimal>(
                name: "ReturnYtd",
                schema: "market",
                table: "FundPerformance",
                type: "decimal(9,4)",
                precision: 9,
                scale: 4,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Return3M",
                schema: "market",
                table: "FundPerformance");

            migrationBuilder.DropColumn(
                name: "Return6M",
                schema: "market",
                table: "FundPerformance");

            migrationBuilder.DropColumn(
                name: "ReturnYtd",
                schema: "market",
                table: "FundPerformance");
        }
    }
}

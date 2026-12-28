using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stashly.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class RecurringItemKinds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Kind",
                table: "RecurringRules",
                type: "INTEGER",
                nullable: false,
                defaultValue: 1);

            // Existing rows keep their meaning: expenses become DebitOrder (1, set via the column default),
            // income rules become Income (2). Transactions are untouched.
            migrationBuilder.Sql("UPDATE \"RecurringRules\" SET \"Kind\" = 2 WHERE \"Type\" = 0;");

            migrationBuilder.CreateTable(
                name: "RecurringItemPayments",
                columns: table => new
                {
                    RecurringRuleId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Month = table.Column<string>(type: "TEXT", maxLength: 7, nullable: false),
                    PaidAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecurringItemPayments", x => new { x.RecurringRuleId, x.Month });
                    table.ForeignKey(
                        name: "FK_RecurringItemPayments_RecurringRules_RecurringRuleId",
                        column: x => x.RecurringRuleId,
                        principalTable: "RecurringRules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RecurringItemPayments");

            migrationBuilder.DropColumn(
                name: "Kind",
                table: "RecurringRules");
        }
    }
}

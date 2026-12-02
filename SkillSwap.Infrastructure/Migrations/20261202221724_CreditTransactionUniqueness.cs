using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillSwap.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CreditTransactionUniqueness : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CreditTransactions_BookingId",
                table: "CreditTransactions");

            migrationBuilder.CreateIndex(
                name: "IX_CreditTransactions_BookingId_TransactionType",
                table: "CreditTransactions",
                columns: new[] { "BookingId", "TransactionType" },
                unique: true,
                filter: "[BookingId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CreditTransactions_BookingId_TransactionType",
                table: "CreditTransactions");

            migrationBuilder.CreateIndex(
                name: "IX_CreditTransactions_BookingId",
                table: "CreditTransactions",
                column: "BookingId");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitnessCenter.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EnhanceReminderWithProcessing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ProcessedDate",
                table: "Reminders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MembershipId",
                table: "Reminders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProcessAttempts",
                table: "Reminders",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProcessedDate",
                table: "Reminders");

            migrationBuilder.DropColumn(
                name: "MembershipId",
                table: "Reminders");

            migrationBuilder.DropColumn(
                name: "ProcessAttempts",
                table: "Reminders");
        }
    }
}

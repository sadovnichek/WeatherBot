using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BotInfrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Add_NextScheduledTime_InJobs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Completed",
                table: "Jobs");

            migrationBuilder.RenameColumn(
                name: "PerformingTimeUtc",
                table: "Jobs",
                newName: "NextScheduledExecution");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NextScheduledExecution",
                table: "Jobs",
                newName: "PerformingTimeUtc");

            migrationBuilder.AddColumn<bool>(
                name: "Completed",
                table: "Jobs",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }
    }
}

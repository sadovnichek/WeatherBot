using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BotInfrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Delete_JobId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Id",
                table: "Jobs");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "Id",
                table: "Jobs",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0L);
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NotificationService.Migrations
{
    /// <inheritdoc />
    public partial class InitNotification_009 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GroupName",
                table: "UserConnections",
                newName: "Type");

            migrationBuilder.AddColumn<long>(
                name: "duration",
                table: "UserConnections",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "duration",
                table: "UserConnections");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "UserConnections",
                newName: "GroupName");
        }
    }
}

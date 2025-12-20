using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserService.Migrations
{
    /// <inheritdoc />
    public partial class Update_FK_1User_to_1RescueOnMap : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_RecueUserOnMaps_UserId",
                table: "RecueUserOnMaps",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RecueUserOnMaps_Users_UserId",
                table: "RecueUserOnMaps",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecueUserOnMaps_Users_UserId",
                table: "RecueUserOnMaps");

            migrationBuilder.DropIndex(
                name: "IX_RecueUserOnMaps_UserId",
                table: "RecueUserOnMaps");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NotificationService.Migrations
{
    /// <inheritdoc />
    public partial class InitNotification_006 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeviceInfo",
                table: "UserConnections");

            migrationBuilder.DropColumn(
                name: "IpAddress",
                table: "UserConnections");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "UserConnections",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "UserConnections");

            migrationBuilder.AddColumn<string>(
                name: "DeviceInfo",
                table: "UserConnections",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IpAddress",
                table: "UserConnections",
                type: "text",
                nullable: true);
        }
    }
}

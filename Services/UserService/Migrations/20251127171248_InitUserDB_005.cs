using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserService.Migrations
{
    /// <inheritdoc />
    public partial class InitUserDB_005 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Rescues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RescueUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    RescueUserName = table.Column<string>(type: "text", nullable: true),
                    RescueUserPhone = table.Column<string>(type: "text", nullable: true),
                    RescueUserMail = table.Column<string>(type: "text", nullable: true),
                    VictimUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    VictimUserName = table.Column<string>(type: "text", nullable: true),
                    VictimUserPhone = table.Column<string>(type: "text", nullable: true),
                    VictimUserMail = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CancelReason = table.Column<string>(type: "text", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    DistanceValue = table.Column<double>(type: "double precision", nullable: true),
                    DistanceUnit = table.Column<string>(type: "text", nullable: true),
                    Route = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rescues", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Rescues");
        }
    }
}

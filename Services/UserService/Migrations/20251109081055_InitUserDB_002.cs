using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserService.Migrations
{
   /// <inheritdoc />
   public partial class InitUserDB_002 : Migration
   {
      /// <inheritdoc />
      protected override void Up(MigrationBuilder migrationBuilder)
      {
         // ✅ Create NotificationGroups if not exists
         migrationBuilder.Sql(@"
    DO $$
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM pg_tables WHERE tablename = 'NotificationGroups') THEN
            CREATE TABLE ""NotificationGroups"" (
                ""Id"" uuid NOT NULL,
                ""GroupCode"" character varying(100) NOT NULL,
                ""GroupName"" character varying(255),
                ""Active"" boolean NOT NULL DEFAULT TRUE,
                ""Description"" text,
                ""CreatedAt"" timestamp with time zone NOT NULL DEFAULT (NOW()),
                CONSTRAINT ""PK_NotificationGroups"" PRIMARY KEY (""Id"")
            );
        END IF;
    END $$;
    ");

         // ✅ Create UserMessages if not exists
         migrationBuilder.Sql(@"
    DO $$
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM pg_tables WHERE tablename = 'UserMessages') THEN
            CREATE TABLE ""UserMessages"" (
                ""Id"" uuid NOT NULL,
                ""UserId"" uuid NOT NULL,
                ""Title"" text,
                ""Content"" text,
                ""Icon"" text,
                ""Seen"" boolean NOT NULL DEFAULT TRUE,
                ""CreatedAt"" timestamp with time zone NOT NULL DEFAULT (NOW()),
                CONSTRAINT ""PK_UserMessages"" PRIMARY KEY (""Id"")
            );
        END IF;
    END $$;
    ");

         // ✅ Create UserNotiGroups if not exists
         migrationBuilder.Sql(@"
    DO $$
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM pg_tables WHERE tablename = 'UserNotiGroups') THEN
            CREATE TABLE ""UserNotiGroups"" (
                ""Id"" uuid NOT NULL,
                ""GroupID"" uuid NOT NULL,
                ""UserId"" uuid NOT NULL,
                ""CreatedAt"" timestamp with time zone NOT NULL,
                CONSTRAINT ""PK_UserNotiGroups"" PRIMARY KEY (""Id""),
                CONSTRAINT ""FK_UserNotiGroups_NotificationGroups_GroupID"" FOREIGN KEY (""GroupID"") REFERENCES ""NotificationGroups""(""Id"") ON DELETE CASCADE
            );
            CREATE INDEX ""IX_UserNotiGroups_GroupID"" ON ""UserNotiGroups"" (""GroupID"");
        END IF;
    END $$;
    ");
      }

      /// <inheritdoc />
      protected override void Down(MigrationBuilder migrationBuilder)
      {
         migrationBuilder.DropTable(name: "UserNotiGroups", schema: null);
         migrationBuilder.DropTable(name: "UserMessages", schema: null);
         migrationBuilder.DropTable(name: "NotificationGroups", schema: null);
      }

   }
}

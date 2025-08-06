using System;
using Microsoft.EntityFrameworkCore.Migrations;

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Forms",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(nullable: false),
                Frequency = table.Column<int>(nullable: false),
                PeriodicFrequency = table.Column<int>(nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Forms", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Schedules",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FormId = table.Column<int>(nullable: false),
                Frequency = table.Column<int>(nullable: false),
                PeriodicFrequency = table.Column<int>(nullable: true),
                LastRun = table.Column<DateTime>(nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Schedules", x => x.Id);
                table.ForeignKey(
                    name: "FK_Schedules_Forms_FormId",
                    column: x => x.FormId,
                    principalTable: "Forms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ScheduleRunLog",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ScheduleId = table.Column<int>(nullable: false),
                RunTime = table.Column<DateTime>(nullable: false),
                Status = table.Column<string>(nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ScheduleRunLog", x => x.Id);
                table.ForeignKey(
                    name: "FK_ScheduleRunLog_Schedules_ScheduleId",
                    column: x => x.ScheduleId,
                    principalTable: "Schedules",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "LastRunTracker",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ScheduleId = table.Column<int>(nullable: false),
                LastRunTime = table.Column<DateTime>(nullable: true),
                Status = table.Column<string>(nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LastRunTracker", x => x.Id);
                table.ForeignKey(
                    name: "FK_LastRunTracker_Schedules_ScheduleId",
                    column: x => x.ScheduleId,
                    principalTable: "Schedules",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Schedules_FormId",
            table: "Schedules",
            column: "FormId");

        migrationBuilder.CreateIndex(
            name: "IX_ScheduleRunLog_ScheduleId",
            table: "ScheduleRunLog",
            column: "ScheduleId");

        migrationBuilder.CreateIndex(
            name: "IX_LastRunTracker_ScheduleId",
            table: "LastRunTracker",
            column: "ScheduleId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ScheduleRunLog");

        migrationBuilder.DropTable(
            name: "LastRunTracker");

        migrationBuilder.DropTable(
            name: "Schedules");

        migrationBuilder.DropTable(
            name: "Forms");
    }
}
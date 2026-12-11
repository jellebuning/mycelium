using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mycelium.Api.Persistence.EfCore.Migrations;

/// <inheritdoc />
public partial class AddJobDefinitionsAndRunEnvelope : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<DateTime>(
            name: "CompletedAt",
            table: "DiskCleanupRuns",
            type: "datetime2",
            nullable: true,
            oldClrType: typeof(DateTime),
            oldType: "datetime2");

        migrationBuilder.AddColumn<string>(
            name: "Error",
            table: "DiskCleanupRuns",
            type: "nvarchar(2000)",
            maxLength: 2000,
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "Status",
            table: "DiskCleanupRuns",
            type: "int",
            nullable: false,
            defaultValue: 0);

        // Runs stored before statuses existed were all reported on completion, so they succeeded.
        migrationBuilder.Sql("UPDATE DiskCleanupRuns SET Status = 2");

        migrationBuilder.CreateTable(
            name: "DeviceJobOverrides",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DeviceId = table.Column<int>(type: "int", nullable: false),
                Key = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                Enabled = table.Column<bool>(type: "bit", nullable: true),
                Cron = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                TimeoutSeconds = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DeviceJobOverrides", x => x.Id);
                table.ForeignKey(
                    name: "FK_DeviceJobOverrides_Devices_DeviceId",
                    column: x => x.DeviceId,
                    principalTable: "Devices",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "JobDefinitions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OrganisationId = table.Column<int>(type: "int", nullable: false),
                Key = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                Kind = table.Column<int>(type: "int", nullable: false),
                Triggers = table.Column<int>(type: "int", nullable: false),
                Cron = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                TimeoutSeconds = table.Column<int>(type: "int", nullable: false),
                Enabled = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_JobDefinitions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ModuleStatuses",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DeviceId = table.Column<int>(type: "int", nullable: false),
                Key = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                Supported = table.Column<bool>(type: "bit", nullable: false),
                LastSuccessAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastErrorAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastError = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ModuleStatuses", x => x.Id);
                table.ForeignKey(
                    name: "FK_ModuleStatuses_Devices_DeviceId",
                    column: x => x.DeviceId,
                    principalTable: "Devices",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_DeviceJobOverrides_DeviceId_Key",
            table: "DeviceJobOverrides",
            columns: new[] { "DeviceId", "Key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_JobDefinitions_OrganisationId_Key",
            table: "JobDefinitions",
            columns: new[] { "OrganisationId", "Key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ModuleStatuses_DeviceId_Key",
            table: "ModuleStatuses",
            columns: new[] { "DeviceId", "Key" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "DeviceJobOverrides");

        migrationBuilder.DropTable(
            name: "JobDefinitions");

        migrationBuilder.DropTable(
            name: "ModuleStatuses");

        migrationBuilder.DropColumn(
            name: "Error",
            table: "DiskCleanupRuns");

        migrationBuilder.DropColumn(
            name: "Status",
            table: "DiskCleanupRuns");

        migrationBuilder.AlterColumn<DateTime>(
            name: "CompletedAt",
            table: "DiskCleanupRuns",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
            oldClrType: typeof(DateTime),
            oldType: "datetime2",
            oldNullable: true);
    }
}

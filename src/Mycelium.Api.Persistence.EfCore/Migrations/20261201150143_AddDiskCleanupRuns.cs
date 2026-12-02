using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mycelium.Api.Persistence.EfCore.Migrations;

/// <inheritdoc />
public partial class AddDiskCleanupRuns : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "DiskCleanupRuns",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DeviceId = table.Column<int>(type: "int", nullable: false),
                StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                BytesFreed = table.Column<long>(type: "bigint", nullable: false),
                FilesDeleted = table.Column<int>(type: "int", nullable: false),
                FilesSkipped = table.Column<int>(type: "int", nullable: false),
                Errors = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DiskCleanupRuns", x => x.Id);
                table.ForeignKey(
                    name: "FK_DiskCleanupRuns_Devices_DeviceId",
                    column: x => x.DeviceId,
                    principalTable: "Devices",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "DiskCleanupRunTargets",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DiskCleanupRunId = table.Column<int>(type: "int", nullable: false),
                Target = table.Column<string>(type: "nvarchar(max)", nullable: false),
                BytesFreed = table.Column<long>(type: "bigint", nullable: false),
                FilesDeleted = table.Column<int>(type: "int", nullable: false),
                FilesSkipped = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DiskCleanupRunTargets", x => x.Id);
                table.ForeignKey(
                    name: "FK_DiskCleanupRunTargets_DiskCleanupRuns_DiskCleanupRunId",
                    column: x => x.DiskCleanupRunId,
                    principalTable: "DiskCleanupRuns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_DiskCleanupRuns_DeviceId",
            table: "DiskCleanupRuns",
            column: "DeviceId");

        migrationBuilder.CreateIndex(
            name: "IX_DiskCleanupRunTargets_DiskCleanupRunId",
            table: "DiskCleanupRunTargets",
            column: "DiskCleanupRunId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "DiskCleanupRunTargets");

        migrationBuilder.DropTable(
            name: "DiskCleanupRuns");
    }
}

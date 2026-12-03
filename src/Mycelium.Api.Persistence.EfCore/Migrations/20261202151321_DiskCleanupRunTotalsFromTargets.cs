using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mycelium.Api.Persistence.EfCore.Migrations;

/// <inheritdoc />
public partial class DiskCleanupRunTotalsFromTargets : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "BytesFreed",
            table: "DiskCleanupRuns");

        migrationBuilder.DropColumn(
            name: "FilesDeleted",
            table: "DiskCleanupRuns");

        migrationBuilder.DropColumn(
            name: "FilesSkipped",
            table: "DiskCleanupRuns");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<long>(
            name: "BytesFreed",
            table: "DiskCleanupRuns",
            type: "bigint",
            nullable: false,
            defaultValue: 0L);

        migrationBuilder.AddColumn<int>(
            name: "FilesDeleted",
            table: "DiskCleanupRuns",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "FilesSkipped",
            table: "DiskCleanupRuns",
            type: "int",
            nullable: false,
            defaultValue: 0);
    }
}

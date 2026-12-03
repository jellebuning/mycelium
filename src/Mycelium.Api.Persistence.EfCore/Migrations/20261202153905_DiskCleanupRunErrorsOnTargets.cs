using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mycelium.Api.Persistence.EfCore.Migrations;

/// <inheritdoc />
public partial class DiskCleanupRunErrorsOnTargets : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Errors",
            table: "DiskCleanupRuns");

        migrationBuilder.AddColumn<string>(
            name: "Errors",
            table: "DiskCleanupRunTargets",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "[]");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Errors",
            table: "DiskCleanupRunTargets");

        migrationBuilder.AddColumn<string>(
            name: "Errors",
            table: "DiskCleanupRuns",
            type: "nvarchar(max)",
            nullable: true);
    }
}

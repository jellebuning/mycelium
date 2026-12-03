using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mycelium.Api.Persistence.EfCore.Migrations;

/// <inheritdoc />
public partial class DeviceDisksRequireDevice : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_DeviceDisks_Devices_DeviceId",
            table: "DeviceDisks");

        migrationBuilder.Sql("DELETE FROM [DeviceDisks] WHERE [DeviceId] IS NULL");

        migrationBuilder.AlterColumn<int>(
            name: "DeviceId",
            table: "DeviceDisks",
            type: "int",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);

        migrationBuilder.AddForeignKey(
            name: "FK_DeviceDisks_Devices_DeviceId",
            table: "DeviceDisks",
            column: "DeviceId",
            principalTable: "Devices",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_DeviceDisks_Devices_DeviceId",
            table: "DeviceDisks");

        migrationBuilder.AlterColumn<int>(
            name: "DeviceId",
            table: "DeviceDisks",
            type: "int",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.AddForeignKey(
            name: "FK_DeviceDisks_Devices_DeviceId",
            table: "DeviceDisks",
            column: "DeviceId",
            principalTable: "Devices",
            principalColumn: "Id");
    }
}

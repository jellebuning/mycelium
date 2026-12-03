using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mycelium.Api.Persistence.EfCore.Migrations;

/// <inheritdoc />
public partial class DeviceSoftwareRequiresDevice : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_DeviceSoftware_Devices_DeviceId",
            table: "DeviceSoftware");

        migrationBuilder.Sql("DELETE FROM [DeviceSoftware] WHERE [DeviceId] IS NULL");

        migrationBuilder.AlterColumn<int>(
            name: "DeviceId",
            table: "DeviceSoftware",
            type: "int",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);

        migrationBuilder.AddForeignKey(
            name: "FK_DeviceSoftware_Devices_DeviceId",
            table: "DeviceSoftware",
            column: "DeviceId",
            principalTable: "Devices",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_DeviceSoftware_Devices_DeviceId",
            table: "DeviceSoftware");

        migrationBuilder.AlterColumn<int>(
            name: "DeviceId",
            table: "DeviceSoftware",
            type: "int",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.AddForeignKey(
            name: "FK_DeviceSoftware_Devices_DeviceId",
            table: "DeviceSoftware",
            column: "DeviceId",
            principalTable: "Devices",
            principalColumn: "Id");
    }
}

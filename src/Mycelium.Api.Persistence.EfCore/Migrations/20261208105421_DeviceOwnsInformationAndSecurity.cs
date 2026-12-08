using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mycelium.Api.Persistence.EfCore.Migrations;

/// <inheritdoc />
public partial class DeviceOwnsInformationAndSecurity : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "DeviceId",
            table: "DeviceSecurities",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "DeviceId",
            table: "DeviceInformation",
            type: "int",
            nullable: false,
            defaultValue: 0);

        // Move the link from the device to the row, then drop rows no device pointed at.
        migrationBuilder.Sql("UPDATE s SET s.[DeviceId] = d.[Id] FROM [DeviceSecurities] s JOIN [Devices] d ON d.[DeviceSecurityId] = s.[Id]");
        migrationBuilder.Sql("UPDATE i SET i.[DeviceId] = d.[Id] FROM [DeviceInformation] i JOIN [Devices] d ON d.[DeviceInformationId] = i.[Id]");
        migrationBuilder.Sql("DELETE FROM [DeviceSecurities] WHERE [DeviceId] = 0");
        migrationBuilder.Sql("DELETE FROM [DeviceInformation] WHERE [DeviceId] = 0");

        migrationBuilder.DropForeignKey(
            name: "FK_Devices_DeviceInformation_DeviceInformationId",
            table: "Devices");

        migrationBuilder.DropForeignKey(
            name: "FK_Devices_DeviceSecurities_DeviceSecurityId",
            table: "Devices");

        migrationBuilder.DropIndex(
            name: "IX_Devices_DeviceInformationId",
            table: "Devices");

        migrationBuilder.DropIndex(
            name: "IX_Devices_DeviceSecurityId",
            table: "Devices");

        migrationBuilder.DropColumn(
            name: "DeviceInformationId",
            table: "Devices");

        migrationBuilder.DropColumn(
            name: "DeviceSecurityId",
            table: "Devices");

        migrationBuilder.CreateIndex(
            name: "IX_DeviceSecurities_DeviceId",
            table: "DeviceSecurities",
            column: "DeviceId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_DeviceInformation_DeviceId",
            table: "DeviceInformation",
            column: "DeviceId",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_DeviceInformation_Devices_DeviceId",
            table: "DeviceInformation",
            column: "DeviceId",
            principalTable: "Devices",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_DeviceSecurities_Devices_DeviceId",
            table: "DeviceSecurities",
            column: "DeviceId",
            principalTable: "Devices",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_DeviceInformation_Devices_DeviceId",
            table: "DeviceInformation");

        migrationBuilder.DropForeignKey(
            name: "FK_DeviceSecurities_Devices_DeviceId",
            table: "DeviceSecurities");

        migrationBuilder.AddColumn<int>(
            name: "DeviceInformationId",
            table: "Devices",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "DeviceSecurityId",
            table: "Devices",
            type: "int",
            nullable: true);

        migrationBuilder.Sql("UPDATE d SET d.[DeviceInformationId] = i.[Id] FROM [Devices] d JOIN [DeviceInformation] i ON i.[DeviceId] = d.[Id]");
        migrationBuilder.Sql("UPDATE d SET d.[DeviceSecurityId] = s.[Id] FROM [Devices] d JOIN [DeviceSecurities] s ON s.[DeviceId] = d.[Id]");

        migrationBuilder.AlterColumn<int>(
            name: "DeviceInformationId",
            table: "Devices",
            type: "int",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);

        migrationBuilder.AlterColumn<int>(
            name: "DeviceSecurityId",
            table: "Devices",
            type: "int",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);

        migrationBuilder.DropIndex(
            name: "IX_DeviceSecurities_DeviceId",
            table: "DeviceSecurities");

        migrationBuilder.DropIndex(
            name: "IX_DeviceInformation_DeviceId",
            table: "DeviceInformation");

        migrationBuilder.DropColumn(
            name: "DeviceId",
            table: "DeviceSecurities");

        migrationBuilder.DropColumn(
            name: "DeviceId",
            table: "DeviceInformation");

        migrationBuilder.CreateIndex(
            name: "IX_Devices_DeviceInformationId",
            table: "Devices",
            column: "DeviceInformationId");

        migrationBuilder.CreateIndex(
            name: "IX_Devices_DeviceSecurityId",
            table: "Devices",
            column: "DeviceSecurityId");

        migrationBuilder.AddForeignKey(
            name: "FK_Devices_DeviceInformation_DeviceInformationId",
            table: "Devices",
            column: "DeviceInformationId",
            principalTable: "DeviceInformation",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Devices_DeviceSecurities_DeviceSecurityId",
            table: "Devices",
            column: "DeviceSecurityId",
            principalTable: "DeviceSecurities",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}

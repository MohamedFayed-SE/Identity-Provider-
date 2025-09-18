using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Identity.Provider.Core.Migrations
{
    /// <inheritdoc />
    public partial class HandlingVerfiationidentifierAndManageClientsRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Clients_ClientName",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Clients");

            migrationBuilder.AddColumn<bool>(
                name: "IsPhone",
                table: "Users",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsTempCredential",
                table: "Users",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ManageClients",
                table: "Roles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Clients",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Clients_ClientName_ClientId",
                table: "Clients",
                columns: new[] { "ClientName", "ClientId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Clients_ClientName_ClientId",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "IsPhone",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsTempCredential",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ManageClients",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Clients");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Clients",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Clients_ClientName",
                table: "Clients",
                column: "ClientName",
                unique: true);
        }
    }
}

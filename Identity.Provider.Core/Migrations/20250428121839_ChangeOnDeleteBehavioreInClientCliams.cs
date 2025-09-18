using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Identity.Provider.Core.Migrations
{
    /// <inheritdoc />
    public partial class ChangeOnDeleteBehavioreInClientCliams : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientClaims_Clients_ClientId",
                table: "ClientClaims");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientClaims_Clients_ClientId",
                table: "ClientClaims",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientClaims_Clients_ClientId",
                table: "ClientClaims");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientClaims_Clients_ClientId",
                table: "ClientClaims",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id");
        }
    }
}

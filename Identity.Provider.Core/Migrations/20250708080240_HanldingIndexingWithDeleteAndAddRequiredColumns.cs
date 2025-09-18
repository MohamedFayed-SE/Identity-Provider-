using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Identity.Provider.Core.Migrations
{
    /// <inheritdoc />
    public partial class HanldingIndexingWithDeleteAndAddRequiredColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApiScopeClaims_ApiScopes_ApiScopeId",
                table: "ApiScopeClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_PolicyActions_Policies_PolicyId",
                table: "PolicyActions");

            migrationBuilder.DropIndex(
                name: "IX_Roles_Name_ClientId",
                table: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_ClientId",
                table: "Notifications");

            migrationBuilder.AddColumn<bool>(
                name: "isSMSConent",
                table: "Notifications",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpireAt",
                table: "Clients",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Clients",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "OTPExpirationInMin",
                table: "Clients",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "VerifyIdentifers",
                table: "Clients",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name_ClientId",
                table: "Roles",
                columns: new[] { "Name", "ClientId" },
                unique: true,
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_ClientId_NotificationType_isSMSConent",
                table: "Notifications",
                columns: new[] { "ClientId", "NotificationType", "isSMSConent" },
                unique: true,
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_ApiScopeClaims_ApiScopes_ApiScopeId",
                table: "ApiScopeClaims",
                column: "ApiScopeId",
                principalTable: "ApiScopes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PolicyActions_Policies_PolicyId",
                table: "PolicyActions",
                column: "PolicyId",
                principalTable: "Policies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApiScopeClaims_ApiScopes_ApiScopeId",
                table: "ApiScopeClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_PolicyActions_Policies_PolicyId",
                table: "PolicyActions");

            migrationBuilder.DropIndex(
                name: "IX_Roles_Name_ClientId",
                table: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_ClientId_NotificationType_isSMSConent",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "isSMSConent",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "ExpireAt",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "OTPExpirationInMin",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "VerifyIdentifers",
                table: "Clients");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name_ClientId",
                table: "Roles",
                columns: new[] { "Name", "ClientId" },
                unique: true,
                filter: "[ClientId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_ClientId",
                table: "Notifications",
                column: "ClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApiScopeClaims_ApiScopes_ApiScopeId",
                table: "ApiScopeClaims",
                column: "ApiScopeId",
                principalTable: "ApiScopes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PolicyActions_Policies_PolicyId",
                table: "PolicyActions",
                column: "PolicyId",
                principalTable: "Policies",
                principalColumn: "Id");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Identity.Provider.Core.Migrations
{
    /// <inheritdoc />
    public partial class removedefaultAspIndexing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                 name: "UserNameIndex",
                 table: "Users");


            migrationBuilder.DropIndex(
                name: "RoleNameIndex",
                table: "Roles");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
              name: "UserNameIndex",
              table: "Users",
              column: "UserName",
              unique: true);

            migrationBuilder.CreateIndex(
           name: "RoleNameIndex",
           table: "Roles",
           column: "Name",
           unique: true);

        }
    }
}

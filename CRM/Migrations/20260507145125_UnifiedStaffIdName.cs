using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM.Migrations
{
    /// <inheritdoc />
    public partial class UnifiedStaffIdName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_AspNetUsers_SupportStaffId",
                table: "Customers");

            migrationBuilder.RenameColumn(
                name: "SupportStaffId",
                table: "Customers",
                newName: "StaffId");

            migrationBuilder.RenameIndex(
                name: "IX_Customers_SupportStaffId",
                table: "Customers",
                newName: "IX_Customers_StaffId");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_AspNetUsers_StaffId",
                table: "Customers",
                column: "StaffId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_AspNetUsers_StaffId",
                table: "Customers");

            migrationBuilder.RenameColumn(
                name: "StaffId",
                table: "Customers",
                newName: "SupportStaffId");

            migrationBuilder.RenameIndex(
                name: "IX_Customers_StaffId",
                table: "Customers",
                newName: "IX_Customers_SupportStaffId");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_AspNetUsers_SupportStaffId",
                table: "Customers",
                column: "SupportStaffId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}

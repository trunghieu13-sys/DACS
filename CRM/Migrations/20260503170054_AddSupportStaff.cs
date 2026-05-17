using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM.Migrations
{
    /// <inheritdoc />
    public partial class AddSupportStaff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SupportStaffId",
                table: "Customers",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_SupportStaffId",
                table: "Customers",
                column: "SupportStaffId");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_AspNetUsers_SupportStaffId",
                table: "Customers",
                column: "SupportStaffId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_AspNetUsers_SupportStaffId",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_Customers_SupportStaffId",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "SupportStaffId",
                table: "Customers");
        }
    }
}

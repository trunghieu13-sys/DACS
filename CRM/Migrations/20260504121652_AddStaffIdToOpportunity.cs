using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM.Migrations
{
    /// <inheritdoc />
    public partial class AddStaffIdToOpportunity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StaffId",
                table: "Opportunities",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Opportunities_StaffId",
                table: "Opportunities",
                column: "StaffId");

            migrationBuilder.AddForeignKey(
                name: "FK_Opportunities_AspNetUsers_StaffId",
                table: "Opportunities",
                column: "StaffId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Opportunities_AspNetUsers_StaffId",
                table: "Opportunities");

            migrationBuilder.DropIndex(
                name: "IX_Opportunities_StaffId",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "StaffId",
                table: "Opportunities");
        }
    }
}

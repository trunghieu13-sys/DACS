using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM.Migrations
{
    /// <inheritdoc />
    public partial class FixStageIdNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Opportunities");

            migrationBuilder.AddColumn<int>(
                name: "StageId",
                table: "Opportunities",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "OpportunityStages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpportunityStages", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Opportunities_StageId",
                table: "Opportunities",
                column: "StageId");

            migrationBuilder.AddForeignKey(
                name: "FK_Opportunities_OpportunityStages_StageId",
                table: "Opportunities",
                column: "StageId",
                principalTable: "OpportunityStages",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Opportunities_OpportunityStages_StageId",
                table: "Opportunities");

            migrationBuilder.DropTable(
                name: "OpportunityStages");

            migrationBuilder.DropIndex(
                name: "IX_Opportunities_StageId",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "StageId",
                table: "Opportunities");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Opportunities",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CompanyDashboardAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyStats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Views",
                table: "Jobs",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CompanyUserId",
                table: "DailyStats",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_DailyStats_CompanyUserId",
                table: "DailyStats",
                column: "CompanyUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_DailyStats_CompanyUsers_CompanyUserId",
                table: "DailyStats",
                column: "CompanyUserId",
                principalTable: "CompanyUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DailyStats_CompanyUsers_CompanyUserId",
                table: "DailyStats");

            migrationBuilder.DropIndex(
                name: "IX_DailyStats_CompanyUserId",
                table: "DailyStats");

            migrationBuilder.DropColumn(
                name: "Views",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "CompanyUserId",
                table: "DailyStats");
        }
    }
}

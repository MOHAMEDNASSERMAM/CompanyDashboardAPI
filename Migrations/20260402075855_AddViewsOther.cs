using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CompanyDashboardAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddViewsOther : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ViewsOther",
                table: "DailyStats",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ViewsOther",
                table: "DailyStats");
        }
    }
}

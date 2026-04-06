using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CompanyDashboardAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddApplicationStatusToApplicant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Applicants",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Applicants");
        }
    }
}

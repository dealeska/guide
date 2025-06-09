using Microsoft.EntityFrameworkCore.Migrations;

namespace guide.DAL.Migrations
{
    public partial class isAuthorMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "isAuthor",
                table: "CourseUser",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isAuthor",
                table: "CourseUser");
        }
    }
}

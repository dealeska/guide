using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace guide.DAL.Migrations
{
    public partial class dateAndm2mUsersCourseStepsMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCompleted",
                table: "CourseSteps");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateCreation",
                table: "Reviews",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<string>(
                name: "Header",
                table: "CourseSteps",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldMaxLength: 20)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateCreation",
                table: "Courses",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "CourseStepUser",
                columns: table => new
                {
                    CompletedById = table.Column<long>(type: "bigint", nullable: false),
                    CompletedStepsId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseStepUser", x => new { x.CompletedById, x.CompletedStepsId });
                    table.ForeignKey(
                        name: "FK_CourseStepUser_CourseSteps_CompletedStepsId",
                        column: x => x.CompletedStepsId,
                        principalTable: "CourseSteps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CourseStepUser_Users_CompletedById",
                        column: x => x.CompletedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_CourseStepUser_CompletedStepsId",
                table: "CourseStepUser",
                column: "CompletedStepsId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CourseStepUser");

            migrationBuilder.DropColumn(
                name: "DateCreation",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "DateCreation",
                table: "Courses");

            migrationBuilder.AlterColumn<string>(
                name: "Header",
                table: "CourseSteps",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "IsCompleted",
                table: "CourseSteps",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }
    }
}

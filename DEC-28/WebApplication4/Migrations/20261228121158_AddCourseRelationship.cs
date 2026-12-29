using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication6.Migrations;

/// <inheritdoc />
public partial class _20261228121158_AddCourseRelationship : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Course",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "Marks",
            table: "Students");

        migrationBuilder.AddColumn<int>(
            name: "CourseId",
            table: "Students",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "PhoneNumber",
            table: "Students",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateTable(
            name: "Courses",
            columns: table => new
            {
                ID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Courses", x => x.ID);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Students_CourseId",
            table: "Students",
            column: "CourseId");

        migrationBuilder.AddForeignKey(
            name: "FK_Students_Courses_CourseId",
            table: "Students",
            column: "CourseId",
            principalTable: "Courses",
            principalColumn: "ID");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Students_Courses_CourseId",
            table: "Students");

        migrationBuilder.DropTable(
            name: "Courses");

        migrationBuilder.DropIndex(
            name: "IX_Students_CourseId",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "CourseId",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "PhoneNumber",
            table: "Students");

        migrationBuilder.AddColumn<string>(
            name: "Course",
            table: "Students",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<double>(
            name: "Marks",
            table: "Students",
            type: "float",
            nullable: false,
            defaultValue: 0.0);
    }
}

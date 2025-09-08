using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentCourseEfCore.Migrations
{
    /// <inheritdoc />
    public partial class Seedmigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            {
                migrationBuilder.InsertData(
                    table: "Students",
                    columns: new[] { "Id", "Name" },
                    values: new object[] { 3, "Charlie" });

                migrationBuilder.InsertData(
                    table: "CourseStudent",
                    columns: new[] { "CoursesId", "StudentsId" },
                    values: new object[,]
                    {
                        { 1, 3 },
                       { 2, 3 }
                    });
            }
        }



       

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}

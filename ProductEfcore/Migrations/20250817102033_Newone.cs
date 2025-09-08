using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductEfcore.Migrations
{
    /// <inheritdoc />
    public partial class Newone : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "Name", "Price" },
                values: new object[] { 1, "Electronics", "Laptop", 55000m });
        }
    }
}

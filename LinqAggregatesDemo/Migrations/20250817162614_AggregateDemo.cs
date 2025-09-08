using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LinqAggregatesDemo.Migrations
{
    /// <inheritdoc />
    public partial class AggregateDemo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CustomerName = table.Column<string>(type: "TEXT", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "CreatedOn", "CustomerName", "TotalAmount" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "John", 1000m },
                    { 2, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "John", 1500m },
                    { 3, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "John", 1500m },
                    { 4, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mary", 1500m },
                    { 5, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mary", 2000m },
                    { 6, new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Alex", 700m },
                    { 7, new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bob", 800m },
                    { 8, new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Carol", 1200m },
                    { 9, new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dave", 1800m },
                    { 10, new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Eve", 2000m },
                    { 11, new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Frank", 1400m },
                    { 12, new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Gina", 2006m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Orders");
        }
    }
}

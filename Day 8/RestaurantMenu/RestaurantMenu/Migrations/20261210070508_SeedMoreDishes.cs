using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RestaurantMenu.Migrations
{
    /// <inheritdoc />
    public partial class SeedMoreDishes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Dishes",
                columns: new[] { "Id", "AddedDate", "CookingTime", "DishCategoryId", "IsAvailable", "Name", "Price", "Weight" },
                values: new object[,]
                {
                    { 11, new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, 1, true, "Крем-суп грибний з грінками", 140.00m, 300 },
                    { 12, new DateTime(2025, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 25, 2, true, "Деруни зі сметаною та шкварками", 150.00m, 320 },
                    { 13, new DateTime(2025, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, 2, false, "Банош з бринзою та грибами", 175.00m, 350 },
                    { 14, new DateTime(2025, 7, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 3, true, "Салат Олів'є з яловичиною", 160.00m, 270 },
                    { 15, new DateTime(2025, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, 4, true, "Сирники зі сметаною та ягодами", 135.00m, 240 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 15);
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RestaurantMenu.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DishCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DishCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Dishes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Weight = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CookingTime = table.Column<int>(type: "int", nullable: false),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    DishCategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dishes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dishes_DishCategories_DishCategoryId",
                        column: x => x.DishCategoryId,
                        principalTable: "DishCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "DishCategories",
                columns: new[] { "Id", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Перші страви", 1 },
                    { 2, "Гарячі страви", 2 },
                    { 3, "Салати", 3 },
                    { 4, "Десерти та напої", 4 }
                });

            migrationBuilder.InsertData(
                table: "Dishes",
                columns: new[] { "Id", "AddedDate", "CookingTime", "DishCategoryId", "IsAvailable", "Name", "Price", "Weight" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, 1, true, "Борщ український з пампушками", 145.00m, 350 },
                    { 2, new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 35, 1, true, "Бограч закарпатський гострий", 185.00m, 400 },
                    { 3, new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 25, 1, true, "Солянка м'ясна збірна", 165.00m, 350 },
                    { 4, new DateTime(2025, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 55, 2, true, "Рулька свиняча запечена у меду", 380.50m, 650 },
                    { 5, new DateTime(2025, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 45, 2, true, "Качка по-пекінськи з яблуками", 420.00m, 500 },
                    { 6, new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 35, 2, false, "Стейк Рібай на вугіллі", 490.00m, 320 },
                    { 7, new DateTime(2025, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 3, true, "Салат «Цезар» з куркою гриль", 195.00m, 260 },
                    { 8, new DateTime(2025, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 3, true, "Салат Грецький з сиром Фета", 155.00m, 250 },
                    { 9, new DateTime(2025, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, 4, true, "Вареники з вишнею та сметаною", 130.00m, 280 },
                    { 10, new DateTime(2025, 6, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 4, true, "Узвар із сухофруктів домашній", 55.00m, 250 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dishes_DishCategoryId",
                table: "Dishes",
                column: "DishCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Dishes_Name",
                table: "Dishes",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Dishes");

            migrationBuilder.DropTable(
                name: "DishCategories");
        }
    }
}

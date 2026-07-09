using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodManager.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddDishTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Dishes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    ImageId = table.Column<int>(type: "INTEGER", nullable: true),
                    IsOrderable = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsCookable = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dishes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DishAllergens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FoodId = table.Column<int>(type: "INTEGER", nullable: false),
                    Milk = table.Column<bool>(type: "INTEGER", nullable: false),
                    Eggs = table.Column<bool>(type: "INTEGER", nullable: false),
                    Peanuts = table.Column<bool>(type: "INTEGER", nullable: false),
                    TreeNuts = table.Column<bool>(type: "INTEGER", nullable: false),
                    Soy = table.Column<bool>(type: "INTEGER", nullable: false),
                    Wheat = table.Column<bool>(type: "INTEGER", nullable: false),
                    Gluten = table.Column<bool>(type: "INTEGER", nullable: false),
                    Fish = table.Column<bool>(type: "INTEGER", nullable: false),
                    Shellfish = table.Column<bool>(type: "INTEGER", nullable: false),
                    Sesame = table.Column<bool>(type: "INTEGER", nullable: false),
                    Mustard = table.Column<bool>(type: "INTEGER", nullable: false),
                    Celery = table.Column<bool>(type: "INTEGER", nullable: false),
                    Lupin = table.Column<bool>(type: "INTEGER", nullable: false),
                    Molluscs = table.Column<bool>(type: "INTEGER", nullable: false),
                    Sulfites = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DishAllergens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DishAllergens_Dishes_FoodId",
                        column: x => x.FoodId,
                        principalTable: "Dishes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DishDietaryRestrictions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FoodId = table.Column<int>(type: "INTEGER", nullable: false),
                    Vegetarian = table.Column<bool>(type: "INTEGER", nullable: false),
                    Vegan = table.Column<bool>(type: "INTEGER", nullable: false),
                    Pescatarian = table.Column<bool>(type: "INTEGER", nullable: false),
                    Halal = table.Column<bool>(type: "INTEGER", nullable: false),
                    Kosher = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DishDietaryRestrictions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DishDietaryRestrictions_Dishes_FoodId",
                        column: x => x.FoodId,
                        principalTable: "Dishes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DishIntolerances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FoodId = table.Column<int>(type: "INTEGER", nullable: false),
                    Lactose = table.Column<bool>(type: "INTEGER", nullable: false),
                    Gluten = table.Column<bool>(type: "INTEGER", nullable: false),
                    Fructose = table.Column<bool>(type: "INTEGER", nullable: false),
                    Histamine = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DishIntolerances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DishIntolerances_Dishes_FoodId",
                        column: x => x.FoodId,
                        principalTable: "Dishes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DishFeatures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FoodId = table.Column<int>(type: "INTEGER", nullable: false),
                    Spicy = table.Column<bool>(type: "INTEGER", nullable: false),
                    VerySpicy = table.Column<bool>(type: "INTEGER", nullable: false),
                    LowCarb = table.Column<bool>(type: "INTEGER", nullable: false),
                    HighProtein = table.Column<bool>(type: "INTEGER", nullable: false),
                    LowFat = table.Column<bool>(type: "INTEGER", nullable: false),
                    LowCalorie = table.Column<bool>(type: "INTEGER", nullable: false),
                    HighFiber = table.Column<bool>(type: "INTEGER", nullable: false),
                    HighSugar = table.Column<bool>(type: "INTEGER", nullable: false),
                    HighSodium = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DishFeatures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DishFeatures_Dishes_FoodId",
                        column: x => x.FoodId,
                        principalTable: "Dishes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DishDiets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FoodId = table.Column<int>(type: "INTEGER", nullable: false),
                    Keto = table.Column<bool>(type: "INTEGER", nullable: false),
                    Paleo = table.Column<bool>(type: "INTEGER", nullable: false),
                    Mediterranean = table.Column<bool>(type: "INTEGER", nullable: false),
                    DiabeticFriendly = table.Column<bool>(type: "INTEGER", nullable: false),
                    LowGi = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DishDiets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DishDiets_Dishes_FoodId",
                        column: x => x.FoodId,
                        principalTable: "Dishes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DishAllergens_FoodId",
                table: "DishAllergens",
                column: "FoodId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DishDietaryRestrictions_FoodId",
                table: "DishDietaryRestrictions",
                column: "FoodId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DishDiets_FoodId",
                table: "DishDiets",
                column: "FoodId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DishFeatures_FoodId",
                table: "DishFeatures",
                column: "FoodId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DishIntolerances_FoodId",
                table: "DishIntolerances",
                column: "FoodId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DishAllergens");

            migrationBuilder.DropTable(
                name: "DishDietaryRestrictions");

            migrationBuilder.DropTable(
                name: "DishDiets");

            migrationBuilder.DropTable(
                name: "DishFeatures");

            migrationBuilder.DropTable(
                name: "DishIntolerances");

            migrationBuilder.DropTable(
                name: "Dishes");
        }
    }
}

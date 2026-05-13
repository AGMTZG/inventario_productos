using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class CrearTablaInventario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Inventarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    StoreId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    MinStock = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inventarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Inventarios_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Inventarios_Tiendas_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Tiendas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Inventarios_ProductId",
                table: "Inventarios",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Inventarios_StoreId",
                table: "Inventarios",
                column: "StoreId");

            migrationBuilder.InsertData(
                table: "Inventarios",
                columns: new[] { "ProductId", "StoreId", "Quantity", "MinStock" },
                values: new object[,]
                {
                    {1, 1, 50, 10},
                    {2, 2, 30, 5},
                    {3, 3, 100, 20},
                    {4, 4, 200, 50},
                    {5, 5, 60, 15},
                    {6, 6, 80, 30},
                    {7, 7, 120, 40},
                    {8, 8, 150, 25},
                    {9, 9, 170, 35},
                    {10, 10, 90, 10},
                    {11, 11, 45, 8},
                    {12, 12, 60, 12},
                    {13, 13, 95, 20},
                    {14, 14, 110, 30},
                    {15, 15, 130, 25}
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Inventarios");
        }
    }
}

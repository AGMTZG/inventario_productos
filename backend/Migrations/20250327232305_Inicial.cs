using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sku = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Name", "Description", "Category", "Price", "Sku" },
                values: new object[,]
                {
                    { "Producto 1", "Descripción del Producto 1", "Categoría A", "100.50", "SKU001" },
                    { "Producto 2", "Descripción del Producto 2", "Categoría B", "200.75", "SKU002" },
                    { "Producto 3", "Descripción del Producto 3", "Categoría A", "150.30", "SKU003" },
                    { "Producto 4", "Descripción del Producto 4", "Categoría C", "120.99", "SKU004" },
                    { "Producto 5", "Descripción del Producto 5", "Categoría B", "250.00", "SKU005" },
                    { "Producto 6", "Descripción del Producto 6", "Categoría C", "180.60", "SKU006" },
                    { "Producto 7", "Descripción del Producto 7", "Categoría A", "90.00", "SKU007" },
                    { "Producto 8", "Descripción del Producto 8", "Categoría B", "300.45", "SKU008" },
                    { "Producto 9", "Descripción del Producto 9", "Categoría A", "130.00", "SKU009" },
                    { "Producto 10", "Descripción del Producto 10", "Categoría C", "220.10", "SKU010" },
                    { "Producto 11", "Descripción del Producto 11", "Categoría B", "110.25", "SKU011" },
                    { "Producto 12", "Descripción del Producto 12", "Categoría A", "140.80", "SKU012" },
                    { "Producto 13", "Descripción del Producto 13", "Categoría C", "175.50", "SKU013" },
                    { "Producto 14", "Descripción del Producto 14", "Categoría B", "210.00", "SKU014" },
                    { "Producto 15", "Descripción del Producto 15", "Categoría A", "130.45", "SKU015" },
                    { "Producto 16", "Descripción del Producto 16", "Categoría C", "190.80", "SKU016" },
                    { "Producto 17", "Descripción del Producto 17", "Categoría B", "260.10", "SKU017" },
                    { "Producto 18", "Descripción del Producto 18", "Categoría A", "200.00", "SKU018" },
                    { "Producto 19", "Descripción del Producto 19", "Categoría C", "180.00", "SKU019" },
                    { "Producto 20", "Descripción del Producto 20", "Categoría B", "300.30", "SKU020" }
                 }
            );

            migrationBuilder.CreateTable(
                name: "Tiendas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tiendas", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Tiendas",
                columns: new[] { 
                    "Id", "Name", "Location"
                },
                values: new object[,]
                {
                    {1, "Tienda 1", "Location 1"},
                    {2, "Tienda 2", "Location 2"},
                    {3, "Tienda 3", "Location 3"},
                    {4, "Tienda 4", "Location 4"},
                    {5, "Tienda 5", "Location 5"},
                    {6, "Tienda 6", "Location 6"},
                    {7, "Tienda 7", "Location 7"},
                    {8, "Tienda 8", "Location 8"},
                    {9, "Tienda 9", "Location 9"},
                    {10, "Tienda 10", "Location 10"},
                    {11, "Tienda 11", "Location 11"},
                    {12, "Tienda 12", "Location 12"},
                    {13, "Tienda 13", "Location 13"},
                    {14, "Tienda 14", "Location 14"},
                    {15, "Tienda 15", "Location 15"}
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Tiendas");
        }
    }
}

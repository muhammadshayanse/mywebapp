using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mywebapp.Migrations;

/// <inheritdoc />
public partial class _20261218074728_Products : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                ProductId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ProductName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ProductDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ProductPrice = table.Column<double>(type: "float", nullable: false),
                ProductVariation = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.ProductId);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Products");
    }
}

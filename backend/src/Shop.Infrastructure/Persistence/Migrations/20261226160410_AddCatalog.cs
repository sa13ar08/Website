using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shop.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "catalog");

            migrationBuilder.CreateTable(
                name: "Categories",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentCategoryId = table.Column<long>(type: "bigint", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Categories_Categories_ParentCategoryId",
                        column: x => x.ParentCategoryId,
                        principalSchema: "catalog",
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FabricPriceGroups",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FabricPriceGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GarmentTypes",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RequiredFabricMeters = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GarmentTypes", x => x.Id);
                    table.CheckConstraint("CK_GarmentTypes_RequiredFabricMeters", "[RequiredFabricMeters] > 0");
                });

            migrationBuilder.CreateTable(
                name: "Materials",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Materials", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Fabrics",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FabricPriceGroupId = table.Column<long>(type: "bigint", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Color = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Pattern = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    WeightGsm = table.Column<int>(type: "int", nullable: false),
                    StockMeters = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fabrics", x => x.Id);
                    table.CheckConstraint("CK_Fabrics_StockMeters", "[StockMeters] >= 0");
                    table.CheckConstraint("CK_Fabrics_WeightGsm", "[WeightGsm] > 0");
                    table.ForeignKey(
                        name: "FK_Fabrics_FabricPriceGroups_FabricPriceGroupId",
                        column: x => x.FabricPriceGroupId,
                        principalSchema: "catalog",
                        principalTable: "FabricPriceGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GarmentFabricPrices",
                schema: "catalog",
                columns: table => new
                {
                    GarmentTypeId = table.Column<long>(type: "bigint", nullable: false),
                    FabricPriceGroupId = table.Column<long>(type: "bigint", nullable: false),
                    Surcharge = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GarmentFabricPrices", x => new { x.GarmentTypeId, x.FabricPriceGroupId });
                    table.CheckConstraint("CK_GarmentFabricPrices_Surcharge", "[Surcharge] >= 0");
                    table.ForeignKey(
                        name: "FK_GarmentFabricPrices_FabricPriceGroups_FabricPriceGroupId",
                        column: x => x.FabricPriceGroupId,
                        principalSchema: "catalog",
                        principalTable: "FabricPriceGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GarmentFabricPrices_GarmentTypes_GarmentTypeId",
                        column: x => x.GarmentTypeId,
                        principalSchema: "catalog",
                        principalTable: "GarmentTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryId = table.Column<long>(type: "bigint", nullable: false),
                    GarmentTypeId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    BasePrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.CheckConstraint("CK_Products_BasePrice", "[BasePrice] >= 0");
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "catalog",
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_GarmentTypes_GarmentTypeId",
                        column: x => x.GarmentTypeId,
                        principalSchema: "catalog",
                        principalTable: "GarmentTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FabricMaterials",
                schema: "catalog",
                columns: table => new
                {
                    FabricId = table.Column<long>(type: "bigint", nullable: false),
                    MaterialId = table.Column<long>(type: "bigint", nullable: false),
                    Percentage = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FabricMaterials", x => new { x.FabricId, x.MaterialId });
                    table.CheckConstraint("CK_FabricMaterials_Percentage", "[Percentage] BETWEEN 1 AND 100");
                    table.ForeignKey(
                        name: "FK_FabricMaterials_Fabrics_FabricId",
                        column: x => x.FabricId,
                        principalSchema: "catalog",
                        principalTable: "Fabrics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FabricMaterials_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalSchema: "catalog",
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductFabrics",
                schema: "catalog",
                columns: table => new
                {
                    ProductId = table.Column<long>(type: "bigint", nullable: false),
                    FabricId = table.Column<long>(type: "bigint", nullable: false),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductFabrics", x => new { x.ProductId, x.FabricId });
                    table.ForeignKey(
                        name: "FK_ProductFabrics_Fabrics_FabricId",
                        column: x => x.FabricId,
                        principalSchema: "catalog",
                        principalTable: "Fabrics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductFabrics_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "catalog",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_ParentCategoryId",
                schema: "catalog",
                table: "Categories",
                column: "ParentCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Slug",
                schema: "catalog",
                table: "Categories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FabricMaterials_MaterialId",
                schema: "catalog",
                table: "FabricMaterials",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_FabricPriceGroups_Code",
                schema: "catalog",
                table: "FabricPriceGroups",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Fabrics_Code",
                schema: "catalog",
                table: "Fabrics",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Fabrics_FabricPriceGroupId",
                schema: "catalog",
                table: "Fabrics",
                column: "FabricPriceGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_GarmentFabricPrices_FabricPriceGroupId",
                schema: "catalog",
                table: "GarmentFabricPrices",
                column: "FabricPriceGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_GarmentTypes_Code",
                schema: "catalog",
                table: "GarmentTypes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Materials_Name",
                schema: "catalog",
                table: "Materials",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductFabrics_FabricId",
                schema: "catalog",
                table: "ProductFabrics",
                column: "FabricId");

            migrationBuilder.CreateIndex(
                name: "UX_ProductFabrics_ProductId_Default",
                schema: "catalog",
                table: "ProductFabrics",
                column: "ProductId",
                unique: true,
                filter: "[IsDefault] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId_IsActive",
                schema: "catalog",
                table: "Products",
                columns: new[] { "CategoryId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Products_GarmentTypeId",
                schema: "catalog",
                table: "Products",
                column: "GarmentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Slug",
                schema: "catalog",
                table: "Products",
                column: "Slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FabricMaterials",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "GarmentFabricPrices",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "ProductFabrics",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "Materials",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "Fabrics",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "Products",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "FabricPriceGroups",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "Categories",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "GarmentTypes",
                schema: "catalog");
        }
    }
}

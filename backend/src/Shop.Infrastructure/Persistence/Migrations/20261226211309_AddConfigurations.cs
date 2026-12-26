using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shop.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddConfigurations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Configurations",
                schema: "configurator",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PublicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: true),
                    GuestTokenHash = table.Column<string>(type: "char(64)", unicode: false, fixedLength: true, maxLength: 64, nullable: true),
                    ProductId = table.Column<long>(type: "bigint", nullable: false),
                    FabricId = table.Column<long>(type: "bigint", nullable: true),
                    EstimatedPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Configurations", x => x.Id);
                    table.CheckConstraint("CK_Configurations_Owner", "([UserId] IS NOT NULL AND [GuestTokenHash] IS NULL) OR ([UserId] IS NULL AND [GuestTokenHash] IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_Configurations_Fabrics_FabricId",
                        column: x => x.FabricId,
                        principalSchema: "catalog",
                        principalTable: "Fabrics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Configurations_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "catalog",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Configurations_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConfigurationMeasurements",
                schema: "configurator",
                columns: table => new
                {
                    ConfigurationId = table.Column<long>(type: "bigint", nullable: false),
                    MeasurementDefinitionId = table.Column<long>(type: "bigint", nullable: false),
                    ValueCm = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfigurationMeasurements", x => new { x.ConfigurationId, x.MeasurementDefinitionId });
                    table.CheckConstraint("CK_ConfigurationMeasurements_ValueCm", "[ValueCm] > 0");
                    table.ForeignKey(
                        name: "FK_ConfigurationMeasurements_Configurations_ConfigurationId",
                        column: x => x.ConfigurationId,
                        principalSchema: "configurator",
                        principalTable: "Configurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConfigurationMeasurements_MeasurementDefinitions_MeasurementDefinitionId",
                        column: x => x.MeasurementDefinitionId,
                        principalSchema: "configurator",
                        principalTable: "MeasurementDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConfigurationSelections",
                schema: "configurator",
                columns: table => new
                {
                    ConfigurationId = table.Column<long>(type: "bigint", nullable: false),
                    OptionGroupId = table.Column<long>(type: "bigint", nullable: false),
                    OptionValueId = table.Column<long>(type: "bigint", nullable: true),
                    TextValue = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfigurationSelections", x => new { x.ConfigurationId, x.OptionGroupId });
                    table.CheckConstraint("CK_ConfigurationSelections_Answer", "([OptionValueId] IS NOT NULL AND [TextValue] IS NULL) OR ([OptionValueId] IS NULL AND [TextValue] IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_ConfigurationSelections_Configurations_ConfigurationId",
                        column: x => x.ConfigurationId,
                        principalSchema: "configurator",
                        principalTable: "Configurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConfigurationSelections_OptionGroups_OptionGroupId",
                        column: x => x.OptionGroupId,
                        principalSchema: "configurator",
                        principalTable: "OptionGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConfigurationSelections_OptionValues_OptionValueId",
                        column: x => x.OptionValueId,
                        principalSchema: "configurator",
                        principalTable: "OptionValues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConfigurationMeasurements_MeasurementDefinitionId",
                schema: "configurator",
                table: "ConfigurationMeasurements",
                column: "MeasurementDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_Configurations_FabricId",
                schema: "configurator",
                table: "Configurations",
                column: "FabricId");

            migrationBuilder.CreateIndex(
                name: "IX_Configurations_GuestTokenHash",
                schema: "configurator",
                table: "Configurations",
                column: "GuestTokenHash");

            migrationBuilder.CreateIndex(
                name: "IX_Configurations_ProductId",
                schema: "configurator",
                table: "Configurations",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Configurations_PublicId",
                schema: "configurator",
                table: "Configurations",
                column: "PublicId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Configurations_UserId",
                schema: "configurator",
                table: "Configurations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConfigurationSelections_OptionGroupId",
                schema: "configurator",
                table: "ConfigurationSelections",
                column: "OptionGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ConfigurationSelections_OptionValueId",
                schema: "configurator",
                table: "ConfigurationSelections",
                column: "OptionValueId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConfigurationMeasurements",
                schema: "configurator");

            migrationBuilder.DropTable(
                name: "ConfigurationSelections",
                schema: "configurator");

            migrationBuilder.DropTable(
                name: "Configurations",
                schema: "configurator");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shop.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddConfigurator : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "configurator");

            migrationBuilder.CreateTable(
                name: "ConfigurationTemplates",
                schema: "configurator",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GarmentTypeId = table.Column<long>(type: "bigint", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfigurationTemplates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConfigurationTemplates_GarmentTypes_GarmentTypeId",
                        column: x => x.GarmentTypeId,
                        principalSchema: "catalog",
                        principalTable: "GarmentTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MeasurementDefinitions",
                schema: "configurator",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Instruction = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeasurementDefinitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConfigurationSteps",
                schema: "configurator",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemplateId = table.Column<long>(type: "bigint", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfigurationSteps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConfigurationSteps_ConfigurationTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalSchema: "configurator",
                        principalTable: "ConfigurationTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TemplateMeasurements",
                schema: "configurator",
                columns: table => new
                {
                    TemplateId = table.Column<long>(type: "bigint", nullable: false),
                    MeasurementDefinitionId = table.Column<long>(type: "bigint", nullable: false),
                    MinCm = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: false),
                    MaxCm = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TemplateMeasurements", x => new { x.TemplateId, x.MeasurementDefinitionId });
                    table.CheckConstraint("CK_TemplateMeasurements_Range", "[MinCm] > 0 AND [MinCm] < [MaxCm]");
                    table.ForeignKey(
                        name: "FK_TemplateMeasurements_ConfigurationTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalSchema: "configurator",
                        principalTable: "ConfigurationTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TemplateMeasurements_MeasurementDefinitions_MeasurementDefinitionId",
                        column: x => x.MeasurementDefinitionId,
                        principalSchema: "configurator",
                        principalTable: "MeasurementDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OptionGroups",
                schema: "configurator",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StepId = table.Column<long>(type: "bigint", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Hint = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Input = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    TextSurcharge = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TextMaxLength = table.Column<int>(type: "int", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptionGroups", x => x.Id);
                    table.CheckConstraint("CK_OptionGroups_TextMaxLength", "([Input] = N'Text' AND [TextMaxLength] > 0) OR ([Input] = N'Choice' AND [TextMaxLength] IS NULL)");
                    table.CheckConstraint("CK_OptionGroups_TextSurcharge", "[TextSurcharge] >= 0");
                    table.ForeignKey(
                        name: "FK_OptionGroups_ConfigurationSteps_StepId",
                        column: x => x.StepId,
                        principalSchema: "configurator",
                        principalTable: "ConfigurationSteps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OptionValues",
                schema: "configurator",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupId = table.Column<long>(type: "bigint", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Surcharge = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptionValues", x => x.Id);
                    table.CheckConstraint("CK_OptionValues_Surcharge", "[Surcharge] >= 0");
                    table.ForeignKey(
                        name: "FK_OptionValues_OptionGroups_GroupId",
                        column: x => x.GroupId,
                        principalSchema: "configurator",
                        principalTable: "OptionGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OptionExclusions",
                schema: "configurator",
                columns: table => new
                {
                    ValueId = table.Column<long>(type: "bigint", nullable: false),
                    OtherValueId = table.Column<long>(type: "bigint", nullable: false),
                    TemplateId = table.Column<long>(type: "bigint", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptionExclusions", x => new { x.ValueId, x.OtherValueId });
                    table.CheckConstraint("CK_OptionExclusions_Values", "[ValueId] <> [OtherValueId]");
                    table.ForeignKey(
                        name: "FK_OptionExclusions_ConfigurationTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalSchema: "configurator",
                        principalTable: "ConfigurationTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OptionExclusions_OptionValues_OtherValueId",
                        column: x => x.OtherValueId,
                        principalSchema: "configurator",
                        principalTable: "OptionValues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OptionExclusions_OptionValues_ValueId",
                        column: x => x.ValueId,
                        principalSchema: "configurator",
                        principalTable: "OptionValues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConfigurationSteps_TemplateId",
                schema: "configurator",
                table: "ConfigurationSteps",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_ConfigurationTemplates_GarmentTypeId_Version",
                schema: "configurator",
                table: "ConfigurationTemplates",
                columns: new[] { "GarmentTypeId", "Version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_ConfigurationTemplates_GarmentTypeId_Published",
                schema: "configurator",
                table: "ConfigurationTemplates",
                column: "GarmentTypeId",
                unique: true,
                filter: "[Status] = N'Published'");

            migrationBuilder.CreateIndex(
                name: "IX_MeasurementDefinitions_Code",
                schema: "configurator",
                table: "MeasurementDefinitions",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OptionExclusions_OtherValueId",
                schema: "configurator",
                table: "OptionExclusions",
                column: "OtherValueId");

            migrationBuilder.CreateIndex(
                name: "IX_OptionExclusions_TemplateId",
                schema: "configurator",
                table: "OptionExclusions",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_OptionGroups_StepId_Code",
                schema: "configurator",
                table: "OptionGroups",
                columns: new[] { "StepId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OptionValues_GroupId_Code",
                schema: "configurator",
                table: "OptionValues",
                columns: new[] { "GroupId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_OptionValues_GroupId_Default",
                schema: "configurator",
                table: "OptionValues",
                column: "GroupId",
                unique: true,
                filter: "[IsDefault] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_TemplateMeasurements_MeasurementDefinitionId",
                schema: "configurator",
                table: "TemplateMeasurements",
                column: "MeasurementDefinitionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OptionExclusions",
                schema: "configurator");

            migrationBuilder.DropTable(
                name: "TemplateMeasurements",
                schema: "configurator");

            migrationBuilder.DropTable(
                name: "OptionValues",
                schema: "configurator");

            migrationBuilder.DropTable(
                name: "MeasurementDefinitions",
                schema: "configurator");

            migrationBuilder.DropTable(
                name: "OptionGroups",
                schema: "configurator");

            migrationBuilder.DropTable(
                name: "ConfigurationSteps",
                schema: "configurator");

            migrationBuilder.DropTable(
                name: "ConfigurationTemplates",
                schema: "configurator");
        }
    }
}

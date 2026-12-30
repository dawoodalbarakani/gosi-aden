using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SocialInsurance.Platform.Infrastructure.Persistence;

namespace SocialInsurance.Platform.Infrastructure.Persistence.Migrations;

[DbContext(typeof(PlatformDbContext))]
[Migration("202612310001_OrganizationStructure")]
public sealed class OrganizationStructure : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "organization_unit",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                unit_type_code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                parent_id = table.Column<Guid>(type: "uuid", nullable: true),
                status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false, defaultValue: "active"),
                effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                effective_to = table.Column<DateOnly>(type: "date", nullable: true),
                version = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_organization_unit", x => x.id);
                table.CheckConstraint("ck_organization_unit_status", "status IN ('active','suspended','retired')");
                table.CheckConstraint("ck_organization_unit_effective_range", "effective_to IS NULL OR effective_to >= effective_from");
                table.ForeignKey(name: "fk_organization_unit_parent", column: x => x.parent_id, principalTable: "organization_unit", principalColumn: "id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ux_organization_unit_parent_code",
            table: "organization_unit",
            columns: new[] { "parent_id", "code" },
            unique: true,
            filter: "parent_id IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "ux_organization_unit_root_code",
            table: "organization_unit",
            column: "code",
            unique: true,
            filter: "parent_id IS NULL");

        migrationBuilder.CreateTable(
            name: "organization_unit_closure",
            columns: table => new
            {
                ancestor_id = table.Column<Guid>(type: "uuid", nullable: false),
                descendant_id = table.Column<Guid>(type: "uuid", nullable: false),
                depth = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_organization_unit_closure", x => new { x.ancestor_id, x.descendant_id });
                table.ForeignKey(name: "fk_org_unit_closure_ancestor", column: x => x.ancestor_id, principalTable: "organization_unit", principalColumn: "id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey(name: "fk_org_unit_closure_descendant", column: x => x.descendant_id, principalTable: "organization_unit", principalColumn: "id", onDelete: ReferentialAction.Restrict);
                table.CheckConstraint("ck_org_unit_closure_depth", "depth >= 0");
            });

        migrationBuilder.CreateIndex(
            name: "ix_organization_unit_closure_descendant",
            table: "organization_unit_closure",
            columns: new[] { "descendant_id", "ancestor_id" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "organization_unit_closure");
        migrationBuilder.DropTable(name: "organization_unit");
    }
}

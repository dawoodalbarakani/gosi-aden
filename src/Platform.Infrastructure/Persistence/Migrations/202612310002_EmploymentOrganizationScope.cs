using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SocialInsurance.Platform.Infrastructure.Persistence;

namespace SocialInsurance.Platform.Infrastructure.Persistence.Migrations;

[DbContext(typeof(PlatformDbContext))]
[Migration("202612310002_EmploymentOrganizationScope")]
public sealed class EmploymentOrganizationScope : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "organization_unit_id",
            table: "employment_relationship",
            type: "uuid",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "ix_employment_scope_review",
            table: "employment_relationship",
            columns: new[] { "organization_unit_id", "coverage_status", "created_at" });

        migrationBuilder.AddForeignKey(
            name: "fk_employment_organization_unit",
            table: "employment_relationship",
            column: "organization_unit_id",
            principalTable: "organization_unit",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(name: "fk_employment_organization_unit", table: "employment_relationship");
        migrationBuilder.DropIndex(name: "ix_employment_scope_review", table: "employment_relationship");
        migrationBuilder.DropColumn(name: "organization_unit_id", table: "employment_relationship");
    }
}

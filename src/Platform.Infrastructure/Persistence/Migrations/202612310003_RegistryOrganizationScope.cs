using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SocialInsurance.Platform.Infrastructure.Persistence;

namespace SocialInsurance.Platform.Infrastructure.Persistence.Migrations;

[DbContext(typeof(PlatformDbContext))]
[Migration("202612310003_RegistryOrganizationScope")]
public sealed class RegistryOrganizationScope : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "organization_unit_id", table: "employer", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(
            name: "organization_unit_id", table: "insured_person", type: "uuid", nullable: true);

        migrationBuilder.CreateIndex(
            name: "ix_employer_organization_unit", table: "employer", column: "organization_unit_id");
        migrationBuilder.CreateIndex(
            name: "ix_insured_person_organization_unit", table: "insured_person", column: "organization_unit_id");

        migrationBuilder.AddForeignKey(
            name: "fk_employer_organization_unit", table: "employer", column: "organization_unit_id",
            principalTable: "organization_unit", principalColumn: "id", onDelete: ReferentialAction.Restrict);
        migrationBuilder.AddForeignKey(
            name: "fk_insured_person_organization_unit", table: "insured_person", column: "organization_unit_id",
            principalTable: "organization_unit", principalColumn: "id", onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(name: "fk_employer_organization_unit", table: "employer");
        migrationBuilder.DropForeignKey(name: "fk_insured_person_organization_unit", table: "insured_person");
        migrationBuilder.DropIndex(name: "ix_employer_organization_unit", table: "employer");
        migrationBuilder.DropIndex(name: "ix_insured_person_organization_unit", table: "insured_person");
        migrationBuilder.DropColumn(name: "organization_unit_id", table: "employer");
        migrationBuilder.DropColumn(name: "organization_unit_id", table: "insured_person");
    }
}

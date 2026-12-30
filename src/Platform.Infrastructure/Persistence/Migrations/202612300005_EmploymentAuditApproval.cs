using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SocialInsurance.Platform.Infrastructure.Persistence;

namespace SocialInsurance.Platform.Infrastructure.Persistence.Migrations;

[DbContext(typeof(PlatformDbContext))]
[Migration("202612300005_EmploymentAuditApproval")]
public sealed class EmploymentAuditApproval : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(name: "ck_employment_coverage_status", table: "employment_relationship");
        migrationBuilder.AddCheckConstraint(name: "ck_employment_coverage_status", table: "employment_relationship", sql: "coverage_status IN ('pending_review','active','suspended','ended','rejected')");
        migrationBuilder.AddColumn<Guid>(
            name: "created_by_user_id",
            table: "employment_relationship",
            type: "uuid",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "employment_lifecycle_event",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                employment_relationship_id = table.Column<Guid>(type: "uuid", nullable: false),
                action = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                previous_status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                new_status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                end_date = table.Column<DateOnly>(type: "date", nullable: true),
                actor_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                occurred_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                reason_code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                correlation_id = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                resulting_version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_employment_lifecycle_event", x => x.id);
                table.ForeignKey(
                    name: "fk_employment_lifecycle_event_relationship",
                    column: x => x.employment_relationship_id,
                    principalTable: "employment_relationship",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ux_employment_lifecycle_event_relationship_version",
            table: "employment_lifecycle_event",
            columns: new[] { "employment_relationship_id", "resulting_version" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_employment_lifecycle_event_timeline",
            table: "employment_lifecycle_event",
            columns: new[] { "employment_relationship_id", "occurred_at" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "employment_lifecycle_event");
        migrationBuilder.DropCheckConstraint(name: "ck_employment_coverage_status", table: "employment_relationship");
        migrationBuilder.AddCheckConstraint(name: "ck_employment_coverage_status", table: "employment_relationship", sql: "coverage_status IN ('pending_review','active','suspended','ended')");
        migrationBuilder.DropColumn(name: "created_by_user_id", table: "employment_relationship");
    }
}

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SocialInsurance.Platform.Infrastructure.Persistence;

namespace SocialInsurance.Platform.Infrastructure.Persistence.Migrations;

[DbContext(typeof(PlatformDbContext))]
[Migration("202612300001_InitialPlatformSchema")]
public sealed class InitialPlatformSchema : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "installation",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                singleton_key = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                product_version = table.Column<string>(type: "text", nullable: false),
                environment = table.Column<string>(type: "text", nullable: false),
                lifecycle_state = table.Column<string>(type: "text", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_installation", x => x.id);
                table.CheckConstraint("ck_installation_singleton_key", "singleton_key = 1");
            });

        migrationBuilder.CreateTable(
            name: "institution_profile",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                installation_id = table.Column<Guid>(type: "uuid", nullable: false),
                official_name = table.Column<string>(type: "text", nullable: false),
                short_name = table.Column<string>(type: "text", nullable: true),
                country_code = table.Column<string>(type: "text", nullable: false),
                jurisdiction_code = table.Column<string>(type: "text", nullable: false),
                default_language = table.Column<string>(type: "text", nullable: false),
                time_zone = table.Column<string>(type: "text", nullable: false),
                profile_version = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                status = table.Column<string>(type: "text", nullable: false, defaultValue: "draft"),
                created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_institution_profile", x => x.id);
                table.ForeignKey(
                    name: "fk_institution_profile_installation_installation_id",
                    column: x => x.installation_id,
                    principalTable: "installation",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ux_installation_singleton_key",
            table: "installation",
            column: "singleton_key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ux_institution_profile_installation_id",
            table: "institution_profile",
            column: "installation_id",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "institution_profile");
        migrationBuilder.DropTable(name: "installation");
    }
}

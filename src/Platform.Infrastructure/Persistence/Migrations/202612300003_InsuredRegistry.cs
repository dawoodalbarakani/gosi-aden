using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SocialInsurance.Platform.Infrastructure.Persistence;
namespace SocialInsurance.Platform.Infrastructure.Persistence.Migrations;
[DbContext(typeof(PlatformDbContext))]
[Migration("202612300003_InsuredRegistry")]
public sealed class InsuredRegistry:Migration {
 protected override void Up(MigrationBuilder m){
  m.CreateTable(name:"insured_person",columns:t=>new{id=t.Column<Guid>(type:"uuid",nullable:false),person_number=t.Column<string>(type:"character varying(40)",maxLength:40,nullable:false),given_name=t.Column<string>(type:"character varying(120)",maxLength:120,nullable:false),family_name=t.Column<string>(type:"character varying(120)",maxLength:120,nullable:false),other_names=t.Column<string>(type:"character varying(180)",maxLength:180,nullable:true),date_of_birth=t.Column<DateOnly>(type:"date",nullable:true),sex_code=t.Column<string>(type:"character varying(40)",maxLength:40,nullable:true),country_code=t.Column<string>(type:"character varying(2)",maxLength:2,nullable:false),jurisdiction_code=t.Column<string>(type:"character varying(32)",maxLength:32,nullable:false),status=t.Column<string>(type:"character varying(24)",maxLength:24,nullable:false,defaultValue:"pending_review"),created_at=t.Column<DateTimeOffset>(type:"timestamptz",nullable:false),updated_at=t.Column<DateTimeOffset>(type:"timestamptz",nullable:false),version=t.Column<int>(type:"integer",nullable:false,defaultValue:1)},constraints:t=>{t.PrimaryKey("pk_insured_person",x=>x.id);t.CheckConstraint("ck_insured_person_status","status IN ('pending_review', 'active', 'suspended', 'deceased', 'closed')");});
  m.CreateTable(name:"insured_identifier",columns:t=>new{id=t.Column<Guid>(type:"uuid",nullable:false),insured_person_id=t.Column<Guid>(type:"uuid",nullable:false),issuing_country_code=t.Column<string>(type:"character varying(2)",maxLength:2,nullable:false),identifier_type_code=t.Column<string>(type:"character varying(40)",maxLength:40,nullable:false),identifier_value=t.Column<string>(type:"character varying(120)",maxLength:120,nullable:false),is_primary=t.Column<bool>(type:"boolean",nullable:false),created_at=t.Column<DateTimeOffset>(type:"timestamptz",nullable:false)},constraints:t=>{t.PrimaryKey("pk_insured_identifier",x=>x.id);t.ForeignKey("fk_insured_identifier_person",x=>x.insured_person_id,"insured_person","id",onDelete:ReferentialAction.Restrict);});
  m.CreateIndex("ux_insured_person_number","insured_person","person_number",unique:true);
  m.CreateIndex("ix_insured_person_name","insured_person",new[]{"family_name","given_name"});
  m.CreateIndex("ix_insured_person_status_number","insured_person",new[]{"status","person_number"});
  m.CreateIndex("ux_insured_identifier_namespace_value","insured_identifier",new[]{"issuing_country_code","identifier_type_code","identifier_value"},unique:true);
  m.CreateIndex("ix_insured_identifier_person","insured_identifier","insured_person_id");
  m.CreateIndex("ux_insured_identifier_primary","insured_identifier","insured_person_id",unique:true,filter:"is_primary = TRUE");
 }
 protected override void Down(MigrationBuilder m){m.DropTable("insured_identifier");m.DropTable("insured_person");}
}

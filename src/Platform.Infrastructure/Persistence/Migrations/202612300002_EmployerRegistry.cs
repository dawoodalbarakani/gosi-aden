using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SocialInsurance.Platform.Infrastructure.Persistence;
namespace SocialInsurance.Platform.Infrastructure.Persistence.Migrations;
[DbContext(typeof(PlatformDbContext))]
[Migration("202612300002_EmployerRegistry")]
public sealed class EmployerRegistry:Migration {
 protected override void Up(MigrationBuilder m) {
  m.CreateTable(name:"employer",columns:t=>new {id=t.Column<Guid>(type:"uuid",nullable:false),employer_number=t.Column<string>(type:"character varying(40)",maxLength:40,nullable:false),legal_name=t.Column<string>(type:"character varying(250)",maxLength:250,nullable:false),trading_name=t.Column<string>(type:"character varying(250)",maxLength:250,nullable:true),entity_type_code=t.Column<string>(type:"character varying(40)",maxLength:40,nullable:false),country_code=t.Column<string>(type:"character varying(2)",maxLength:2,nullable:false),jurisdiction_code=t.Column<string>(type:"character varying(32)",maxLength:32,nullable:false),status=t.Column<string>(type:"character varying(24)",maxLength:24,nullable:false,defaultValue:"pending_review"),registered_on=t.Column<DateOnly>(type:"date",nullable:true),created_at=t.Column<DateTimeOffset>(type:"timestamptz",nullable:false),updated_at=t.Column<DateTimeOffset>(type:"timestamptz",nullable:false),version=t.Column<int>(type:"integer",nullable:false,defaultValue:1)},constraints:t=>{t.PrimaryKey("pk_employer",x=>x.id);t.CheckConstraint("ck_employer_status","status IN ('pending_review', 'active', 'suspended', 'closed')");});
  m.CreateTable(name:"employer_identifier",columns:t=>new {id=t.Column<Guid>(type:"uuid",nullable:false),employer_id=t.Column<Guid>(type:"uuid",nullable:false),issuing_country_code=t.Column<string>(type:"character varying(2)",maxLength:2,nullable:false),identifier_type_code=t.Column<string>(type:"character varying(40)",maxLength:40,nullable:false),identifier_value=t.Column<string>(type:"character varying(120)",maxLength:120,nullable:false),is_primary=t.Column<bool>(type:"boolean",nullable:false),created_at=t.Column<DateTimeOffset>(type:"timestamptz",nullable:false)},constraints:t=>{t.PrimaryKey("pk_employer_identifier",x=>x.id);t.ForeignKey("fk_employer_identifier_employer_employer_id",x=>x.employer_id,"employer","id",onDelete:ReferentialAction.Restrict);});
  m.CreateIndex("ux_employer_employer_number","employer","employer_number",unique:true);
  m.CreateIndex("ix_employer_status_employer_number","employer",new[]{"status","employer_number"});
  m.CreateIndex("ix_employer_legal_name","employer","legal_name");
  m.CreateIndex("ux_employer_identifier_namespace_value","employer_identifier",new[]{"issuing_country_code","identifier_type_code","identifier_value"},unique:true);
  m.CreateIndex("ix_employer_identifier_employer_id","employer_identifier","employer_id");
  m.CreateIndex("ux_employer_identifier_primary","employer_identifier","employer_id",unique:true,filter:"is_primary = TRUE");
 }
 protected override void Down(MigrationBuilder m){m.DropTable("employer_identifier");m.DropTable("employer");}
}
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SocialInsurance.Platform.Infrastructure.Persistence;
namespace SocialInsurance.Platform.Infrastructure.Persistence.Migrations;
[DbContext(typeof(PlatformDbContext))]
[Migration("202612300004_EmploymentCoverage")]
public sealed class EmploymentCoverage:Migration {
 protected override void Up(MigrationBuilder m){
  m.CreateTable(name:"employment_relationship",columns:t=>new{id=t.Column<Guid>(type:"uuid",nullable:false),insured_person_id=t.Column<Guid>(type:"uuid",nullable:false),employer_id=t.Column<Guid>(type:"uuid",nullable:false),start_date=t.Column<DateOnly>(type:"date",nullable:false),end_date=t.Column<DateOnly>(type:"date",nullable:true),job_classification_code=t.Column<string>(type:"character varying(40)",maxLength:40,nullable:true),work_location_code=t.Column<string>(type:"character varying(40)",maxLength:40,nullable:true),coverage_status=t.Column<string>(type:"character varying(24)",maxLength:24,nullable:false,defaultValue:"pending_review"),created_at=t.Column<DateTimeOffset>(type:"timestamptz",nullable:false),updated_at=t.Column<DateTimeOffset>(type:"timestamptz",nullable:false),version=t.Column<int>(type:"integer",nullable:false,defaultValue:1)},constraints:t=>{t.PrimaryKey("pk_employment_relationship",x=>x.id);t.CheckConstraint("ck_employment_date_range","end_date IS NULL OR end_date >= start_date");t.CheckConstraint("ck_employment_coverage_status","coverage_status IN ('pending_review','active','suspended','ended')");t.ForeignKey("fk_employment_insured_person",x=>x.insured_person_id,"insured_person","id",onDelete:ReferentialAction.Restrict);t.ForeignKey("fk_employment_employer",x=>x.employer_id,"employer","id",onDelete:ReferentialAction.Restrict);});
  m.CreateIndex("ix_employment_person_start","employment_relationship",new[]{"insured_person_id","start_date"});
  m.CreateIndex("ix_employment_employer_start","employment_relationship",new[]{"employer_id","start_date"});
 }
 protected override void Down(MigrationBuilder m)=>m.DropTable("employment_relationship");
}
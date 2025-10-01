using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestApp.Migrations
{
    public partial class AddPatientToPrescription : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PatientId",
                table: "tblPrescription",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblPrescription_PatientId",
                table: "tblPrescription",
                column: "PatientId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblPrescription_tblPatient_PatientId",
                table: "tblPrescription",
                column: "PatientId",
                principalTable: "tblPatient",
                principalColumn: "PatientId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblPrescription_tblPatient_PatientId",
                table: "tblPrescription");

            migrationBuilder.DropIndex(
                name: "IX_tblPrescription_PatientId",
                table: "tblPrescription");

            migrationBuilder.DropColumn(
                name: "PatientId",
                table: "tblPrescription");
        }
    }
}

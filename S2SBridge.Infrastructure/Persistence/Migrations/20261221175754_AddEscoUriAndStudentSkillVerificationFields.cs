using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace S2SBridge.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEscoUriAndStudentSkillVerificationFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "StudentSkills",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "ProficiencyScore",
                table: "StudentSkills",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "EscoUri",
                table: "Skills",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "StudentSkills");

            migrationBuilder.DropColumn(
                name: "ProficiencyScore",
                table: "StudentSkills");

            migrationBuilder.DropColumn(
                name: "EscoUri",
                table: "Skills");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace S2SBridge.Infrastructure.Persistence.Migrations
{
    public partial class CheckPendingModelChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // No schema changes required.
            // Identity tables do not exist in the Business database.
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No schema changes to revert.
        }
    }
}
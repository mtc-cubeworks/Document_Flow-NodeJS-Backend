using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocumentFlow.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedDepartmentsAndBankAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Seed Departments
            migrationBuilder.InsertData(
                table: "departments",
                columns: new[] { "id", "department_code", "department_name", "department_type", "cost_center", "budget_limit", "created_at", "updated_at" },
                values: new object[,]
                {
                    { Guid.Parse("11111111-1111-1111-1111-111111111111"), "WS", "Workshop & Warehouse", "WS", "CC-WS-001", 500000m, DateTime.UtcNow, DateTime.UtcNow },
                    { Guid.Parse("22222222-2222-2222-2222-222222222222"), "ENG", "Engineering Department", "ENGINEERING", "CC-ENG-001", 1000000m, DateTime.UtcNow, DateTime.UtcNow },
                    { Guid.Parse("33333333-3333-3333-3333-333333333333"), "OPS", "Operations Department", "OPERATIONS", "CC-OPS-001", 1500000m, DateTime.UtcNow, DateTime.UtcNow },
                    { Guid.Parse("44444444-4444-4444-4444-444444444444"), "HR", "HR, Admin & Finance", "HR_ADMIN_FINANCE", "CC-HR-001", 750000m, DateTime.UtcNow, DateTime.UtcNow },
                    { Guid.Parse("55555555-5555-5555-5555-555555555555"), "MAT", "Materials Department", "MATERIALS", "CC-MAT-001", 800000m, DateTime.UtcNow, DateTime.UtcNow },
                    { Guid.Parse("66666666-6666-6666-6666-666666666666"), "SALES", "Sales Department", "SALES", "CC-SAL-001", 600000m, DateTime.UtcNow, DateTime.UtcNow }
                });

            // Seed Bank Accounts
            migrationBuilder.InsertData(
                table: "bank_accounts",
                columns: new[] { "id", "account_number", "account_name", "bank_name", "branch", "is_active", "created_at", "updated_at" },
                values: new object[,]
                {
                    { Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "1234567890", "Document Flow Operating Account", "Bank of the Philippine Islands", "Makati Branch", true, DateTime.UtcNow, DateTime.UtcNow },
                    { Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "0987654321", "Document Flow Payroll Account", "Banco de Oro", "Ortigas Branch", true, DateTime.UtcNow, DateTime.UtcNow },
                    { Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"), "5555666677", "Document Flow Reserve Account", "Metrobank", "BGC Branch", true, DateTime.UtcNow, DateTime.UtcNow }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remove seeded bank accounts
            migrationBuilder.DeleteData(
                table: "bank_accounts",
                keyColumn: "id",
                keyValues: new object[]
                {
                    Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                    Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc")
                });

            // Remove seeded departments
            migrationBuilder.DeleteData(
                table: "departments",
                keyColumn: "id",
                keyValues: new object[]
                {
                    Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    Guid.Parse("55555555-5555-5555-5555-555555555555"),
                    Guid.Parse("66666666-6666-6666-6666-666666666666")
                });
        }
    }
}

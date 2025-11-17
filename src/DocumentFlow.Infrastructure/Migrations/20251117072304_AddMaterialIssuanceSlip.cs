using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocumentFlow.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMaterialIssuanceSlip : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "material_issuance_slips",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    mis_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    charged_to = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    project_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    issued_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    approved_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                    received_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                    department_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    approved_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    issued_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    remarks = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_material_issuance_slips", x => x.id);
                    table.ForeignKey(
                        name: "FK_material_issuance_slips_departments_department_id",
                        column: x => x.department_id,
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_material_issuance_slips_users_approved_by_id",
                        column: x => x.approved_by_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_material_issuance_slips_users_issued_by_id",
                        column: x => x.issued_by_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_material_issuance_slips_users_received_by_id",
                        column: x => x.received_by_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "material_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    material_issuance_slip_id = table.Column<Guid>(type: "uuid", nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    uom = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    required_quantity = table.Column<decimal>(type: "numeric(15,2)", precision: 15, scale: 2, nullable: false),
                    issued_quantity = table.Column<decimal>(type: "numeric(15,2)", precision: 15, scale: 2, nullable: false),
                    remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_material_items", x => x.id);
                    table.ForeignKey(
                        name: "FK_material_items_material_issuance_slips_material_issuance_sl~",
                        column: x => x.material_issuance_slip_id,
                        principalTable: "material_issuance_slips",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_material_issuance_slips_approved_by_id",
                table: "material_issuance_slips",
                column: "approved_by_id");

            migrationBuilder.CreateIndex(
                name: "ix_material_issuance_slips_department_id",
                table: "material_issuance_slips",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "ix_material_issuance_slips_issued_by_id",
                table: "material_issuance_slips",
                column: "issued_by_id");

            migrationBuilder.CreateIndex(
                name: "ix_material_issuance_slips_mis_number",
                table: "material_issuance_slips",
                column: "mis_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_material_issuance_slips_project_number",
                table: "material_issuance_slips",
                column: "project_number");

            migrationBuilder.CreateIndex(
                name: "IX_material_issuance_slips_received_by_id",
                table: "material_issuance_slips",
                column: "received_by_id");

            migrationBuilder.CreateIndex(
                name: "ix_material_issuance_slips_status",
                table: "material_issuance_slips",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_material_items_material_issuance_slip_id",
                table: "material_items",
                column: "material_issuance_slip_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "material_items");

            migrationBuilder.DropTable(
                name: "material_issuance_slips");
        }
    }
}

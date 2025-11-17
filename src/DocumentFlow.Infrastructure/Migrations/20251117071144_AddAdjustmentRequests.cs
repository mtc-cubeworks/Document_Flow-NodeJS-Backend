using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocumentFlow.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAdjustmentRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "adjustment_requests",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    rfa_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    requested_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    date_requested = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    purpose_of_adjustment = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    details_of_adjustment = table.Column<string>(type: "text", nullable: false),
                    amount_adjusted = table.Column<decimal>(type: "numeric(15,2)", nullable: false),
                    business_manager_id = table.Column<Guid>(type: "uuid", nullable: false),
                    approved_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                    approved_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    rejection_reason = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_adjustment_requests", x => x.id);
                    table.ForeignKey(
                        name: "FK_adjustment_requests_users_approved_by_id",
                        column: x => x.approved_by_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_adjustment_requests_users_business_manager_id",
                        column: x => x.business_manager_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_adjustment_requests_users_requested_by_id",
                        column: x => x.requested_by_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "idx_adjustment_request_date",
                table: "adjustment_requests",
                column: "date_requested");

            migrationBuilder.CreateIndex(
                name: "idx_adjustment_request_rfa_number",
                table: "adjustment_requests",
                column: "rfa_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_adjustment_request_status",
                table: "adjustment_requests",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_adjustment_requests_approved_by_id",
                table: "adjustment_requests",
                column: "approved_by_id");

            migrationBuilder.CreateIndex(
                name: "IX_adjustment_requests_business_manager_id",
                table: "adjustment_requests",
                column: "business_manager_id");

            migrationBuilder.CreateIndex(
                name: "IX_adjustment_requests_requested_by_id",
                table: "adjustment_requests",
                column: "requested_by_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "adjustment_requests");
        }
    }
}

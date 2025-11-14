using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocumentFlow.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateRequisitionForPaymentFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "accounting_date_clerk_issued",
                table: "requisitions_for_payment",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "business_manager_approved_date",
                table: "requisitions_for_payment",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "business_manager_approved_id",
                table: "requisitions_for_payment",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "date_needed",
                table: "requisitions_for_payment",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "particulars",
                table: "requisitions_for_payment",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "requesting_department",
                table: "requisitions_for_payment",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "requisitioned_by_id",
                table: "requisitions_for_payment",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "requisitioned_date",
                table: "requisitions_for_payment",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "revision_effectivity_date",
                table: "requisitions_for_payment",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "revision_number",
                table: "requisitions_for_payment",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "series_code",
                table: "requisitions_for_payment",
                type: "character varying(1)",
                maxLength: 1,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "treasury_date_released",
                table: "requisitions_for_payment",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "department_type",
                table: "departments",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_requisitions_for_payment_business_manager_approved_id",
                table: "requisitions_for_payment",
                column: "business_manager_approved_id");

            migrationBuilder.CreateIndex(
                name: "IX_requisitions_for_payment_requisitioned_by_id",
                table: "requisitions_for_payment",
                column: "requisitioned_by_id");

            migrationBuilder.AddForeignKey(
                name: "FK_requisitions_for_payment_users_business_manager_approved_id",
                table: "requisitions_for_payment",
                column: "business_manager_approved_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_requisitions_for_payment_users_requisitioned_by_id",
                table: "requisitions_for_payment",
                column: "requisitioned_by_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_requisitions_for_payment_users_business_manager_approved_id",
                table: "requisitions_for_payment");

            migrationBuilder.DropForeignKey(
                name: "FK_requisitions_for_payment_users_requisitioned_by_id",
                table: "requisitions_for_payment");

            migrationBuilder.DropIndex(
                name: "IX_requisitions_for_payment_business_manager_approved_id",
                table: "requisitions_for_payment");

            migrationBuilder.DropIndex(
                name: "IX_requisitions_for_payment_requisitioned_by_id",
                table: "requisitions_for_payment");

            migrationBuilder.DropColumn(
                name: "accounting_date_clerk_issued",
                table: "requisitions_for_payment");

            migrationBuilder.DropColumn(
                name: "business_manager_approved_date",
                table: "requisitions_for_payment");

            migrationBuilder.DropColumn(
                name: "business_manager_approved_id",
                table: "requisitions_for_payment");

            migrationBuilder.DropColumn(
                name: "date_needed",
                table: "requisitions_for_payment");

            migrationBuilder.DropColumn(
                name: "particulars",
                table: "requisitions_for_payment");

            migrationBuilder.DropColumn(
                name: "requesting_department",
                table: "requisitions_for_payment");

            migrationBuilder.DropColumn(
                name: "requisitioned_by_id",
                table: "requisitions_for_payment");

            migrationBuilder.DropColumn(
                name: "requisitioned_date",
                table: "requisitions_for_payment");

            migrationBuilder.DropColumn(
                name: "revision_effectivity_date",
                table: "requisitions_for_payment");

            migrationBuilder.DropColumn(
                name: "revision_number",
                table: "requisitions_for_payment");

            migrationBuilder.DropColumn(
                name: "series_code",
                table: "requisitions_for_payment");

            migrationBuilder.DropColumn(
                name: "treasury_date_released",
                table: "requisitions_for_payment");

            migrationBuilder.DropColumn(
                name: "department_type",
                table: "departments");
        }
    }
}

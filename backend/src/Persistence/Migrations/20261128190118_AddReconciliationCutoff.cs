using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddReconciliationCutoff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "cutoff_attempts",
                schema: "reconciliation",
                table: "reconciliation_records",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "recheck_after",
                schema: "reconciliation",
                table: "reconciliation_records",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_reconciliation_records_cutoff_recheck",
                schema: "reconciliation",
                table: "reconciliation_records",
                columns: new[] { "outcome", "recheck_after" },
                filter: "\"outcome\" = 'PendingCutoff'");

            migrationBuilder.CreateIndex(
                name: "ix_reconciliation_records_tenant_created",
                schema: "reconciliation",
                table: "reconciliation_records",
                columns: new[] { "tenant_id", "created_at" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_reconciliation_records_cutoff_recheck",
                schema: "reconciliation",
                table: "reconciliation_records");

            migrationBuilder.DropIndex(
                name: "ix_reconciliation_records_tenant_created",
                schema: "reconciliation",
                table: "reconciliation_records");

            migrationBuilder.DropColumn(
                name: "cutoff_attempts",
                schema: "reconciliation",
                table: "reconciliation_records");

            migrationBuilder.DropColumn(
                name: "recheck_after",
                schema: "reconciliation",
                table: "reconciliation_records");
        }
    }
}

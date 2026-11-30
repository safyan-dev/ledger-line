using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddReconciliationIndexesAndIdempotency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "request_id",
                schema: "reconciliation",
                table: "reconciliation_records",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_webhook_events_outbox_claim",
                schema: "webhooks",
                table: "webhook_events",
                columns: new[] { "status", "received_at" },
                filter: "\"status\" = 'Received'");

            migrationBuilder.CreateIndex(
                name: "ux_reconciliation_records_payment_request",
                schema: "reconciliation",
                table: "reconciliation_records",
                columns: new[] { "tenant_id", "payment_id", "request_id" },
                unique: true,
                filter: "\"request_id\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_orders_amount_lookup",
                schema: "orders",
                table: "orders",
                columns: new[] { "tenant_id", "expected_amount", "currency", "created_at" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_webhook_events_outbox_claim",
                schema: "webhooks",
                table: "webhook_events");

            migrationBuilder.DropIndex(
                name: "ux_reconciliation_records_payment_request",
                schema: "reconciliation",
                table: "reconciliation_records");

            migrationBuilder.DropIndex(
                name: "ix_orders_amount_lookup",
                schema: "orders",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "request_id",
                schema: "reconciliation",
                table: "reconciliation_records");
        }
    }
}

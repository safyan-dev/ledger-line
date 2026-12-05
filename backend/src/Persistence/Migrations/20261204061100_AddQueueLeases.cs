using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddQueueLeases : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "claimed_at",
                schema: "webhooks",
                table: "webhook_events",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "claimed_by",
                schema: "webhooks",
                table: "webhook_events",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "claimed_at",
                schema: "reconciliation",
                table: "reconcile_requests",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "claimed_by",
                schema: "reconciliation",
                table: "reconcile_requests",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_webhook_events_lease_recovery",
                schema: "webhooks",
                table: "webhook_events",
                column: "claimed_at",
                filter: "\"status\" = 'Processing'");

            migrationBuilder.CreateIndex(
                name: "ix_reconcile_requests_lease_recovery",
                schema: "reconciliation",
                table: "reconcile_requests",
                column: "claimed_at",
                filter: "\"status\" = 'Processing'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_webhook_events_lease_recovery",
                schema: "webhooks",
                table: "webhook_events");

            migrationBuilder.DropIndex(
                name: "ix_reconcile_requests_lease_recovery",
                schema: "reconciliation",
                table: "reconcile_requests");

            migrationBuilder.DropColumn(
                name: "claimed_at",
                schema: "webhooks",
                table: "webhook_events");

            migrationBuilder.DropColumn(
                name: "claimed_by",
                schema: "webhooks",
                table: "webhook_events");

            migrationBuilder.DropColumn(
                name: "claimed_at",
                schema: "reconciliation",
                table: "reconcile_requests");

            migrationBuilder.DropColumn(
                name: "claimed_by",
                schema: "reconciliation",
                table: "reconcile_requests");
        }
    }
}

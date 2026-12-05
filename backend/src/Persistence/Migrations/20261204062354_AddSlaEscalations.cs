using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSlaEscalations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sla_escalations",
                schema: "reconciliation",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    outcome = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    age_hours = table.Column<double>(type: "double precision", precision: 10, scale: 2, nullable: false),
                    sla_hours = table.Column<double>(type: "double precision", precision: 10, scale: 2, nullable: false),
                    escalation_date = table.Column<DateOnly>(type: "date", nullable: false),
                    escalated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sla_escalations", x => x.id);
                    table.ForeignKey(
                        name: "fk_sla_escalations_tenant_tenant_id",
                        column: x => x.tenant_id,
                        principalSchema: "tenancy",
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_reconciliation_records_payment_created",
                schema: "reconciliation",
                table: "reconciliation_records",
                columns: new[] { "tenant_id", "payment_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "ix_sla_escalations_tenant_id",
                schema: "reconciliation",
                table: "sla_escalations",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ux_sla_escalations_payment_date",
                schema: "reconciliation",
                table: "sla_escalations",
                columns: new[] { "tenant_id", "payment_id", "escalation_date" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sla_escalations",
                schema: "reconciliation");

            migrationBuilder.DropIndex(
                name: "ix_reconciliation_records_payment_created",
                schema: "reconciliation",
                table: "reconciliation_records");
        }
    }
}

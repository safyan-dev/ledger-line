using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUsageCounters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "usage_counters",
                schema: "tenancy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    metric = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    period_key = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    period_start = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    used = table.Column<int>(type: "integer", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_usage_counters", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ux_usage_counters_tenant_metric_period",
                schema: "tenancy",
                table: "usage_counters",
                columns: new[] { "tenant_id", "metric", "period_key" },
                unique: true);

            // Backfill from the authoritative counts. Without this, every counter
            // would start at zero and the first write after deploy would slip past
            // the plan limit until the nightly repair caught up.
            migrationBuilder.Sql(
                """
                INSERT INTO tenancy.usage_counters (id, tenant_id, metric, period_key, period_start, used, updated_at)
                SELECT gen_random_uuid(),
                       t.id,
                       'PaymentsPerMonth',
                       to_char(date_trunc('month', now() AT TIME ZONE 'UTC'), 'YYYY-MM'),
                       date_trunc('month', now() AT TIME ZONE 'UTC'),
                       COALESCE(counts.total, 0),
                       now()
                FROM tenancy.tenants AS t
                LEFT JOIN (
                    SELECT tenant_id, COUNT(*)::int AS total
                    FROM payments.payments
                    WHERE created_at >= date_trunc('month', now() AT TIME ZONE 'UTC')
                      AND created_at < date_trunc('month', now() AT TIME ZONE 'UTC') + interval '1 month'
                    GROUP BY tenant_id
                ) AS counts ON counts.tenant_id = t.id
                ON CONFLICT (tenant_id, metric, period_key) DO NOTHING;
                """);

            migrationBuilder.Sql(
                """
                INSERT INTO tenancy.usage_counters (id, tenant_id, metric, period_key, period_start, used, updated_at)
                SELECT gen_random_uuid(),
                       t.id,
                       'OrdersPerMonth',
                       to_char(date_trunc('month', now() AT TIME ZONE 'UTC'), 'YYYY-MM'),
                       date_trunc('month', now() AT TIME ZONE 'UTC'),
                       COALESCE(counts.total, 0),
                       now()
                FROM tenancy.tenants AS t
                LEFT JOIN (
                    SELECT tenant_id, COUNT(*)::int AS total
                    FROM orders.orders
                    WHERE created_at >= date_trunc('month', now() AT TIME ZONE 'UTC')
                      AND created_at < date_trunc('month', now() AT TIME ZONE 'UTC') + interval '1 month'
                    GROUP BY tenant_id
                ) AS counts ON counts.tenant_id = t.id
                ON CONFLICT (tenant_id, metric, period_key) DO NOTHING;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "usage_counters",
                schema: "tenancy");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class NormalizeOrderLookups : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "customer_reference_normalized",
                schema: "orders",
                table: "orders",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "order_number_normalized",
                schema: "orders",
                table: "orders",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            // Backfill before the unique indexes go live: empty defaults would
            // collide, and the candidate lookups switch to these columns.
            migrationBuilder.Sql(
                """
                UPDATE orders.orders
                SET order_number_normalized = lower(trim(order_number)),
                    customer_reference_normalized = lower(trim(customer_reference));
                """);

            migrationBuilder.CreateIndex(
                name: "ux_orders_tenant_customer_reference_normalized",
                schema: "orders",
                table: "orders",
                columns: new[] { "tenant_id", "customer_reference_normalized" },
                unique: true,
                filter: "customer_reference_normalized IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ux_orders_tenant_order_number_normalized",
                schema: "orders",
                table: "orders",
                columns: new[] { "tenant_id", "order_number_normalized" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ux_orders_tenant_customer_reference_normalized",
                schema: "orders",
                table: "orders");

            migrationBuilder.DropIndex(
                name: "ux_orders_tenant_order_number_normalized",
                schema: "orders",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "customer_reference_normalized",
                schema: "orders",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "order_number_normalized",
                schema: "orders",
                table: "orders");
        }
    }
}

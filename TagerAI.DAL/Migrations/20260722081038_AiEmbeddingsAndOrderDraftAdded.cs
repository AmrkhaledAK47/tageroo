using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Pgvector;

#nullable disable

namespace TagerAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AiEmbeddingsAndOrderDraftAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "auto_send_status",
                table: "orders",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "undo_deadline",
                table: "orders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ai_meta",
                table: "order_drafts",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "source",
                table: "order_drafts",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "manual");

            migrationBuilder.CreateTable(
                name: "product_embeddings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    product_variant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    embedding = table.Column<Vector>(type: "vector(1536)", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_product_embeddings", x => x.id);
                    table.ForeignKey(
                        name: "fk_product_embeddings_product_variants_product_variant_id",
                        column: x => x.product_variant_id,
                        principalTable: "product_variants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_product_embeddings_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("15dc764c-716e-7289-4ce8-cff5ae588a54"),
                columns: new[] { "auto_send_status", "undo_deadline" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("216588ed-2a05-67d0-3c95-9e2837210896"),
                columns: new[] { "auto_send_status", "undo_deadline" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("4acbe5f4-79da-4d59-e672-7a7be0c2899d"),
                columns: new[] { "auto_send_status", "undo_deadline" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("53332c45-f4bb-b2f9-feb0-f6425be5bde8"),
                columns: new[] { "auto_send_status", "undo_deadline" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("6765b3a8-e2df-941f-c215-2716a71f3644"),
                columns: new[] { "auto_send_status", "undo_deadline" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("b51a8243-04d2-cb7a-a3e0-17c9980abdd1"),
                columns: new[] { "auto_send_status", "undo_deadline" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("cbc16269-2b85-fa12-a76b-9e888c31ffa5"),
                columns: new[] { "auto_send_status", "undo_deadline" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("d8223be6-25a7-4b2f-cd93-065d8ebc63ee"),
                columns: new[] { "auto_send_status", "undo_deadline" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("fa0c9371-ebfb-eb39-9e1d-f9a49c91dfd6"),
                columns: new[] { "auto_send_status", "undo_deadline" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "tenant_features",
                keyColumn: "id",
                keyValue: new Guid("bf5d3424-6355-cd59-2974-31883b159fb7"),
                column: "is_enabled",
                value: false);

            migrationBuilder.UpdateData(
                table: "tenant_features",
                keyColumn: "id",
                keyValue: new Guid("c89c88f1-c622-4eef-dfd2-656aa3f759b1"),
                column: "is_enabled",
                value: true);

            migrationBuilder.UpdateData(
                table: "tenant_features",
                keyColumn: "id",
                keyValue: new Guid("f6da6eb7-7f2b-a287-66cb-0ce7804597fa"),
                column: "is_enabled",
                value: true);

            migrationBuilder.CreateIndex(
                name: "IX_product_embeddings_product_variant_id",
                table: "product_embeddings",
                column: "product_variant_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_product_embeddings_tenant_id",
                table: "product_embeddings",
                column: "tenant_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "product_embeddings");

            migrationBuilder.DropColumn(
                name: "auto_send_status",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "undo_deadline",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "ai_meta",
                table: "order_drafts");

            migrationBuilder.DropColumn(
                name: "source",
                table: "order_drafts");

            migrationBuilder.UpdateData(
                table: "tenant_features",
                keyColumn: "id",
                keyValue: new Guid("bf5d3424-6355-cd59-2974-31883b159fb7"),
                column: "is_enabled",
                value: true);

            migrationBuilder.UpdateData(
                table: "tenant_features",
                keyColumn: "id",
                keyValue: new Guid("c89c88f1-c622-4eef-dfd2-656aa3f759b1"),
                column: "is_enabled",
                value: false);

            migrationBuilder.UpdateData(
                table: "tenant_features",
                keyColumn: "id",
                keyValue: new Guid("f6da6eb7-7f2b-a287-66cb-0ce7804597fa"),
                column: "is_enabled",
                value: false);
        }
    }
}

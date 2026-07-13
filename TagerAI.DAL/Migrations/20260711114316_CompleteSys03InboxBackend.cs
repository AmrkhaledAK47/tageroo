using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TagerAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class CompleteSys03InboxBackend : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_messages_channel_message_id",
                table: "messages");

            migrationBuilder.DropIndex(
                name: "IX_messages_conversation_created_at",
                table: "messages");

            migrationBuilder.AddColumn<Guid>(
                name: "client_message_id",
                table: "messages",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_error",
                table: "messages",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "channel_oauth_states",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    state_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    consumed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_channel_oauth_states", x => x.id);
                    table.ForeignKey(
                        name: "fk_channel_oauth_states_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_channel_oauth_states_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "webhook_deliveries",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    body_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    payload = table.Column<string>(type: "jsonb", nullable: false),
                    resolved_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "pending"),
                    attempt_count = table.Column<int>(type: "integer", nullable: false),
                    next_attempt_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    lease_id = table.Column<Guid>(type: "uuid", nullable: true),
                    lease_expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    last_error = table.Column<string>(type: "text", nullable: true),
                    received_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    processed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_webhook_deliveries", x => x.id);
                    table.ForeignKey(
                        name: "fk_webhook_deliveries_tenants_resolved_tenant_id",
                        column: x => x.resolved_tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("04957058-0c1b-bfe8-7f38-f847a53eab01"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("071b3d6d-502d-9a8a-a684-3ce5df4c7d73"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("0be7d09a-eace-c6e4-f0cf-7630dcb633e5"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("0dd5dab2-aa5b-7b3c-09c9-03c56a5507eb"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("118f8acd-9067-b663-e0b0-4486f008a194"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("2524dac0-e55f-519e-5ed5-0d2f874b0e26"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("280b5073-1133-95a5-570d-a10ef27a88ea"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("2f5bd9d8-7224-1895-7017-a060d023b165"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("40f0a4bd-0ad7-0cbf-c7ac-63dabeb8ffca"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("4a0a7070-6df3-88d6-63cd-bdc17565008c"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("4b9a6cec-2ec5-dc1f-93cc-75115ab19595"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("4deb1bf9-88b4-d005-17f7-71bac16680ba"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("4e11d2b9-726b-41c1-eccc-0fe66021967f"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("5ab59662-cd83-6554-900a-6d516c12c588"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("752cffb4-8e70-f44e-816f-c82f971b851a"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("794e315d-039a-bfef-d1c9-a2f11a28fe45"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("92bfc0b6-ad8c-0334-e584-1ce80e447c67"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("9633ea20-7526-5c85-5c82-dcdee5e09e97"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("972ecd3f-94c4-e364-31d6-d2c21f35c0f5"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("9c50dee9-52eb-d0d8-ce1d-e64ff0ee79e4"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("a251fee7-4c2d-958e-c583-54d577ed5eb5"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("a6a79295-8683-ed8f-8713-daa045679367"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("a9401af1-ad2f-5d39-aef0-65b358f7a77f"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("a9aafd7e-2d4a-bd81-60fe-75fff976ea77"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("ab00ab5a-ce15-e8ac-a439-31e3e2cc547e"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("b99ec54d-d319-f366-dd2e-de620795d001"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("bd7c37fe-dd4c-0337-42ee-1eceb1f097e3"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("c41574eb-582a-d6ce-2a7f-03d01add1bb1"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("da86f6a7-f448-10f3-f072-5f1a5cd1e3de"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("eadf6513-7812-f3e6-0ac7-2eaa8d8118b5"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("fb106fa3-affd-1a6e-3e8e-755054324ad9"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "messages",
                keyColumn: "id",
                keyValue: new Guid("fc735478-0f12-8e55-c567-6820dee5cb96"),
                columns: new[] { "client_message_id", "last_error" },
                values: new object[] { null, null });

            migrationBuilder.CreateIndex(
                name: "ix_messages_conversation_id",
                table: "messages",
                column: "conversation_id");

            migrationBuilder.CreateIndex(
                name: "IX_messages_tenant_conversation_created_at_id",
                table: "messages",
                columns: new[] { "tenant_id", "conversation_id", "created_at", "id" },
                descending: new[] { false, false, true, true });

            migrationBuilder.CreateIndex(
                name: "UX_messages_tenant_client_message",
                table: "messages",
                columns: new[] { "tenant_id", "client_message_id" },
                unique: true,
                filter: "client_message_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_messages_tenant_conversation_channel_message",
                table: "messages",
                columns: new[] { "tenant_id", "conversation_id", "channel_message_id" },
                unique: true,
                filter: "channel_message_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_conversations_tenant_last_message_at_id",
                table: "conversations",
                columns: new[] { "tenant_id", "last_message_at", "id" },
                descending: new[] { false, true, true });

            migrationBuilder.CreateIndex(
                name: "IX_channel_oauth_states_tenant_provider_expires",
                table: "channel_oauth_states",
                columns: new[] { "tenant_id", "provider", "expires_at" });

            migrationBuilder.CreateIndex(
                name: "ix_channel_oauth_states_user_id",
                table: "channel_oauth_states",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "UX_channel_oauth_states_state_hash",
                table: "channel_oauth_states",
                column: "state_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_webhook_deliveries_processing",
                table: "webhook_deliveries",
                columns: new[] { "status", "next_attempt_at", "received_at" });

            migrationBuilder.CreateIndex(
                name: "ix_webhook_deliveries_resolved_tenant_id",
                table: "webhook_deliveries",
                column: "resolved_tenant_id");

            migrationBuilder.CreateIndex(
                name: "UX_webhook_deliveries_provider_body_hash",
                table: "webhook_deliveries",
                columns: new[] { "provider", "body_hash" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "channel_oauth_states");

            migrationBuilder.DropTable(
                name: "webhook_deliveries");

            migrationBuilder.DropIndex(
                name: "ix_messages_conversation_id",
                table: "messages");

            migrationBuilder.DropIndex(
                name: "IX_messages_tenant_conversation_created_at_id",
                table: "messages");

            migrationBuilder.DropIndex(
                name: "UX_messages_tenant_client_message",
                table: "messages");

            migrationBuilder.DropIndex(
                name: "UX_messages_tenant_conversation_channel_message",
                table: "messages");

            migrationBuilder.DropIndex(
                name: "IX_conversations_tenant_last_message_at_id",
                table: "conversations");

            migrationBuilder.DropColumn(
                name: "client_message_id",
                table: "messages");

            migrationBuilder.DropColumn(
                name: "last_error",
                table: "messages");

            migrationBuilder.CreateIndex(
                name: "IX_messages_channel_message_id",
                table: "messages",
                column: "channel_message_id");

            migrationBuilder.CreateIndex(
                name: "IX_messages_conversation_created_at",
                table: "messages",
                columns: new[] { "conversation_id", "created_at" },
                descending: new[] { false, true });
        }
    }
}

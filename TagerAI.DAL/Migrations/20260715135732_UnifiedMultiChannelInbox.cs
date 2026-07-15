using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TagerAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class UnifiedMultiChannelInbox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "display_name",
                table: "channels",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "channels",
                keyColumn: "id",
                keyValue: new Guid("5f77eac1-7e79-f347-b277-78eec6895880"),
                column: "display_name",
                value: "hanout_el_banat");

            migrationBuilder.UpdateData(
                table: "channels",
                keyColumn: "id",
                keyValue: new Guid("658fe083-c2ae-db0f-073d-feea1ba6ec5f"),
                column: "display_name",
                value: "hanout_backup_error");

            migrationBuilder.UpdateData(
                table: "channels",
                keyColumn: "id",
                keyValue: new Guid("7396828c-4ff5-8a6c-b34d-0c1fb0c361ab"),
                column: "display_name",
                value: "cairo_street_lab");

            migrationBuilder.UpdateData(
                table: "channels",
                keyColumn: "id",
                keyValue: new Guid("86b83e29-dafe-7c8e-685b-86e2b86786ab"),
                column: "display_name",
                value: "alex_accessories");

            migrationBuilder.CreateIndex(
                name: "IX_messages_tenant_channel_message",
                table: "messages",
                columns: new[] { "tenant_id", "channel_message_id" },
                filter: "channel_message_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_conversations_tenant_channel_last_message_at_id",
                table: "conversations",
                columns: new[] { "tenant_id", "channel_id", "last_message_at", "id" },
                descending: new[] { false, false, true, true });

            migrationBuilder.Sql(
                """
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1
                        FROM conversations
                        WHERE instagram_thread_id IS NOT NULL
                          AND deleted_at IS NULL
                        GROUP BY tenant_id, channel_id, instagram_thread_id
                        HAVING COUNT(*) > 1
                    ) THEN
                        RAISE EXCEPTION 'Duplicate active Instagram thread conversations must be resolved before applying UnifiedMultiChannelInbox.';
                    END IF;
                END
                $$;
                """);

            migrationBuilder.CreateIndex(
                name: "UX_conversations_tenant_channel_instagram_thread_active",
                table: "conversations",
                columns: new[] { "tenant_id", "channel_id", "instagram_thread_id" },
                unique: true,
                filter: "instagram_thread_id IS NOT NULL AND deleted_at IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_messages_tenant_channel_message",
                table: "messages");

            migrationBuilder.DropIndex(
                name: "IX_conversations_tenant_channel_last_message_at_id",
                table: "conversations");

            migrationBuilder.DropIndex(
                name: "UX_conversations_tenant_channel_instagram_thread_active",
                table: "conversations");

            migrationBuilder.DropColumn(
                name: "display_name",
                table: "channels");
        }
    }
}

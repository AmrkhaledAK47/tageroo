using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TagerAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddNotificationDedup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER TABLE notifications
                ADD COLUMN notification_day date
                GENERATED ALWAYS AS ((created_at AT TIME ZONE 'UTC')::date) STORED;
            ");

            migrationBuilder.Sql(@"
                CREATE UNIQUE INDEX ""IX_notifications_dedup""
                ON notifications (tenant_id, user_id, type,
                    COALESCE(entity_id, '00000000-0000-0000-0000-000000000000'::uuid),
                    notification_day);
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP INDEX IF EXISTS ""IX_notifications_dedup"";");
            migrationBuilder.Sql(@"ALTER TABLE notifications DROP COLUMN IF EXISTS notification_day;");
        }
    }
}

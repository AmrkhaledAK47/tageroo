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
            migrationBuilder.AddColumn<DateOnly>(
                name: "notification_day",
                table: "notifications",
                type: "date",
                nullable: false,
                computedColumnSql: "((created_at AT TIME ZONE 'UTC')::date)",
                stored: true);

            migrationBuilder.CreateIndex(
                name: "IX_notifications_dedup",
                table: "notifications",
                columns: new[] { "tenant_id", "user_id", "type", "entity_id", "notification_day" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_notifications_dedup",
                table: "notifications");

            migrationBuilder.DropColumn(
                name: "notification_day",
                table: "notifications");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TagerAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class EnforceGlobalChannelOwnership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1
                        FROM channels
                        WHERE deleted_at IS NULL
                        GROUP BY type, external_account_id
                        HAVING COUNT(*) > 1
                    ) THEN
                        RAISE EXCEPTION 'Cannot enforce global channel ownership: duplicate active provider accounts exist. Resolve duplicate channels before applying this migration.';
                    END IF;
                END
                $$;
                """);

            migrationBuilder.DropIndex(
                name: "IX_channels_tenant_type_external_account",
                table: "channels");

            migrationBuilder.CreateIndex(
                name: "UX_channels_type_external_account_active",
                table: "channels",
                columns: new[] { "type", "external_account_id" },
                unique: true,
                filter: "deleted_at IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_channels_type_external_account_active",
                table: "channels");

            migrationBuilder.CreateIndex(
                name: "IX_channels_tenant_type_external_account",
                table: "channels",
                columns: new[] { "tenant_id", "type", "external_account_id" },
                unique: true);
        }
    }
}

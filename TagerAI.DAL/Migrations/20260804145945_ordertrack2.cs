using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TagerAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ordertrack2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
        name: "order_trackings",
        columns: table => new
        {
            id = table.Column<Guid>(type: "uuid", nullable: false),
            order_id = table.Column<Guid>(type: "uuid", nullable: false),
            status = table.Column<string>(type: "integer", nullable: false, defaultValue: 0),
            created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
            created_by = table.Column<Guid>(type: "uuid", nullable: true),
            updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
            updated_by = table.Column<Guid>(type: "uuid", nullable: true)
        },
        constraints: table =>
        {
            table.PrimaryKey("pk_order_trackings", x => x.id);
        });

            migrationBuilder.CreateIndex(
                name: "ix_order_trackings_order_id",
                table: "order_trackings",
                column: "order_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "pk_order_trackings",
                table: "order_trackings");

            migrationBuilder.DropIndex(
                name: "ix_order_trackings_order_id",
                table: "order_trackings");

            migrationBuilder.DropColumn(
                name: "id",
                table: "order_trackings");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "order_trackings");

            migrationBuilder.DropColumn(
                name: "created_by",
                table: "order_trackings");

            migrationBuilder.DropColumn(
                name: "status",
                table: "order_trackings");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "order_trackings");

            migrationBuilder.DropColumn(
                name: "updated_by",
                table: "order_trackings");

            migrationBuilder.RenameTable(
                name: "order_trackings",
                newName: "OrderTracking");

            migrationBuilder.RenameColumn(
                name: "order_id",
                table: "OrderTracking",
                newName: "OrderId");

            migrationBuilder.AlterColumn<Guid>(
                name: "OrderId",
                table: "OrderTracking",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");
        }
    }
}

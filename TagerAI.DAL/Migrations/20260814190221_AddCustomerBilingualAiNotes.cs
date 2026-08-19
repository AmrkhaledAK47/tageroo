using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TagerAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerBilingualAiNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "notes_ar",
                table: "customers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "notes_en",
                table: "customers",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "id",
                keyValue: new Guid("04c79c52-95c2-674e-c0eb-341b17ba01d6"),
                columns: new[] { "notes_ar", "notes_en" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "id",
                keyValue: new Guid("29194b87-6255-5598-7265-b56a1871d5ce"),
                columns: new[] { "notes_ar", "notes_en" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "id",
                keyValue: new Guid("33ae2ee3-c098-260f-0b96-fde13fffaf57"),
                columns: new[] { "notes_ar", "notes_en" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "id",
                keyValue: new Guid("8a86732a-57b8-b18d-11d7-b332d2eadcb3"),
                columns: new[] { "notes_ar", "notes_en" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "id",
                keyValue: new Guid("de1110bc-e553-890a-d226-13b89c26a45d"),
                columns: new[] { "notes_ar", "notes_en" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "id",
                keyValue: new Guid("e9651d81-18b8-941c-99b2-b1d122f4b3e7"),
                columns: new[] { "notes_ar", "notes_en" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "id",
                keyValue: new Guid("eb44e064-5d89-b95d-215c-5d61bc23e253"),
                columns: new[] { "notes_ar", "notes_en" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "id",
                keyValue: new Guid("f09028dc-c230-88f0-0738-91ac7ff09966"),
                columns: new[] { "notes_ar", "notes_en" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "id",
                keyValue: new Guid("f81d9d15-64a3-8d66-ff5c-743bc65da11e"),
                columns: new[] { "notes_ar", "notes_en" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "id",
                keyValue: new Guid("fdf32ef2-1240-0694-ab4d-6de382b27b98"),
                columns: new[] { "notes_ar", "notes_en" },
                values: new object[] { null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "notes_ar",
                table: "customers");

            migrationBuilder.DropColumn(
                name: "notes_en",
                table: "customers");
        }
    }
}

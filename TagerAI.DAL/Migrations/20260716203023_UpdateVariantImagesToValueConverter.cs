using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TagerAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateVariantImagesToValueConverter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "product_variants",
                keyColumn: "id",
                keyValue: new Guid("2b85b49f-fb0b-aeed-e643-5edad007ba76"),
                column: "images",
                value: "[{\"url\":\"https://cdn.tagerai.local/demo/black-dress-front.jpg\",\"is_primary\":true,\"sort_order\":0},{\"url\":\"https://cdn.tagerai.local/demo/black-dress-back.jpg\",\"is_primary\":false,\"sort_order\":1}]");

            migrationBuilder.UpdateData(
                table: "product_variants",
                keyColumn: "id",
                keyValue: new Guid("60e082d5-028b-a45e-ec88-022e443c12ae"),
                column: "images",
                value: "[{\"url\":\"https://cdn.tagerai.local/demo/red-dress.jpg\",\"is_primary\":true,\"sort_order\":0}]");

            migrationBuilder.UpdateData(
                table: "product_variants",
                keyColumn: "id",
                keyValue: new Guid("8d7ce364-f763-1488-e606-e8e58795eb5e"),
                column: "images",
                value: "[{\"url\":\"https://cdn.tagerai.local/demo/navy-abaya-front.jpg\",\"is_primary\":true,\"sort_order\":0},{\"url\":\"https://cdn.tagerai.local/demo/navy-abaya-back.jpg\",\"is_primary\":false,\"sort_order\":1}]");

            migrationBuilder.UpdateData(
                table: "product_variants",
                keyColumn: "id",
                keyValue: new Guid("ae759a4e-6ff5-50c4-519a-549f4ffb6465"),
                column: "images",
                value: "[{\"url\":\"https://cdn.tagerai.local/demo/grey-hoodie-front.jpg\",\"is_primary\":true,\"sort_order\":0},{\"url\":\"https://cdn.tagerai.local/demo/grey-hoodie-back.jpg\",\"is_primary\":false,\"sort_order\":1}]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "product_variants",
                keyColumn: "id",
                keyValue: new Guid("2b85b49f-fb0b-aeed-e643-5edad007ba76"),
                column: "images",
                value: "[{\"url\":\"https://cdn.tagerai.local/demo/black-dress-front.jpg\",\"is_primary\":true},{\"url\":\"https://cdn.tagerai.local/demo/black-dress-back.jpg\",\"is_primary\":false}]");

            migrationBuilder.UpdateData(
                table: "product_variants",
                keyColumn: "id",
                keyValue: new Guid("60e082d5-028b-a45e-ec88-022e443c12ae"),
                column: "images",
                value: "[{\"url\":\"https://cdn.tagerai.local/demo/red-dress.jpg\",\"is_primary\":true}]");

            migrationBuilder.UpdateData(
                table: "product_variants",
                keyColumn: "id",
                keyValue: new Guid("8d7ce364-f763-1488-e606-e8e58795eb5e"),
                column: "images",
                value: "[{\"url\":\"https://cdn.tagerai.local/demo/navy-abaya-front.jpg\",\"is_primary\":true},{\"url\":\"https://cdn.tagerai.local/demo/navy-abaya-back.jpg\",\"is_primary\":false}]");

            migrationBuilder.UpdateData(
                table: "product_variants",
                keyColumn: "id",
                keyValue: new Guid("ae759a4e-6ff5-50c4-519a-549f4ffb6465"),
                column: "images",
                value: "[{\"url\":\"https://cdn.tagerai.local/demo/grey-hoodie-front.jpg\",\"is_primary\":true},{\"url\":\"https://cdn.tagerai.local/demo/grey-hoodie-back.jpg\",\"is_primary\":false}]");
        }
    }
}

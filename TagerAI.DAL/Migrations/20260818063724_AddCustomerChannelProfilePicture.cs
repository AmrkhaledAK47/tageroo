using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TagerAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerChannelProfilePicture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "profile_picture_url",
                table: "customer_channels",
                type: "character varying(2048)",
                maxLength: 2048,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "customer_channels",
                keyColumn: "id",
                keyValue: new Guid("0d66026f-bb6b-0765-b400-9f2b0c294bf4"),
                column: "profile_picture_url",
                value: null);

            migrationBuilder.UpdateData(
                table: "customer_channels",
                keyColumn: "id",
                keyValue: new Guid("1423115b-42d5-4319-4a28-c00dbe15069a"),
                column: "profile_picture_url",
                value: null);

            migrationBuilder.UpdateData(
                table: "customer_channels",
                keyColumn: "id",
                keyValue: new Guid("3328da60-9f5a-2a6d-028f-f99afa5e69a1"),
                column: "profile_picture_url",
                value: null);

            migrationBuilder.UpdateData(
                table: "customer_channels",
                keyColumn: "id",
                keyValue: new Guid("5a5e1d45-0f85-f212-1f7a-a3cfa397837a"),
                column: "profile_picture_url",
                value: null);

            migrationBuilder.UpdateData(
                table: "customer_channels",
                keyColumn: "id",
                keyValue: new Guid("5fff0dd3-82d1-b8d9-9c59-7d670bc00e59"),
                column: "profile_picture_url",
                value: null);

            migrationBuilder.UpdateData(
                table: "customer_channels",
                keyColumn: "id",
                keyValue: new Guid("92b50e87-a785-f4b9-8a17-0f7c1550bf30"),
                column: "profile_picture_url",
                value: null);

            migrationBuilder.UpdateData(
                table: "customer_channels",
                keyColumn: "id",
                keyValue: new Guid("9bd8869e-615c-b2f6-efa7-a8329e3ae15c"),
                column: "profile_picture_url",
                value: null);

            migrationBuilder.UpdateData(
                table: "customer_channels",
                keyColumn: "id",
                keyValue: new Guid("b1621ac8-fd56-b951-87d3-b4dcee6a09f4"),
                column: "profile_picture_url",
                value: null);

            migrationBuilder.UpdateData(
                table: "customer_channels",
                keyColumn: "id",
                keyValue: new Guid("bb221583-6018-15d6-ff87-b62564712f41"),
                column: "profile_picture_url",
                value: null);

            migrationBuilder.UpdateData(
                table: "customer_channels",
                keyColumn: "id",
                keyValue: new Guid("f351c9bf-76ae-fcd8-3610-ddd703787b22"),
                column: "profile_picture_url",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "profile_picture_url",
                table: "customer_channels");
        }
    }
}

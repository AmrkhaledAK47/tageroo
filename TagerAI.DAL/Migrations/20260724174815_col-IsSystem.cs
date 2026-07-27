using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TagerAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class colIsSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_system",
                table: "conversation_tags",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            //migrationBuilder.UpdateData(
            //    table: "conversation_tags",
            //    keyColumn: "id",
            //    keyValue: new Guid("00d4167b-63c4-73ae-eee7-21fa903c8cbe"),
            //    columns: new string[0],
            //    values: new object[0]);

            //migrationBuilder.UpdateData(
            //    table: "conversation_tags",
            //    keyColumn: "id",
            //    keyValue: new Guid("104712c3-031b-1213-6da8-09f1f69d01be"),
            //    columns: new string[0],
            //    values: new object[0]);

            //migrationBuilder.UpdateData(
            //    table: "conversation_tags",
            //    keyColumn: "id",
            //    keyValue: new Guid("29110362-281a-0fa7-fd3f-2a1e8e34d793"),
            //    columns: new string[0],
            //    values: new object[0]);

            //migrationBuilder.UpdateData(
            //    table: "conversation_tags",
            //    keyColumn: "id",
            //    keyValue: new Guid("3c165f81-ab59-1648-6da7-2bd38ab1b911"),
            //    column: "is_system",
            //    value: true);

            //migrationBuilder.UpdateData(
            //    table: "conversation_tags",
            //    keyColumn: "id",
            //    keyValue: new Guid("e69d9294-1c89-58c9-1edc-9c5aee908131"),
            //    columns: new string[0],
            //    values: new object[0]);

            //migrationBuilder.UpdateData(
            //    table: "conversation_tags",
            //    keyColumn: "id",
            //    keyValue: new Guid("f9aa1f73-5377-c6db-3905-539d007fbea6"),
            //    column: "is_system",
            //    value: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_system",
                table: "conversation_tags");
        }
    }
}

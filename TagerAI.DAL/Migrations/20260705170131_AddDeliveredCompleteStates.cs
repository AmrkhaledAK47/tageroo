using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TagerAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddDeliveredCompleteStates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("018e9726-b334-03af-b727-6a823ab48d44"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("04ad55cd-11e3-5b9f-9a5d-a1808d3f42e4"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("0c00526f-8946-f9d8-7075-7eceb37a46aa"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("12a1542c-cbc2-c8b7-12ec-66100a1968ed"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("15d3c25a-ee56-ef02-6223-58291889a88f"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("1ba4dec1-415a-9f82-f4e2-f10e8a9b40ba"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("23ee1937-92a6-014e-7656-d4fdcb23bb4a"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("2521a905-2117-224c-fe06-f34d7fc23433"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("2ed7f90b-119c-26f2-f5c9-af24069e95ad"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("33bc98cb-88eb-41d2-45d8-b7679f8b0c8e"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("46b0a0f6-eec1-aba6-500b-be0b508adf02"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("47a82717-5cf9-bea7-52dd-fab20cbce6f3"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("4b8f111b-5e05-3c01-8bde-94f03e40c428"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("51e4a343-6307-b400-627c-7d27c3942039"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("58749a0f-9bee-5a59-34c8-690efec225fc"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("671dd84e-70b3-6333-96f5-fa722a236690"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("69a34eae-fec4-bb13-b4b0-7dc037944a61"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("7212280d-15cc-f633-3e9c-b582213e8d7b"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("76b5d479-7534-dfed-4a39-4fb8f0296b55"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("77ae025d-66dc-96d0-ad5d-3e8e11140371"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("80b65f33-6210-9d41-7558-9fdc71b721ce"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("85e38785-bb21-92b5-80be-a000e61d4371"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("8680f4e8-90ce-3554-2283-20a7fe58be65"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("a19712c9-46e4-ed16-2f3d-24f65cf24cc9"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("a6d7cc0d-cce1-f0aa-511e-83dd1825ebbc"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("a75c8d2a-153f-1b44-e9b6-56c2b64d8982"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("b2daac66-3b9e-506e-027c-9516c3f76a47"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("b5266577-e51f-a47a-bb28-557c1ec22225"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("b6096a2d-cf2b-49de-b5b9-6cc796ccb237"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("bde3351d-e238-3580-54a8-e6cc5cdd736d"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("be3e66ae-8deb-035b-a845-5cf5aa4956a8"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("c278c6b9-e17b-8e4c-32d0-52e18b760a13"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("ca6c5b83-08a6-d202-74c0-ba05f6c92f97"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("d2ca1e34-696d-1d09-91b0-e68863f9ddf8"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("d43a5707-0b51-99bf-7c1d-b95e7c31b973"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("d460cdca-c377-fad6-67d7-0f643983b251"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("d5eaaeba-076d-a84c-cea5-8bb0315b48b0"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("d661a7b6-f98a-5e37-ee10-eba50d44ec42"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("d93feb80-754f-e948-8175-0048a0e572f7"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("ee18896c-ed06-9b05-fc75-5e84cfb47ba0"));

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("07137c66-3846-147a-2983-761d7e66c470"),
                column: "note",
                value: "Order confirmed by agent.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("07c76240-cd6c-1b83-eecf-1d53ea33d0f2"),
                column: "note",
                value: "Order verified and confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("097e143f-3b71-89f9-02f0-64f20806d68e"),
                column: "note",
                value: "Order is fully packed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("0a631917-77fc-9657-5258-5b6838d4991b"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("0cb40763-ce83-dc7b-bdf3-b14f8c88482b"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("11b2a166-f2f0-5964-a4e5-992ee1178ee4"),
                column: "note",
                value: "Order verified and confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("154df155-a837-db4d-87f1-543e9d09db88"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("17cdc9b7-37e5-e4c7-1c8f-fa4ac1e133b4"),
                column: "note",
                value: "Preparing items.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("1f007d03-f2f6-54b0-b4c5-b731d6936b6e"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order confirmed.", "confirmed" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("1fd80650-1c3a-5b07-9c81-70ea4644e364"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("27e4f30c-28e9-f4fd-a7a4-e6105dc5eeb6"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order confirmed.", "confirmed" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("286aa4fc-e33a-4277-3723-491e3e39bc90"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("291df6c1-db08-6a3f-a083-97f00f40e21f"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("2b1d57fc-20f0-aa6b-b22c-e80ea6a6db95"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order cancelled as requested by customer.", "cancelled" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("319d89e4-bf12-8038-3f27-ce4842786e2b"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("35ab5f87-de73-f761-c924-015e30a4dd9b"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("39d9be60-e609-2385-b243-2deb5ddc6313"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("3ab17275-791b-4330-1a59-e95ef4dec835"),
                column: "note",
                value: "Order confirmed by agent.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("3ab326d6-a7cf-d9a9-1895-4e64b7e59b25"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order confirmed.", "confirmed" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("3c43eaef-9562-6a0c-c792-e67b76405daa"),
                column: "note",
                value: "Order verified and confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("459c081e-f2f4-0f02-c418-2d747bbe3fea"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("461606c8-6deb-1396-e1d9-3b4e352fb14f"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order cancelled as requested by customer.", "cancelled" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("46ee1ad3-3d78-8798-8c9e-90424940fca1"),
                column: "note",
                value: "Order sent to warehouse for preparation.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("4983e8dc-4296-2e80-1c6d-5b2af1d07d04"),
                column: "note",
                value: "Handed over to courier.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("4987b7ca-1326-54ec-8502-9f96fdf24b6c"),
                column: "note",
                value: "Preparing items.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("4ab89f4c-6644-0be0-503f-126d0d365f7e"),
                column: "note",
                value: "Preparing items.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("4b6937b8-cace-c5f0-7f04-63726b6fe63d"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("4f4a1aa5-70c1-d6d1-f2dd-3307ed361e5d"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("4f8cd63a-381f-afa8-6e0b-2b1b16c9db08"),
                column: "note",
                value: "Preparing items.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("536e6f42-e030-a1bb-849e-af6f63aa0c16"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("570b1307-7dd9-54d5-1b5f-5d609d533e47"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("5a203a9b-8f77-2697-27d3-bb901276669b"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("5ed458f4-b7c4-d94f-f3e8-7f0f69ca31f4"),
                column: "note",
                value: "Order sent to warehouse for preparation.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("65f36486-96f4-71f6-3056-b2855453d546"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("6a78588b-716b-5337-cefa-58a2366071af"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("6ab0a854-a88f-28e0-1589-1fa87cd02034"),
                column: "note",
                value: "Order confirmed by agent.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("6c4070d0-e2e6-ad89-898c-e7fc752748ab"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("6f5349d4-2064-2af7-c32d-416caeb59149"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order confirmed.", "confirmed" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("7339fe83-e201-79ba-8da5-94676cc3ef08"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("734fb311-1a65-55ec-ed65-5466caf374cf"),
                column: "note",
                value: "Order verified and confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("741f1248-5e2b-0a3e-6df4-5bf01a117a28"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order cancelled as requested by customer.", "cancelled" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("76c25110-9562-70bc-893a-830a921f8e23"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order cancelled as requested by customer.", "cancelled" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("79d8c670-ef6d-f04a-a96b-aeb8fb3f2a68"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order confirmed by agent.", "confirmed" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("7c347af1-e938-45fa-e261-d8ff6bbd9a2b"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order confirmed.", "confirmed" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("7d1d8b2e-009e-ed16-d885-59c3df1b4e66"),
                column: "note",
                value: "Preparing items.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("7e75a5ec-6a21-d278-ab96-faed8ffd3c86"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("7e847f5c-a32c-4377-2f2d-801ef3ae32e4"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("840a6f44-d99d-155e-9e9c-9f64c5bb5107"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("84ca0567-0aac-a333-2b19-7ff745effd37"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("8b011053-2aae-eb93-2ef8-0494854a934a"),
                column: "note",
                value: "Order sent to warehouse for preparation.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("8b9399b6-92ef-fc86-0aa8-46d284a3fded"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order confirmed by agent.", "confirmed" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("921b6a7c-7302-11e3-fc93-b2eca1e270f8"),
                column: "note",
                value: "Order confirmed by agent.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("969e0518-5735-aeea-f0b8-34c8d505d6c0"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("970de0bd-6717-024b-6822-d2fbe96fc2ac"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("979c4cf4-55a5-637c-63ae-6ad484cf0e68"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("98007784-fc04-4211-bdc8-ad19bb117762"),
                column: "note",
                value: "Handed over to courier.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("996bf4ef-d777-a99d-7481-e23f03b59c7a"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("9c29ef8d-bc14-d6ee-4fb1-c2a36eb8e00a"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order cancelled as requested by customer.", "cancelled" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("9c8c0d85-a4cf-4a8d-8e1b-700d745440be"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("9ee83542-8a56-6af5-ddc8-f188c19e9511"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order cancelled as requested by customer.", "cancelled" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("a0fdef12-9b09-ed90-eb97-654ebea7254f"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order cancelled as requested by customer.", "cancelled" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("a17aa1c0-c653-d532-d594-2261e989cce9"),
                column: "note",
                value: "Order sent to warehouse for preparation.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("a6b94eea-8a72-02c7-0664-c2e3a60623c4"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("a8f26193-4f46-02a8-375b-81eeab04164e"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("acd2ec54-9e80-d642-1969-5f18da977d5f"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order confirmed.", "confirmed" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("afa8d9c3-a85f-4612-69c0-4ac21cc547e6"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("b232de26-8d2b-ccde-e3e2-3fa18c105f5b"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("b2e5200b-c037-48c9-2a6a-82ebb7d01634"),
                column: "note",
                value: "Preparing items.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("b8dd15d9-df2b-55df-2c29-399bc5dca4d9"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("be444db9-db8e-5fab-0392-ffb1d6b2335d"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("c5190756-de99-0d66-cddd-758fa4b0365f"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("c7df33f8-cad2-2bf3-18f4-b41d32de9b62"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("d1926dab-19db-0eb3-b8ef-82f8acc8b37d"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order confirmed.", "confirmed" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("d4f78eda-11c6-7494-e7ad-fe251d248aae"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("dcbcfda3-69c5-5f0d-184e-4f6367abf9cd"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("df156f57-4568-ad2e-aae5-6961196ebf46"),
                column: "note",
                value: "Order is fully packed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("dfbeb49e-9ef7-aff3-b4b5-3a5863a0acd4"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("e12ab345-a48a-9681-f801-e4bd34a5e41f"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order confirmed.", "confirmed" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("e3b87c2a-589a-19b3-d130-531859b20c3e"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("e414c7be-8aaa-7632-7690-f941483b1322"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("f6b90518-b8ab-d847-e63a-7dee53c65e03"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("f8e1f717-9be7-0c65-e728-ac85311bc85b"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order cancelled as requested by customer.", "cancelled" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("fa06e2e4-b025-3cc8-2e08-c2365450c607"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("fc67e3b6-c0cd-2df4-2f5d-56844d1f5ca7"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.InsertData(
                table: "order_status_history",
                columns: new[] { "id", "changed_by", "created_at", "from_status", "note", "order_id", "tenant_id", "to_status" },
                values: new object[,]
                {
                    { new Guid("06b35c5a-ff7f-5444-e122-a9708be6d995"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 21, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier. Tracking number generated.", new Guid("c0901983-607e-97a5-2430-318cec49344e"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "shipped" },
                    { new Guid("07626542-70cf-9703-03e0-43bc2acbe425"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 23, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", "Order finalized and completed.", new Guid("d1f52bb6-93e7-4652-81e7-cbd6aa6244df"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "complete" },
                    { new Guid("0c4f4f91-7769-27d3-d8f6-0e2a92700bda"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 1, 19, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("0a624a1c-4258-9d02-2b08-150c59a498a3"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "preparing" },
                    { new Guid("10899915-04b5-24d7-7946-cdd488e7935a"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 1, 6, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier.", new Guid("918cce4a-b2f1-dd54-040a-720f739c15b5"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "shipped" },
                    { new Guid("1196c138-6c21-242b-6907-4c35d1e3900e"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 1, 22, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("d674eeb2-ada7-ca5b-2c3b-120f1f971972"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "delivered" },
                    { new Guid("13fccc4c-8aa6-809a-3c4d-8fd6f2b13d41"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 23, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("d2ed173c-ed91-1b57-6b3a-afe2d57ab9a0"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "delivered" },
                    { new Guid("1842eaa3-9037-312a-d004-439839e99165"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 2, 6, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("f93d29d0-fd04-a236-02e1-82e5f8e2d5f3"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "delivered" },
                    { new Guid("184c0b4b-02e2-bcde-d34b-252a062f2b44"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 6, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", "Order confirmed.", new Guid("f37e8822-019a-4689-f118-c817e147e4c6"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "confirmed" },
                    { new Guid("18af01f1-d202-19c6-e588-ad4e26073cb8"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 1, 14, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("bf3205d2-5076-2ef5-a997-210805c2a1d7"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "delivered" },
                    { new Guid("193662c5-a1c2-8add-13a4-782f77a9bc4b"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 1, 11, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("af7415f7-52f2-433e-241b-179c1722e191"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "preparing" },
                    { new Guid("1b5413d9-bc69-835b-3acf-4584a3a80c92"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 2, 15, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", "Order finalized and completed.", new Guid("5b0679f8-e1de-938a-5b5c-01efe0303198"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "complete" },
                    { new Guid("1c9d09c6-2795-1aff-fe65-c5d25246636e"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 15, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", "Order finalized and completed.", new Guid("14e80452-991e-c866-3866-4c3490ad8946"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "complete" },
                    { new Guid("1e369ef4-f339-5190-04bd-c86a727e9dba"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 2, 15, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("5b0679f8-e1de-938a-5b5c-01efe0303198"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "delivered" },
                    { new Guid("21c5a8ad-0503-4502-5b39-679d4ca42f29"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 2, 14, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("dcbece3f-621b-0538-e8d1-c9e93a0858df"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "delivered" },
                    { new Guid("2587b300-ef9c-d927-9c0b-bfd93a2af477"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 2, 14, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("1d8dbfd8-35cb-ba6e-506d-c3f1f8c7a8f4"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("31b45bc7-a707-f78e-a55a-46acaaf49889"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 1, 5, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("3491f8fc-04a6-b662-2c53-79f99b9ced5f"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "preparing" },
                    { new Guid("32325cf3-8b6f-0ac6-1b5b-27fe2a0fed5d"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 21, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier. Tracking number generated.", new Guid("9945de1b-da56-2e2c-b1ba-5bd2a824e91c"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "shipped" },
                    { new Guid("341babf6-7dbf-77aa-15d3-5b5661e90a78"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 2, 6, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", "Order confirmed.", new Guid("06ebff82-6b6e-7eff-06e3-72e697cef7a3"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "confirmed" },
                    { new Guid("3640a19f-ba7a-f30e-c1ce-b27b506352e5"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 12, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("78a291cf-cb51-92c7-7f03-5353a24bf8de"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("3b0f66ca-e720-ecc4-4e9a-8b72b7d6bcb8"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 2, 6, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("15ec2b9a-0c91-b9bf-a460-1b90e200b494"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "preparing" },
                    { new Guid("3cb7feb2-3030-e89a-b693-d947ff48d9f4"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 14, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("2446fc80-e953-07c4-fed5-fdbe177d3fa9"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("40d1b963-0f2c-81d7-70f2-383e331697a5"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 2, 5, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("f93d29d0-fd04-a236-02e1-82e5f8e2d5f3"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "preparing" },
                    { new Guid("41a4dea9-6cba-8339-2e06-fc8620297f60"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 12, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("001d5e55-ceb8-017a-9ddd-9789e6d19dd4"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "preparing" },
                    { new Guid("456a40a3-1e7c-497b-3921-52ade0f7c24a"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 2, 12, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", "Order confirmed.", new Guid("afa62152-eaa1-da9e-975e-aab354782776"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "confirmed" },
                    { new Guid("49e360c6-f25f-3264-4566-32ff2b162001"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 1, 22, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier.", new Guid("d674eeb2-ada7-ca5b-2c3b-120f1f971972"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "shipped" },
                    { new Guid("4b731905-f1e1-036b-7999-e43303fdb7dc"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 12, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", "Order confirmed.", new Guid("78a291cf-cb51-92c7-7f03-5353a24bf8de"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "confirmed" },
                    { new Guid("4e537a32-74c3-08f9-f738-10a1641c608e"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 2, 12, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", "Order confirmed.", new Guid("63167d09-770d-20e0-9ebf-48050dab2406"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "confirmed" },
                    { new Guid("4f067f23-23ce-9973-847e-5b804ec366d8"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 6, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("f37e8822-019a-4689-f118-c817e147e4c6"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("4f679ec2-8e31-eb5c-c2da-f0c92bc771d0"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 1, 11, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order packed and ready for carrier.", new Guid("a85e5145-8315-5786-7e16-06ab2e46ea6d"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("5239f922-20d3-9356-23d7-d5a5043b4c10"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 23, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", "Order finalized and completed.", new Guid("d2ed173c-ed91-1b57-6b3a-afe2d57ab9a0"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "complete" },
                    { new Guid("55e5066f-5813-0c18-1b2b-e107f66cc04e"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 1, 22, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier.", new Guid("99e439d2-ecb2-a9b6-6699-11af7fe3ca09"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "shipped" },
                    { new Guid("55fa5ba4-37eb-03f0-8926-8d445bcf7ea9"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 2, 13, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("dcbece3f-621b-0538-e8d1-c9e93a0858df"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "preparing" },
                    { new Guid("575bd234-f822-1a88-068d-a7ff981b1a9c"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 20, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("c0901983-607e-97a5-2430-318cec49344e"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("578eff64-1397-e72d-b4c0-6a9c1a7819b5"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 2, 7, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", "Order finalized and completed.", new Guid("06ebff82-6b6e-7eff-06e3-72e697cef7a3"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "complete" },
                    { new Guid("5aaf841e-b112-dd39-52e0-b98982196a44"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 2, 6, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("5e543d3a-ea2a-a2d8-161d-4f55887e4cfa"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "delivered" },
                    { new Guid("5ad27a8a-41ee-a648-c1d0-8fc3f8aecdbd"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 2, 12, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("63167d09-770d-20e0-9ebf-48050dab2406"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("5b0a8979-11e7-aa1f-0704-7f850f027566"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 2, 7, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier.", new Guid("06ebff82-6b6e-7eff-06e3-72e697cef7a3"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "shipped" },
                    { new Guid("5d79e2bd-d44c-acdb-b6e7-ac7d84afd38f"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 1, 19, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("ef8d889e-eee1-bd39-53ac-e51560a26a95"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "preparing" },
                    { new Guid("5db419df-2995-b03c-74fb-94237c0222ac"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 1, 11, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order packed and ready for carrier.", new Guid("af7415f7-52f2-433e-241b-179c1722e191"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("5e01eccb-194b-6e16-92d7-dbcf4996bcb6"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 2, 12, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("63167d09-770d-20e0-9ebf-48050dab2406"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "preparing" },
                    { new Guid("61ddd036-0ea4-cfbf-6cdd-089e40864916"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 12, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("78a291cf-cb51-92c7-7f03-5353a24bf8de"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "preparing" },
                    { new Guid("637126f1-b88c-bc7b-72ed-949796538a1a"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 2, 11, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("6d987aea-2fe3-16a7-fed3-c8af2791b4fa"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "preparing" },
                    { new Guid("66c0c25d-a011-dd9a-63ea-7f68a9a0ed90"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 1, 5, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("3491f8fc-04a6-b662-2c53-79f99b9ced5f"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("6f3a4d05-46a5-8533-10d5-6976d5adb699"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 18, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Order sent to warehouse for preparation.", new Guid("ccd40b4a-a7d7-35f4-92fd-6c38fb5fc8b6"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "preparing" },
                    { new Guid("6f6e8d02-6db7-732b-9338-18db7838e9b6"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 2, 15, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier.", new Guid("5b0679f8-e1de-938a-5b5c-01efe0303198"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "shipped" },
                    { new Guid("712e0028-7aa5-2fcd-83e2-6dd6a814e1de"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 7, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier.", new Guid("f37e8822-019a-4689-f118-c817e147e4c6"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "shipped" },
                    { new Guid("7289971d-32fd-d971-227f-d285d2b005e0"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 13, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier. Tracking number generated.", new Guid("001d5e55-ceb8-017a-9ddd-9789e6d19dd4"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "shipped" },
                    { new Guid("74d5133a-c028-6ad6-993e-fc296b7e4772"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 2, 7, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("15ec2b9a-0c91-b9bf-a460-1b90e200b494"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "delivered" },
                    { new Guid("7ac4d807-75aa-06fe-0d38-4586b8fb2714"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 1, 13, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("09d55878-6c67-fc8f-099f-40f75c8b8ca0"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("7af04662-67f5-7c40-4ef2-3763dfed9b45"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 2, 7, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", "Order finalized and completed.", new Guid("15ec2b9a-0c91-b9bf-a460-1b90e200b494"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "complete" },
                    { new Guid("7f019bfd-a714-8a72-83c3-04eb2e670e8a"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 7, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", "Order finalized and completed.", new Guid("f37e8822-019a-4689-f118-c817e147e4c6"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "complete" },
                    { new Guid("7fc6c0dd-d1cc-1d45-7771-c85fa6849b99"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 2, 5, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("5e543d3a-ea2a-a2d8-161d-4f55887e4cfa"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("8211f434-6fa0-2c25-712d-1b1f264c092f"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 2, 5, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("f93d29d0-fd04-a236-02e1-82e5f8e2d5f3"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("86a82844-4f0d-9910-c97b-1a73a8062062"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 1, 19, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order packed and ready for carrier.", new Guid("0a624a1c-4258-9d02-2b08-150c59a498a3"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("86f557ff-47d3-2da3-89fc-af09b24b2383"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 7, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("d9a5deca-dee9-29c6-f970-47d8e33a31be"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "delivered" },
                    { new Guid("8c17fc09-1f05-ee5c-1ee6-5e5f0a47530e"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 12, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", "Order confirmed.", new Guid("001d5e55-ceb8-017a-9ddd-9789e6d19dd4"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "confirmed" },
                    { new Guid("8cc19922-6110-fdc1-17b1-b05d54c89f04"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 14, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("14e80452-991e-c866-3866-4c3490ad8946"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("8f79fe42-f76c-8db3-1810-75e7175857dd"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 2, 14, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier.", new Guid("ffed9870-0a24-abd7-5a1a-edecfae9d5a9"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "shipped" },
                    { new Guid("9308b8f7-645d-72f0-3714-e0991f724519"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 1, 6, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("3491f8fc-04a6-b662-2c53-79f99b9ced5f"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "delivered" },
                    { new Guid("938a76a9-99b0-561e-d154-4272dafd7f20"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 2, 15, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("1d8dbfd8-35cb-ba6e-506d-c3f1f8c7a8f4"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "delivered" },
                    { new Guid("93ae2c23-a52e-8da0-7fd1-06f749ac4e51"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 7, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier.", new Guid("d9a5deca-dee9-29c6-f970-47d8e33a31be"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "shipped" },
                    { new Guid("954bdc3f-d53b-3ede-8f25-960aa3258fef"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 20, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("9945de1b-da56-2e2c-b1ba-5bd2a824e91c"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("9573f6e7-257f-713b-fa5a-2756ef48e32e"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 15, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("2446fc80-e953-07c4-fed5-fdbe177d3fa9"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "delivered" },
                    { new Guid("9847d784-05f9-6eca-b845-cff25dee3d39"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 18, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Order sent to warehouse for preparation.", new Guid("6e31136c-3cbc-f4f0-726e-faf16cd0735c"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "preparing" },
                    { new Guid("9bf83e13-475b-4c42-62fa-5994910484e9"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 2, 6, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("15ec2b9a-0c91-b9bf-a460-1b90e200b494"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("9f9062c3-d8ce-a7db-2fc6-8a1dab3de4d0"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 23, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("d1f52bb6-93e7-4652-81e7-cbd6aa6244df"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "delivered" },
                    { new Guid("a2699fdc-d494-8ac6-f816-06cc06bc1ec4"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 7, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("f37e8822-019a-4689-f118-c817e147e4c6"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "delivered" },
                    { new Guid("a2d74b2a-815c-367f-c868-3a8f563a819a"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 1, 13, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("bf3205d2-5076-2ef5-a997-210805c2a1d7"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "preparing" },
                    { new Guid("a3352132-8f8f-3571-5c2f-ba011894ad2c"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 2, 6, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("06ebff82-6b6e-7eff-06e3-72e697cef7a3"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("a4f89704-adee-2933-46a6-dea89276fb8e"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 18, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", "Order verified and confirmed.", new Guid("ccd40b4a-a7d7-35f4-92fd-6c38fb5fc8b6"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "confirmed" },
                    { new Guid("a6844950-796a-8e72-d586-56f710bade45"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 13, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier. Tracking number generated.", new Guid("78a291cf-cb51-92c7-7f03-5353a24bf8de"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "shipped" },
                    { new Guid("a789c5df-8224-58cb-5df5-c99aeb06a9b0"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 2, 14, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("5b0679f8-e1de-938a-5b5c-01efe0303198"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("ab3bd772-f9e0-6745-3ace-3226b4e1c7d4"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 15, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("14e80452-991e-c866-3866-4c3490ad8946"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "delivered" },
                    { new Guid("b28b92f7-7111-e4a3-2c4c-5e44ce3ba8b0"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 2, 13, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier. Tracking number generated.", new Guid("afa62152-eaa1-da9e-975e-aab354782776"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "shipped" },
                    { new Guid("b5f6aa91-8361-12ab-0dde-f808018a8108"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 2, 7, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("06ebff82-6b6e-7eff-06e3-72e697cef7a3"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "delivered" },
                    { new Guid("b654e416-96c6-d40d-3a5f-5594fd576264"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 2, 6, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("06ebff82-6b6e-7eff-06e3-72e697cef7a3"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "preparing" },
                    { new Guid("b8742aa0-908e-6634-67b5-b7b8b1dacc8f"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 1, 11, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("a85e5145-8315-5786-7e16-06ab2e46ea6d"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "preparing" },
                    { new Guid("b8f68a6f-91f1-9432-69bc-f2ea14669e5e"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 2, 5, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("5e543d3a-ea2a-a2d8-161d-4f55887e4cfa"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "preparing" },
                    { new Guid("bc8066b6-e42f-f4cf-7e45-5c4ddf56b42c"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 1, 14, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier.", new Guid("bf3205d2-5076-2ef5-a997-210805c2a1d7"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "shipped" },
                    { new Guid("bcfe4f59-a4aa-312a-f3b1-77bb8f2a6d04"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 12, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("001d5e55-ceb8-017a-9ddd-9789e6d19dd4"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("bd0a5abd-6ec6-b13b-df99-3c7d27efced5"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 15, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier.", new Guid("2446fc80-e953-07c4-fed5-fdbe177d3fa9"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "shipped" },
                    { new Guid("bf1c43a6-9afa-cd6d-fb81-87b524f0d840"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 1, 13, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("bf3205d2-5076-2ef5-a997-210805c2a1d7"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("c13ab6cd-35ee-2ddc-b913-263b87993ac1"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 2, 12, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("afa62152-eaa1-da9e-975e-aab354782776"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "preparing" },
                    { new Guid("c4a79682-1dd4-f680-db82-9f1e3e220ab3"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 1, 5, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("918cce4a-b2f1-dd54-040a-720f739c15b5"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("c59844d3-de61-dc5b-4e60-5eec3e61d699"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 2, 13, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("dcbece3f-621b-0538-e8d1-c9e93a0858df"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("c623fd80-6fe6-8d1d-9d32-e79a48d81718"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 6, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("d9a5deca-dee9-29c6-f970-47d8e33a31be"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("c951a8e2-8ee9-be1a-eddf-6bef81659927"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 1, 6, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier.", new Guid("3491f8fc-04a6-b662-2c53-79f99b9ced5f"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "shipped" },
                    { new Guid("ca98cf19-7106-085c-0d7b-14caa1c372b3"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 2, 13, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier. Tracking number generated.", new Guid("63167d09-770d-20e0-9ebf-48050dab2406"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "shipped" },
                    { new Guid("cba34107-90e7-4a10-433d-a0046ab00672"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 1, 19, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order packed and ready for carrier.", new Guid("ef8d889e-eee1-bd39-53ac-e51560a26a95"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("cc58d812-f034-f910-f844-e40fef5838e6"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 6, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("d9a5deca-dee9-29c6-f970-47d8e33a31be"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "preparing" },
                    { new Guid("ccebac55-47c9-dbf3-2cc6-d40aedd8c3ba"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 6, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("f37e8822-019a-4689-f118-c817e147e4c6"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "preparing" },
                    { new Guid("cebff154-92e5-ace3-3957-66cbcef822ec"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 7, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", "Order finalized and completed.", new Guid("d9a5deca-dee9-29c6-f970-47d8e33a31be"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "complete" },
                    { new Guid("d2066ace-8f89-ca9c-bb00-d2b422593d08"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 1, 5, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("918cce4a-b2f1-dd54-040a-720f739c15b5"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "preparing" },
                    { new Guid("d6586fbe-28a5-219c-7797-cecc4d7e6cdd"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 2, 14, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("ffed9870-0a24-abd7-5a1a-edecfae9d5a9"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "delivered" },
                    { new Guid("d673847b-3cac-38f9-df76-5f302878b07c"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 1, 22, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("99e439d2-ecb2-a9b6-6699-11af7fe3ca09"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "delivered" },
                    { new Guid("d7e763c3-c418-cc75-fa5c-f3fe047fe094"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 2, 13, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("ffed9870-0a24-abd7-5a1a-edecfae9d5a9"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "preparing" },
                    { new Guid("d97d9e6c-0d17-506f-3b78-75ee4583ed87"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 2, 13, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("ffed9870-0a24-abd7-5a1a-edecfae9d5a9"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("de6756dc-2a52-26c1-6d8f-135d92ab6bef"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 1, 14, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier.", new Guid("09d55878-6c67-fc8f-099f-40f75c8b8ca0"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "shipped" },
                    { new Guid("dea35a2d-1dff-bc10-14f3-417ed282b966"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 1, 13, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("09d55878-6c67-fc8f-099f-40f75c8b8ca0"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "preparing" },
                    { new Guid("dfea0ddf-7951-44cb-4e30-23c8fb888473"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 2, 14, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier.", new Guid("dcbece3f-621b-0538-e8d1-c9e93a0858df"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "shipped" },
                    { new Guid("dffde6c1-b6e7-b893-e080-a3db8253fdb5"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 18, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", "Order verified and confirmed.", new Guid("6e31136c-3cbc-f4f0-726e-faf16cd0735c"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "confirmed" },
                    { new Guid("e14b6e2a-e33a-fb7a-7fd4-972658059d43"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 2, 6, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier.", new Guid("5e543d3a-ea2a-a2d8-161d-4f55887e4cfa"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "shipped" },
                    { new Guid("e3263a84-9bfb-5373-5a71-e998f8f2d88c"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 15, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", "Order finalized and completed.", new Guid("2446fc80-e953-07c4-fed5-fdbe177d3fa9"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "complete" },
                    { new Guid("e79a59c9-8fa9-66af-daf7-23693a84ac5e"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 1, 6, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("918cce4a-b2f1-dd54-040a-720f739c15b5"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "delivered" },
                    { new Guid("e9216296-7017-e21b-ac61-0394f844c29d"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 2, 11, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order packed and ready for carrier.", new Guid("b931f1e9-42ab-afbb-d48f-eb03ee196450"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("e9c53d16-02ac-b85e-53ad-b9f146fbf83a"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 1, 14, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped", "Package delivered to customer.", new Guid("09d55878-6c67-fc8f-099f-40f75c8b8ca0"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "delivered" },
                    { new Guid("ea38a341-aa57-175d-5da9-73db7e7cab36"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 6, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", "Order confirmed.", new Guid("d9a5deca-dee9-29c6-f970-47d8e33a31be"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "confirmed" },
                    { new Guid("ec1076fa-5a1e-4a64-3ced-a514e3c79faf"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 15, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier.", new Guid("14e80452-991e-c866-3866-4c3490ad8946"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "shipped" },
                    { new Guid("ee1ffffd-0ee3-0e83-8295-292df040d6e3"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 2, 6, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier.", new Guid("f93d29d0-fd04-a236-02e1-82e5f8e2d5f3"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "shipped" },
                    { new Guid("f1c2e738-a61f-b408-5783-cd828eb4a83d"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 2, 7, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier.", new Guid("15ec2b9a-0c91-b9bf-a460-1b90e200b494"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "shipped" },
                    { new Guid("f278b478-b1e4-3fef-5736-a55dbbfba9d8"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 2, 15, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "delivered", "Order finalized and completed.", new Guid("1d8dbfd8-35cb-ba6e-506d-c3f1f8c7a8f4"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "complete" },
                    { new Guid("f5eca07a-b535-c30f-8f30-438848664d65"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 2, 15, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier.", new Guid("1d8dbfd8-35cb-ba6e-506d-c3f1f8c7a8f4"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "shipped" },
                    { new Guid("f665a4db-6ef5-2611-5f70-9c9e317291ac"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 2, 12, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("afa62152-eaa1-da9e-975e-aab354782776"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("fc5f6625-6f49-795f-51e1-cb28d84c763e"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 2, 11, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("b931f1e9-42ab-afbb-d48f-eb03ee196450"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "preparing" },
                    { new Guid("fc85c7cb-766e-7cef-b35f-3c03855c81ec"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 2, 11, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order packed and ready for carrier.", new Guid("6d987aea-2fe3-16a7-fed3-c8af2791b4fa"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("fcf32839-4dda-9fde-3667-197cdd1896fd"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 2, 6, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", "Order confirmed.", new Guid("15ec2b9a-0c91-b9bf-a460-1b90e200b494"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "confirmed" }
                });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("000a759e-3018-b0a6-bbab-4332b2348651"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { false, null, "received" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("001d5e55-ceb8-017a-9ddd-9789e6d19dd4"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { true, new DateTimeOffset(new DateTime(2026, 1, 1, 2, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("04864a26-40a3-dc69-f7b8-6b83ac89b9d7"),
                column: "current_state",
                value: "confirmed");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("05b9169a-bf19-a0d4-2744-ff652b7ff641"),
                column: "current_state",
                value: "confirmed");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("06ebff82-6b6e-7eff-06e3-72e697cef7a3"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { true, new DateTimeOffset(new DateTime(2026, 1, 1, 5, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "complete" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("09d55878-6c67-fc8f-099f-40f75c8b8ca0"),
                column: "current_state",
                value: "delivered");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("0a624a1c-4258-9d02-2b08-150c59a498a3"),
                column: "current_state",
                value: "ready");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("0ab55d22-4299-11e9-0817-c022097ca7ad"),
                column: "current_state",
                value: "cancelled");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("0fc5812d-da53-d8c4-6213-60da49757726"),
                column: "current_state",
                value: "cancelled");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("14e80452-991e-c866-3866-4c3490ad8946"),
                column: "current_state",
                value: "complete");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("15ec2b9a-0c91-b9bf-a460-1b90e200b494"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { true, new DateTimeOffset(new DateTime(2026, 1, 1, 5, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "complete" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("1d8dbfd8-35cb-ba6e-506d-c3f1f8c7a8f4"),
                column: "current_state",
                value: "complete");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("1ef17f50-f519-5f2b-e856-043b42343e13"),
                column: "current_state",
                value: "preparing");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("2446fc80-e953-07c4-fed5-fdbe177d3fa9"),
                column: "current_state",
                value: "complete");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("2e9691f1-6cf9-0511-3468-173c59533f58"),
                column: "current_state",
                value: "confirmed");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("3491f8fc-04a6-b662-2c53-79f99b9ced5f"),
                column: "current_state",
                value: "delivered");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("3dd92046-6053-d23f-3da1-db4f1729697f"),
                column: "current_state",
                value: "preparing");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("476caf48-854c-a494-a65a-3a73223b1d67"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { false, null, "received" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("4dbca382-812d-bdf4-4b4e-a7da709cd875"),
                column: "current_state",
                value: "preparing");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("52fec703-a30d-a8f1-0102-3fbfed21a877"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { false, null, "received" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("57e22560-3d67-030d-3d56-6429438452fc"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { false, null, "received" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("5b0679f8-e1de-938a-5b5c-01efe0303198"),
                column: "current_state",
                value: "complete");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("5e543d3a-ea2a-a2d8-161d-4f55887e4cfa"),
                column: "current_state",
                value: "delivered");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("63167d09-770d-20e0-9ebf-48050dab2406"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { true, new DateTimeOffset(new DateTime(2026, 1, 1, 6, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("65fbc893-1d32-593d-4ffd-26eb13a08c62"),
                column: "current_state",
                value: "cancelled");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("6d987aea-2fe3-16a7-fed3-c8af2791b4fa"),
                column: "current_state",
                value: "ready");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("6e31136c-3cbc-f4f0-726e-faf16cd0735c"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { true, new DateTimeOffset(new DateTime(2026, 1, 1, 3, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("7048e843-ecb5-e2fb-b620-7b483f78eca8"),
                column: "current_state",
                value: "confirmed");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("71758dd7-ceb5-4475-031f-08da8f00cc8c"),
                column: "current_state",
                value: "confirmed");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("78a291cf-cb51-92c7-7f03-5353a24bf8de"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { true, new DateTimeOffset(new DateTime(2026, 1, 1, 2, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("8fefdd70-577a-26f6-c65a-f23c9aa59150"),
                column: "current_state",
                value: "preparing");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("918cce4a-b2f1-dd54-040a-720f739c15b5"),
                column: "current_state",
                value: "delivered");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("91f44e97-528a-440a-dc70-6124c75bf9a9"),
                column: "current_state",
                value: "cancelled");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("9945de1b-da56-2e2c-b1ba-5bd2a824e91c"),
                column: "current_state",
                value: "shipped");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("99e439d2-ecb2-a9b6-6699-11af7fe3ca09"),
                column: "current_state",
                value: "delivered");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("a2603a98-46e9-6ac6-9356-4ed9c8673ecc"),
                column: "current_state",
                value: "cancelled");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("a85e5145-8315-5786-7e16-06ab2e46ea6d"),
                column: "current_state",
                value: "ready");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("aa98f507-e403-ddf8-6d95-cb01baa3c2f9"),
                column: "current_state",
                value: "confirmed");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("af7415f7-52f2-433e-241b-179c1722e191"),
                column: "current_state",
                value: "ready");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("afa62152-eaa1-da9e-975e-aab354782776"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { true, new DateTimeOffset(new DateTime(2026, 1, 1, 6, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("b931f1e9-42ab-afbb-d48f-eb03ee196450"),
                column: "current_state",
                value: "ready");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("bf3205d2-5076-2ef5-a997-210805c2a1d7"),
                column: "current_state",
                value: "delivered");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("c0901983-607e-97a5-2430-318cec49344e"),
                column: "current_state",
                value: "shipped");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("caa25865-a20f-ec46-7c37-01701192191c"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { false, null, "received" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("ccd40b4a-a7d7-35f4-92fd-6c38fb5fc8b6"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { true, new DateTimeOffset(new DateTime(2026, 1, 1, 3, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("d1f52bb6-93e7-4652-81e7-cbd6aa6244df"),
                column: "current_state",
                value: "complete");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("d2ed173c-ed91-1b57-6b3a-afe2d57ab9a0"),
                column: "current_state",
                value: "complete");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("d674eeb2-ada7-ca5b-2c3b-120f1f971972"),
                column: "current_state",
                value: "delivered");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("d9a5deca-dee9-29c6-f970-47d8e33a31be"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { true, new DateTimeOffset(new DateTime(2026, 1, 1, 1, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "complete" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("dba252c2-da41-9c90-e663-8db32f07b52d"),
                column: "current_state",
                value: "cancelled");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("dcbece3f-621b-0538-e8d1-c9e93a0858df"),
                column: "current_state",
                value: "delivered");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("e6e811a7-219f-6d5d-18f2-b37137ef9d62"),
                column: "current_state",
                value: "cancelled");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("ef8d889e-eee1-bd39-53ac-e51560a26a95"),
                column: "current_state",
                value: "ready");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("eff7dfc8-8493-0ad1-cb09-1e9afc09b22f"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { false, null, "received" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("f37e8822-019a-4689-f118-c817e147e4c6"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { true, new DateTimeOffset(new DateTime(2026, 1, 1, 1, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "complete" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("f93d29d0-fd04-a236-02e1-82e5f8e2d5f3"),
                column: "current_state",
                value: "delivered");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("fa302ec2-8fa7-68bb-f2be-b6a3ef79d3ef"),
                column: "current_state",
                value: "cancelled");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("ffed9870-0a24-abd7-5a1a-edecfae9d5a9"),
                column: "current_state",
                value: "delivered");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("06b35c5a-ff7f-5444-e122-a9708be6d995"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("07626542-70cf-9703-03e0-43bc2acbe425"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("0c4f4f91-7769-27d3-d8f6-0e2a92700bda"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("10899915-04b5-24d7-7946-cdd488e7935a"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("1196c138-6c21-242b-6907-4c35d1e3900e"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("13fccc4c-8aa6-809a-3c4d-8fd6f2b13d41"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("1842eaa3-9037-312a-d004-439839e99165"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("184c0b4b-02e2-bcde-d34b-252a062f2b44"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("18af01f1-d202-19c6-e588-ad4e26073cb8"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("193662c5-a1c2-8add-13a4-782f77a9bc4b"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("1b5413d9-bc69-835b-3acf-4584a3a80c92"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("1c9d09c6-2795-1aff-fe65-c5d25246636e"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("1e369ef4-f339-5190-04bd-c86a727e9dba"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("21c5a8ad-0503-4502-5b39-679d4ca42f29"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("2587b300-ef9c-d927-9c0b-bfd93a2af477"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("31b45bc7-a707-f78e-a55a-46acaaf49889"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("32325cf3-8b6f-0ac6-1b5b-27fe2a0fed5d"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("341babf6-7dbf-77aa-15d3-5b5661e90a78"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("3640a19f-ba7a-f30e-c1ce-b27b506352e5"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("3b0f66ca-e720-ecc4-4e9a-8b72b7d6bcb8"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("3cb7feb2-3030-e89a-b693-d947ff48d9f4"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("40d1b963-0f2c-81d7-70f2-383e331697a5"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("41a4dea9-6cba-8339-2e06-fc8620297f60"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("456a40a3-1e7c-497b-3921-52ade0f7c24a"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("49e360c6-f25f-3264-4566-32ff2b162001"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("4b731905-f1e1-036b-7999-e43303fdb7dc"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("4e537a32-74c3-08f9-f738-10a1641c608e"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("4f067f23-23ce-9973-847e-5b804ec366d8"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("4f679ec2-8e31-eb5c-c2da-f0c92bc771d0"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("5239f922-20d3-9356-23d7-d5a5043b4c10"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("55e5066f-5813-0c18-1b2b-e107f66cc04e"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("55fa5ba4-37eb-03f0-8926-8d445bcf7ea9"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("575bd234-f822-1a88-068d-a7ff981b1a9c"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("578eff64-1397-e72d-b4c0-6a9c1a7819b5"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("5aaf841e-b112-dd39-52e0-b98982196a44"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("5ad27a8a-41ee-a648-c1d0-8fc3f8aecdbd"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("5b0a8979-11e7-aa1f-0704-7f850f027566"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("5d79e2bd-d44c-acdb-b6e7-ac7d84afd38f"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("5db419df-2995-b03c-74fb-94237c0222ac"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("5e01eccb-194b-6e16-92d7-dbcf4996bcb6"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("61ddd036-0ea4-cfbf-6cdd-089e40864916"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("637126f1-b88c-bc7b-72ed-949796538a1a"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("66c0c25d-a011-dd9a-63ea-7f68a9a0ed90"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("6f3a4d05-46a5-8533-10d5-6976d5adb699"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("6f6e8d02-6db7-732b-9338-18db7838e9b6"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("712e0028-7aa5-2fcd-83e2-6dd6a814e1de"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("7289971d-32fd-d971-227f-d285d2b005e0"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("74d5133a-c028-6ad6-993e-fc296b7e4772"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("7ac4d807-75aa-06fe-0d38-4586b8fb2714"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("7af04662-67f5-7c40-4ef2-3763dfed9b45"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("7f019bfd-a714-8a72-83c3-04eb2e670e8a"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("7fc6c0dd-d1cc-1d45-7771-c85fa6849b99"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("8211f434-6fa0-2c25-712d-1b1f264c092f"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("86a82844-4f0d-9910-c97b-1a73a8062062"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("86f557ff-47d3-2da3-89fc-af09b24b2383"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("8c17fc09-1f05-ee5c-1ee6-5e5f0a47530e"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("8cc19922-6110-fdc1-17b1-b05d54c89f04"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("8f79fe42-f76c-8db3-1810-75e7175857dd"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("9308b8f7-645d-72f0-3714-e0991f724519"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("938a76a9-99b0-561e-d154-4272dafd7f20"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("93ae2c23-a52e-8da0-7fd1-06f749ac4e51"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("954bdc3f-d53b-3ede-8f25-960aa3258fef"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("9573f6e7-257f-713b-fa5a-2756ef48e32e"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("9847d784-05f9-6eca-b845-cff25dee3d39"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("9bf83e13-475b-4c42-62fa-5994910484e9"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("9f9062c3-d8ce-a7db-2fc6-8a1dab3de4d0"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("a2699fdc-d494-8ac6-f816-06cc06bc1ec4"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("a2d74b2a-815c-367f-c868-3a8f563a819a"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("a3352132-8f8f-3571-5c2f-ba011894ad2c"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("a4f89704-adee-2933-46a6-dea89276fb8e"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("a6844950-796a-8e72-d586-56f710bade45"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("a789c5df-8224-58cb-5df5-c99aeb06a9b0"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("ab3bd772-f9e0-6745-3ace-3226b4e1c7d4"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("b28b92f7-7111-e4a3-2c4c-5e44ce3ba8b0"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("b5f6aa91-8361-12ab-0dde-f808018a8108"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("b654e416-96c6-d40d-3a5f-5594fd576264"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("b8742aa0-908e-6634-67b5-b7b8b1dacc8f"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("b8f68a6f-91f1-9432-69bc-f2ea14669e5e"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("bc8066b6-e42f-f4cf-7e45-5c4ddf56b42c"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("bcfe4f59-a4aa-312a-f3b1-77bb8f2a6d04"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("bd0a5abd-6ec6-b13b-df99-3c7d27efced5"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("bf1c43a6-9afa-cd6d-fb81-87b524f0d840"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("c13ab6cd-35ee-2ddc-b913-263b87993ac1"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("c4a79682-1dd4-f680-db82-9f1e3e220ab3"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("c59844d3-de61-dc5b-4e60-5eec3e61d699"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("c623fd80-6fe6-8d1d-9d32-e79a48d81718"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("c951a8e2-8ee9-be1a-eddf-6bef81659927"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("ca98cf19-7106-085c-0d7b-14caa1c372b3"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("cba34107-90e7-4a10-433d-a0046ab00672"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("cc58d812-f034-f910-f844-e40fef5838e6"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("ccebac55-47c9-dbf3-2cc6-d40aedd8c3ba"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("cebff154-92e5-ace3-3957-66cbcef822ec"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("d2066ace-8f89-ca9c-bb00-d2b422593d08"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("d6586fbe-28a5-219c-7797-cecc4d7e6cdd"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("d673847b-3cac-38f9-df76-5f302878b07c"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("d7e763c3-c418-cc75-fa5c-f3fe047fe094"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("d97d9e6c-0d17-506f-3b78-75ee4583ed87"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("de6756dc-2a52-26c1-6d8f-135d92ab6bef"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("dea35a2d-1dff-bc10-14f3-417ed282b966"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("dfea0ddf-7951-44cb-4e30-23c8fb888473"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("dffde6c1-b6e7-b893-e080-a3db8253fdb5"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("e14b6e2a-e33a-fb7a-7fd4-972658059d43"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("e3263a84-9bfb-5373-5a71-e998f8f2d88c"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("e79a59c9-8fa9-66af-daf7-23693a84ac5e"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("e9216296-7017-e21b-ac61-0394f844c29d"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("e9c53d16-02ac-b85e-53ad-b9f146fbf83a"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("ea38a341-aa57-175d-5da9-73db7e7cab36"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("ec1076fa-5a1e-4a64-3ced-a514e3c79faf"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("ee1ffffd-0ee3-0e83-8295-292df040d6e3"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("f1c2e738-a61f-b408-5783-cd828eb4a83d"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("f278b478-b1e4-3fef-5736-a55dbbfba9d8"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("f5eca07a-b535-c30f-8f30-438848664d65"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("f665a4db-6ef5-2611-5f70-9c9e317291ac"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("fc5f6625-6f49-795f-51e1-cb28d84c763e"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("fc85c7cb-766e-7cef-b35f-3c03855c81ec"));

            migrationBuilder.DeleteData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("fcf32839-4dda-9fde-3667-197cdd1896fd"));

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("07137c66-3846-147a-2983-761d7e66c470"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("07c76240-cd6c-1b83-eecf-1d53ea33d0f2"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("097e143f-3b71-89f9-02f0-64f20806d68e"),
                column: "note",
                value: "Order packed and ready for carrier.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("0a631917-77fc-9657-5258-5b6838d4991b"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("0cb40763-ce83-dc7b-bdf3-b14f8c88482b"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("11b2a166-f2f0-5964-a4e5-992ee1178ee4"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("154df155-a837-db4d-87f1-543e9d09db88"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("17cdc9b7-37e5-e4c7-1c8f-fa4ac1e133b4"),
                column: "note",
                value: "Order sent to warehouse for preparation.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("1f007d03-f2f6-54b0-b4c5-b731d6936b6e"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order cancelled as requested by customer.", "cancelled" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("1fd80650-1c3a-5b07-9c81-70ea4644e364"),
                column: "note",
                value: "Order verified and confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("27e4f30c-28e9-f4fd-a7a4-e6105dc5eeb6"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order cancelled as requested by customer.", "cancelled" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("286aa4fc-e33a-4277-3723-491e3e39bc90"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("291df6c1-db08-6a3f-a083-97f00f40e21f"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("2b1d57fc-20f0-aa6b-b22c-e80ea6a6db95"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order confirmed by agent.", "confirmed" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("319d89e4-bf12-8038-3f27-ce4842786e2b"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("35ab5f87-de73-f761-c924-015e30a4dd9b"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("39d9be60-e609-2385-b243-2deb5ddc6313"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("3ab17275-791b-4330-1a59-e95ef4dec835"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("3ab326d6-a7cf-d9a9-1895-4e64b7e59b25"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order cancelled as requested by customer.", "cancelled" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("3c43eaef-9562-6a0c-c792-e67b76405daa"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("459c081e-f2f4-0f02-c418-2d747bbe3fea"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("461606c8-6deb-1396-e1d9-3b4e352fb14f"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order confirmed by agent.", "confirmed" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("46ee1ad3-3d78-8798-8c9e-90424940fca1"),
                column: "note",
                value: "Preparing items.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("4983e8dc-4296-2e80-1c6d-5b2af1d07d04"),
                column: "note",
                value: "Handed over to courier. Tracking number generated.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("4987b7ca-1326-54ec-8502-9f96fdf24b6c"),
                column: "note",
                value: "Order sent to warehouse for preparation.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("4ab89f4c-6644-0be0-503f-126d0d365f7e"),
                column: "note",
                value: "Order sent to warehouse for preparation.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("4b6937b8-cace-c5f0-7f04-63726b6fe63d"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("4f4a1aa5-70c1-d6d1-f2dd-3307ed361e5d"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("4f8cd63a-381f-afa8-6e0b-2b1b16c9db08"),
                column: "note",
                value: "Order sent to warehouse for preparation.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("536e6f42-e030-a1bb-849e-af6f63aa0c16"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("570b1307-7dd9-54d5-1b5f-5d609d533e47"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("5a203a9b-8f77-2697-27d3-bb901276669b"),
                column: "note",
                value: "Order verified and confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("5ed458f4-b7c4-d94f-f3e8-7f0f69ca31f4"),
                column: "note",
                value: "Preparing items.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("65f36486-96f4-71f6-3056-b2855453d546"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("6a78588b-716b-5337-cefa-58a2366071af"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("6ab0a854-a88f-28e0-1589-1fa87cd02034"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("6c4070d0-e2e6-ad89-898c-e7fc752748ab"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("6f5349d4-2064-2af7-c32d-416caeb59149"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order cancelled as requested by customer.", "cancelled" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("7339fe83-e201-79ba-8da5-94676cc3ef08"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("734fb311-1a65-55ec-ed65-5466caf374cf"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("741f1248-5e2b-0a3e-6df4-5bf01a117a28"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order confirmed.", "confirmed" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("76c25110-9562-70bc-893a-830a921f8e23"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order confirmed.", "confirmed" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("79d8c670-ef6d-f04a-a96b-aeb8fb3f2a68"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order cancelled as requested by customer.", "cancelled" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("7c347af1-e938-45fa-e261-d8ff6bbd9a2b"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order cancelled as requested by customer.", "cancelled" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("7d1d8b2e-009e-ed16-d885-59c3df1b4e66"),
                column: "note",
                value: "Order sent to warehouse for preparation.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("7e75a5ec-6a21-d278-ab96-faed8ffd3c86"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("7e847f5c-a32c-4377-2f2d-801ef3ae32e4"),
                column: "note",
                value: "Order verified and confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("840a6f44-d99d-155e-9e9c-9f64c5bb5107"),
                column: "note",
                value: "Order confirmed by agent.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("84ca0567-0aac-a333-2b19-7ff745effd37"),
                column: "note",
                value: "Order confirmed by agent.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("8b011053-2aae-eb93-2ef8-0494854a934a"),
                column: "note",
                value: "Preparing items.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("8b9399b6-92ef-fc86-0aa8-46d284a3fded"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order cancelled as requested by customer.", "cancelled" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("921b6a7c-7302-11e3-fc93-b2eca1e270f8"),
                column: "note",
                value: "Order confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("969e0518-5735-aeea-f0b8-34c8d505d6c0"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("970de0bd-6717-024b-6822-d2fbe96fc2ac"),
                column: "note",
                value: "Order confirmed by agent.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("979c4cf4-55a5-637c-63ae-6ad484cf0e68"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("98007784-fc04-4211-bdc8-ad19bb117762"),
                column: "note",
                value: "Handed over to courier. Tracking number generated.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("996bf4ef-d777-a99d-7481-e23f03b59c7a"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("9c29ef8d-bc14-d6ee-4fb1-c2a36eb8e00a"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order confirmed.", "confirmed" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("9c8c0d85-a4cf-4a8d-8e1b-700d745440be"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("9ee83542-8a56-6af5-ddc8-f188c19e9511"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order confirmed by agent.", "confirmed" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("a0fdef12-9b09-ed90-eb97-654ebea7254f"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order confirmed.", "confirmed" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("a17aa1c0-c653-d532-d594-2261e989cce9"),
                column: "note",
                value: "Preparing items.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("a6b94eea-8a72-02c7-0664-c2e3a60623c4"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("a8f26193-4f46-02a8-375b-81eeab04164e"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("acd2ec54-9e80-d642-1969-5f18da977d5f"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order cancelled as requested by customer.", "cancelled" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("afa8d9c3-a85f-4612-69c0-4ac21cc547e6"),
                column: "note",
                value: "Order confirmed by agent.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("b232de26-8d2b-ccde-e3e2-3fa18c105f5b"),
                column: "note",
                value: "Order confirmed by agent.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("b2e5200b-c037-48c9-2a6a-82ebb7d01634"),
                column: "note",
                value: "Order sent to warehouse for preparation.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("b8dd15d9-df2b-55df-2c29-399bc5dca4d9"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("be444db9-db8e-5fab-0392-ffb1d6b2335d"),
                column: "note",
                value: "Order verified and confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("c5190756-de99-0d66-cddd-758fa4b0365f"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("c7df33f8-cad2-2bf3-18f4-b41d32de9b62"),
                column: "note",
                value: "Order verified and confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("d1926dab-19db-0eb3-b8ef-82f8acc8b37d"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order cancelled as requested by customer.", "cancelled" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("d4f78eda-11c6-7494-e7ad-fe251d248aae"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("dcbcfda3-69c5-5f0d-184e-4f6367abf9cd"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("df156f57-4568-ad2e-aae5-6961196ebf46"),
                column: "note",
                value: "Order packed and ready for carrier.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("dfbeb49e-9ef7-aff3-b4b5-3a5863a0acd4"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("e12ab345-a48a-9681-f801-e4bd34a5e41f"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order cancelled as requested by customer.", "cancelled" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("e3b87c2a-589a-19b3-d130-531859b20c3e"),
                column: "note",
                value: "Order verified and confirmed.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("e414c7be-8aaa-7632-7690-f941483b1322"),
                column: "note",
                value: "Order received in system.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("f6b90518-b8ab-d847-e63a-7dee53c65e03"),
                column: "note",
                value: "Order received.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("f8e1f717-9be7-0c65-e728-ac85311bc85b"),
                columns: new[] { "note", "to_status" },
                values: new object[] { "Order confirmed by agent.", "confirmed" });

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("fa06e2e4-b025-3cc8-2e08-c2365450c607"),
                column: "note",
                value: "Order confirmed by agent.");

            migrationBuilder.UpdateData(
                table: "order_status_history",
                keyColumn: "id",
                keyValue: new Guid("fc67e3b6-c0cd-2df4-2f5d-56844d1f5ca7"),
                column: "note",
                value: "Order received.");

            migrationBuilder.InsertData(
                table: "order_status_history",
                columns: new[] { "id", "changed_by", "created_at", "from_status", "note", "order_id", "tenant_id", "to_status" },
                values: new object[,]
                {
                    { new Guid("018e9726-b334-03af-b727-6a823ab48d44"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 2, 8, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", "Order verified and confirmed.", new Guid("476caf48-854c-a494-a65a-3a73223b1d67"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "confirmed" },
                    { new Guid("04ad55cd-11e3-5b9f-9a5d-a1808d3f42e4"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 16, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("000a759e-3018-b0a6-bbab-4332b2348651"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "preparing" },
                    { new Guid("0c00526f-8946-f9d8-7075-7eceb37a46aa"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 8, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Order sent to warehouse for preparation.", new Guid("52fec703-a30d-a8f1-0102-3fbfed21a877"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "preparing" },
                    { new Guid("12a1542c-cbc2-c8b7-12ec-66100a1968ed"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 1, 9, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("05b9169a-bf19-a0d4-2744-ff652b7ff641"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "preparing" },
                    { new Guid("15d3c25a-ee56-ef02-6223-58291889a88f"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 1, 15, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order packed and ready for carrier.", new Guid("dba252c2-da41-9c90-e663-8db32f07b52d"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("1ba4dec1-415a-9f82-f4e2-f10e8a9b40ba"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 1, 15, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("dba252c2-da41-9c90-e663-8db32f07b52d"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "preparing" },
                    { new Guid("23ee1937-92a6-014e-7656-d4fdcb23bb4a"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 1, 9, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("2e9691f1-6cf9-0511-3468-173c59533f58"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "preparing" },
                    { new Guid("2521a905-2117-224c-fe06-f34d7fc23433"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier. Tracking number generated.", new Guid("4dbca382-812d-bdf4-4b4e-a7da709cd875"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "shipped" },
                    { new Guid("2ed7f90b-119c-26f2-f5c9-af24069e95ad"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 10, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("3dd92046-6053-d23f-3da1-db4f1729697f"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("33bc98cb-88eb-41d2-45d8-b7679f8b0c8e"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 2, 10, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("8fefdd70-577a-26f6-c65a-f23c9aa59150"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("46b0a0f6-eec1-aba6-500b-be0b508adf02"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 1, 9, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order packed and ready for carrier.", new Guid("05b9169a-bf19-a0d4-2744-ff652b7ff641"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("47a82717-5cf9-bea7-52dd-fab20cbce6f3"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 1, 15, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order packed and ready for carrier.", new Guid("0ab55d22-4299-11e9-0817-c022097ca7ad"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("4b8f111b-5e05-3c01-8bde-94f03e40c428"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 10, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("4dbca382-812d-bdf4-4b4e-a7da709cd875"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("51e4a343-6307-b400-627c-7d27c3942039"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 1, 15, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("0ab55d22-4299-11e9-0817-c022097ca7ad"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "preparing" },
                    { new Guid("58749a0f-9bee-5a59-34c8-690efec225fc"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 2, 11, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier. Tracking number generated.", new Guid("8fefdd70-577a-26f6-c65a-f23c9aa59150"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "shipped" },
                    { new Guid("671dd84e-70b3-6333-96f5-fa722a236690"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 16, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("000a759e-3018-b0a6-bbab-4332b2348651"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("69a34eae-fec4-bb13-b4b0-7dc037944a61"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 8, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Order sent to warehouse for preparation.", new Guid("eff7dfc8-8493-0ad1-cb09-1e9afc09b22f"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "preparing" },
                    { new Guid("7212280d-15cc-f633-3e9c-b582213e8d7b"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 2, 9, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("71758dd7-ceb5-4475-031f-08da8f00cc8c"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "preparing" },
                    { new Guid("76b5d479-7534-dfed-4a39-4fb8f0296b55"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 17, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier. Tracking number generated.", new Guid("57e22560-3d67-030d-3d56-6429438452fc"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "shipped" },
                    { new Guid("77ae025d-66dc-96d0-ad5d-3e8e11140371"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 17, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier. Tracking number generated.", new Guid("000a759e-3018-b0a6-bbab-4332b2348651"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "shipped" },
                    { new Guid("80b65f33-6210-9d41-7558-9fdc71b721ce"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 2, 8, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Order sent to warehouse for preparation.", new Guid("caa25865-a20f-ec46-7c37-01701192191c"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "preparing" },
                    { new Guid("85e38785-bb21-92b5-80be-a000e61d4371"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 16, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", "Order confirmed.", new Guid("000a759e-3018-b0a6-bbab-4332b2348651"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "confirmed" },
                    { new Guid("8680f4e8-90ce-3554-2283-20a7fe58be65"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 2, 9, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order packed and ready for carrier.", new Guid("aa98f507-e403-ddf8-6d95-cb01baa3c2f9"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("a19712c9-46e4-ed16-2f3d-24f65cf24cc9"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 2, 15, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order packed and ready for carrier.", new Guid("a2603a98-46e9-6ac6-9356-4ed9c8673ecc"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("a6d7cc0d-cce1-f0aa-511e-83dd1825ebbc"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 2, 9, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("aa98f507-e403-ddf8-6d95-cb01baa3c2f9"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "preparing" },
                    { new Guid("a75c8d2a-153f-1b44-e9b6-56c2b64d8982"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 8, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", "Order verified and confirmed.", new Guid("52fec703-a30d-a8f1-0102-3fbfed21a877"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "confirmed" },
                    { new Guid("b2daac66-3b9e-506e-027c-9516c3f76a47"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 2, 10, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("1ef17f50-f519-5f2b-e856-043b42343e13"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("b5266577-e51f-a47a-bb28-557c1ec22225"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 2, 8, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Order sent to warehouse for preparation.", new Guid("476caf48-854c-a494-a65a-3a73223b1d67"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "preparing" },
                    { new Guid("b6096a2d-cf2b-49de-b5b9-6cc796ccb237"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 2, 11, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier. Tracking number generated.", new Guid("1ef17f50-f519-5f2b-e856-043b42343e13"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "shipped" },
                    { new Guid("bde3351d-e238-3580-54a8-e6cc5cdd736d"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 2, 15, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("a2603a98-46e9-6ac6-9356-4ed9c8673ecc"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "preparing" },
                    { new Guid("be3e66ae-8deb-035b-a845-5cf5aa4956a8"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ready", "Handed over to courier. Tracking number generated.", new Guid("3dd92046-6053-d23f-3da1-db4f1729697f"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "shipped" },
                    { new Guid("c278c6b9-e17b-8e4c-32d0-52e18b760a13"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 16, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("57e22560-3d67-030d-3d56-6429438452fc"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "preparing" },
                    { new Guid("ca6c5b83-08a6-d202-74c0-ba05f6c92f97"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 1, 8, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", "Order verified and confirmed.", new Guid("eff7dfc8-8493-0ad1-cb09-1e9afc09b22f"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "confirmed" },
                    { new Guid("d2ca1e34-696d-1d09-91b0-e68863f9ddf8"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 2, 15, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "confirmed", "Preparing items.", new Guid("fa302ec2-8fa7-68bb-f2be-b6a3ef79d3ef"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "preparing" },
                    { new Guid("d43a5707-0b51-99bf-7c1d-b95e7c31b973"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 2, 15, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order packed and ready for carrier.", new Guid("fa302ec2-8fa7-68bb-f2be-b6a3ef79d3ef"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("d460cdca-c377-fad6-67d7-0f643983b251"), new Guid("ec341e2f-ba2c-dce7-26d3-33aa3d8e5c71"), new DateTimeOffset(new DateTime(2026, 1, 2, 9, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order packed and ready for carrier.", new Guid("71758dd7-ceb5-4475-031f-08da8f00cc8c"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("d5eaaeba-076d-a84c-cea5-8bb0315b48b0"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 16, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", "Order confirmed.", new Guid("57e22560-3d67-030d-3d56-6429438452fc"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "confirmed" },
                    { new Guid("d661a7b6-f98a-5e37-ee10-eba50d44ec42"), new Guid("4bafb812-64aa-4d68-013e-0170493d5cd9"), new DateTimeOffset(new DateTime(2026, 1, 1, 16, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order is fully packed.", new Guid("57e22560-3d67-030d-3d56-6429438452fc"), new Guid("a2b44f6a-375f-99c1-ad1f-70a1760e373c"), "ready" },
                    { new Guid("d93feb80-754f-e948-8175-0048a0e572f7"), new Guid("9355da34-06da-3d2f-c941-e3a91c8078db"), new DateTimeOffset(new DateTime(2026, 1, 1, 9, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing", "Order packed and ready for carrier.", new Guid("2e9691f1-6cf9-0511-3468-173c59533f58"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "ready" },
                    { new Guid("ee18896c-ed06-9b05-fc75-5e84cfb47ba0"), new Guid("863208bf-9801-e337-f3ff-0dadc657b2cc"), new DateTimeOffset(new DateTime(2026, 1, 2, 8, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "received", "Order verified and confirmed.", new Guid("caa25865-a20f-ec46-7c37-01701192191c"), new Guid("2e3400e0-c222-25b5-5299-b35c4d538065"), "confirmed" }
                });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("000a759e-3018-b0a6-bbab-4332b2348651"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { true, new DateTimeOffset(new DateTime(2026, 1, 1, 2, 40, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("001d5e55-ceb8-017a-9ddd-9789e6d19dd4"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { false, null, "received" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("04864a26-40a3-dc69-f7b8-6b83ac89b9d7"),
                column: "current_state",
                value: "cancelled");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("05b9169a-bf19-a0d4-2744-ff652b7ff641"),
                column: "current_state",
                value: "ready");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("06ebff82-6b6e-7eff-06e3-72e697cef7a3"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { false, null, "received" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("09d55878-6c67-fc8f-099f-40f75c8b8ca0"),
                column: "current_state",
                value: "confirmed");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("0a624a1c-4258-9d02-2b08-150c59a498a3"),
                column: "current_state",
                value: "confirmed");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("0ab55d22-4299-11e9-0817-c022097ca7ad"),
                column: "current_state",
                value: "ready");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("0fc5812d-da53-d8c4-6213-60da49757726"),
                column: "current_state",
                value: "confirmed");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("14e80452-991e-c866-3866-4c3490ad8946"),
                column: "current_state",
                value: "preparing");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("15ec2b9a-0c91-b9bf-a460-1b90e200b494"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { false, null, "received" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("1d8dbfd8-35cb-ba6e-506d-c3f1f8c7a8f4"),
                column: "current_state",
                value: "preparing");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("1ef17f50-f519-5f2b-e856-043b42343e13"),
                column: "current_state",
                value: "shipped");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("2446fc80-e953-07c4-fed5-fdbe177d3fa9"),
                column: "current_state",
                value: "preparing");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("2e9691f1-6cf9-0511-3468-173c59533f58"),
                column: "current_state",
                value: "ready");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("3491f8fc-04a6-b662-2c53-79f99b9ced5f"),
                column: "current_state",
                value: "cancelled");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("3dd92046-6053-d23f-3da1-db4f1729697f"),
                column: "current_state",
                value: "shipped");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("476caf48-854c-a494-a65a-3a73223b1d67"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { true, new DateTimeOffset(new DateTime(2026, 1, 1, 5, 20, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("4dbca382-812d-bdf4-4b4e-a7da709cd875"),
                column: "current_state",
                value: "shipped");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("52fec703-a30d-a8f1-0102-3fbfed21a877"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { true, new DateTimeOffset(new DateTime(2026, 1, 1, 1, 20, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("57e22560-3d67-030d-3d56-6429438452fc"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { true, new DateTimeOffset(new DateTime(2026, 1, 1, 2, 40, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "shipped" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("5b0679f8-e1de-938a-5b5c-01efe0303198"),
                column: "current_state",
                value: "preparing");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("5e543d3a-ea2a-a2d8-161d-4f55887e4cfa"),
                column: "current_state",
                value: "cancelled");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("63167d09-770d-20e0-9ebf-48050dab2406"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { false, null, "received" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("65fbc893-1d32-593d-4ffd-26eb13a08c62"),
                column: "current_state",
                value: "confirmed");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("6d987aea-2fe3-16a7-fed3-c8af2791b4fa"),
                column: "current_state",
                value: "cancelled");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("6e31136c-3cbc-f4f0-726e-faf16cd0735c"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { false, null, "received" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("7048e843-ecb5-e2fb-b620-7b483f78eca8"),
                column: "current_state",
                value: "cancelled");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("71758dd7-ceb5-4475-031f-08da8f00cc8c"),
                column: "current_state",
                value: "ready");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("78a291cf-cb51-92c7-7f03-5353a24bf8de"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { false, null, "received" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("8fefdd70-577a-26f6-c65a-f23c9aa59150"),
                column: "current_state",
                value: "shipped");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("918cce4a-b2f1-dd54-040a-720f739c15b5"),
                column: "current_state",
                value: "cancelled");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("91f44e97-528a-440a-dc70-6124c75bf9a9"),
                column: "current_state",
                value: "confirmed");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("9945de1b-da56-2e2c-b1ba-5bd2a824e91c"),
                column: "current_state",
                value: "preparing");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("99e439d2-ecb2-a9b6-6699-11af7fe3ca09"),
                column: "current_state",
                value: "ready");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("a2603a98-46e9-6ac6-9356-4ed9c8673ecc"),
                column: "current_state",
                value: "ready");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("a85e5145-8315-5786-7e16-06ab2e46ea6d"),
                column: "current_state",
                value: "cancelled");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("aa98f507-e403-ddf8-6d95-cb01baa3c2f9"),
                column: "current_state",
                value: "ready");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("af7415f7-52f2-433e-241b-179c1722e191"),
                column: "current_state",
                value: "cancelled");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("afa62152-eaa1-da9e-975e-aab354782776"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { false, null, "received" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("b931f1e9-42ab-afbb-d48f-eb03ee196450"),
                column: "current_state",
                value: "cancelled");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("bf3205d2-5076-2ef5-a997-210805c2a1d7"),
                column: "current_state",
                value: "confirmed");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("c0901983-607e-97a5-2430-318cec49344e"),
                column: "current_state",
                value: "preparing");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("caa25865-a20f-ec46-7c37-01701192191c"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { true, new DateTimeOffset(new DateTime(2026, 1, 1, 5, 20, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("ccd40b4a-a7d7-35f4-92fd-6c38fb5fc8b6"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { false, null, "received" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("d1f52bb6-93e7-4652-81e7-cbd6aa6244df"),
                column: "current_state",
                value: "shipped");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("d2ed173c-ed91-1b57-6b3a-afe2d57ab9a0"),
                column: "current_state",
                value: "shipped");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("d674eeb2-ada7-ca5b-2c3b-120f1f971972"),
                column: "current_state",
                value: "ready");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("d9a5deca-dee9-29c6-f970-47d8e33a31be"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { false, null, "received" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("dba252c2-da41-9c90-e663-8db32f07b52d"),
                column: "current_state",
                value: "ready");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("dcbece3f-621b-0538-e8d1-c9e93a0858df"),
                column: "current_state",
                value: "confirmed");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("e6e811a7-219f-6d5d-18f2-b37137ef9d62"),
                column: "current_state",
                value: "confirmed");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("ef8d889e-eee1-bd39-53ac-e51560a26a95"),
                column: "current_state",
                value: "confirmed");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("eff7dfc8-8493-0ad1-cb09-1e9afc09b22f"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { true, new DateTimeOffset(new DateTime(2026, 1, 1, 1, 20, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "preparing" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("f37e8822-019a-4689-f118-c817e147e4c6"),
                columns: new[] { "confirmation_sent", "confirmation_sent_at", "current_state" },
                values: new object[] { false, null, "received" });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("f93d29d0-fd04-a236-02e1-82e5f8e2d5f3"),
                column: "current_state",
                value: "cancelled");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("fa302ec2-8fa7-68bb-f2be-b6a3ef79d3ef"),
                column: "current_state",
                value: "ready");

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "id",
                keyValue: new Guid("ffed9870-0a24-abd7-5a1a-edecfae9d5a9"),
                column: "current_state",
                value: "confirmed");
        }
    }
}

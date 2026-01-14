using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebElectrics.Migrations
{
    /// <inheritdoc />
    public partial class IncreasePasswordResetTokenLength : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("03f7b5be-8bc8-4eb2-8adc-0588d29aef37"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("0fb2f6de-bf31-45f5-8670-0a307e1ebc16"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("39f3be53-0d40-4cce-9714-3cfbe38e2466"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("413ba064-64a6-4737-8f6d-56a7079fe3e5"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("4ad49b05-0ccb-4f5f-870f-bc262de91f49"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("97a04fdf-4d0f-4a51-ba24-4f768a2fb9bd"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("a5f2dbe3-6186-4f66-b7b1-f18d6a78a2af"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("a9ff2544-6b3b-4cc0-8f5d-9221a3721e4a"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("bcb8d739-7e57-4d3b-86dd-57e633f0cacb"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("d71d0bfd-8747-4a43-8f64-88d0c0ff2c28"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("da8c4a09-6c75-48b8-85c9-975f35d4051a"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("f8a9cf1a-968e-4d4c-9cd9-4eab6c0e7017"));

            migrationBuilder.AlterColumn<string>(
                name: "Token",
                table: "PasswordResetTokens",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.InsertData(
                table: "ProductSpecifications",
                columns: new[] { "ProductSpecificationId", "CreatedAt", "CreatedBy", "DeletedAt", "DeletedBy", "DisplayOrder", "IsDeleted", "Label", "ProductId", "UpdatedAt", "UpdatedBy", "Value" },
                values: new object[,]
                {
                    { new Guid("06e8b6f5-bc15-45fc-b7fa-9a19541b3c27"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Tính năng", new Guid("5ad4a9fa-8a4d-4c2e-90f1-5aeddfdc1ed4"), null, null, "Corsair iCUE RGB, Intel XMP 3.0" },
                    { new Guid("0ab3d86d-7b43-4e24-8a83-1fb682a9d3a9"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Kiến trúc", new Guid("f5db51be-6a5d-44f4-8d37-478255537c65"), null, null, "Zen 4, 5nm" },
                    { new Guid("0b22a0cf-0569-4d6a-9d23-7c8fdfb5b1cc"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "CPU", new Guid("c3a9af55-6bf9-4e7e-9df2-3ade41b1a2f5"), null, null, "Intel Core i9-13900HX" },
                    { new Guid("0c24fc02-fd77-41ad-9dba-2a1bbf9d5bd5"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Màn hình", new Guid("5c01d1df-a436-46ee-bfa9-5b739d53295d"), null, null, "15.6\" QHD 165Hz, 100% DCI-P3" },
                    { new Guid("15f50d8b-4f0d-4d25-bcda-b5db2bcbf3fb"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "GPU", new Guid("7d65f277-8ee0-4565-929e-b3560e1ec8c8"), null, null, "NVIDIA GeForce RTX 4080 12GB" },
                    { new Guid("1b7a4d52-6a77-4c71-9a3d-9d2ef0dbf06b"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Chuẩn giao tiếp", new Guid("caa8dd12-73f6-4f47-a891-0652ddbd0c56"), null, null, "NVMe PCIe 4.0 x4" },
                    { new Guid("1d5379b6-4c13-4bd1-9b02-8d980a56a6dc"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Tính năng", new Guid("caa8dd12-73f6-4f47-a891-0652ddbd0c56"), null, null, "WD Dashboard, Game Mode 2.0" },
                    { new Guid("1fb8d2a0-0a6a-4d4d-9f12-0ff35b8d0e6a"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "CPU", new Guid("e4a79a66-7bf6-4d0c-bc63-7f787f5a4b37"), null, null, "Intel Core i7-1360P (12 nhân, 4.9GHz)" },
                    { new Guid("27c1fc85-54bc-4a12-b886-e80dd4beb135"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Tính năng", new Guid("829af3be-473d-4407-a1b4-221cefcbb40f"), null, null, "MagSpeed, Flow đa thiết bị" },
                    { new Guid("2ac3d54d-5cb3-4d3c-9e72-bd1b8c8c1f4e"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "RAM", new Guid("e4a79a66-7bf6-4d0c-bc63-7f787f5a4b37"), null, null, "16GB LPDDR5 5200MHz" },
                    { new Guid("2db5f8ab-9c31-4c71-8f88-4a5f6bb47e33"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "RAM", new Guid("d0bd0b3f-34b6-4cf2-a0e7-6a4a0d72ab35"), null, null, "16GB LPDDR4x 4266MHz" },
                    { new Guid("2f6f3cc8-2513-49fe-87f2-539e0e861f64"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "Điện áp", new Guid("5ad4a9fa-8a4d-4c2e-90f1-5aeddfdc1ed4"), null, null, "1.35V" },
                    { new Guid("3c23ed1d-3bfb-44ed-bc70-0f2b20de75df"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "Lưu trữ", new Guid("d229df2c-637e-4af7-8f8b-864add863e61"), null, null, "SSD 1TB PCIe 4.0" },
                    { new Guid("4ae07d4f-0df4-44f8-a168-83c3480a53d5"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "Kết nối", new Guid("829af3be-473d-4407-a1b4-221cefcbb40f"), null, null, "Bluetooth Low Energy / Logi Bolt" },
                    { new Guid("4b4d231c-9fa2-4d41-b8f0-70fbcc1a916a"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "CPU", new Guid("c47cf9ab-fd55-48dd-8fdb-0a71b8d1d855"), null, null, "Intel Core i9-14900K" },
                    { new Guid("4d6df7d6-7f8a-49bc-bb5d-db13d9f7c308"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "Độ phân giải", new Guid("403f2d30-3e21-4652-86b8-409775d390d4"), null, null, "3840 x 2160 (4K UHD)" },
                    { new Guid("4fc0f3fa-4f63-4d85-b4cc-c4be980f0d40"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Kích thước", new Guid("9777084f-78f5-4f9b-9af5-7782251c1c97"), null, null, "27\" Nano IPS" },
                    { new Guid("507a3cf4-3e08-43a0-874b-4f0a4b659832"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "Tốc độ đọc", new Guid("caa8dd12-73f6-4f47-a891-0652ddbd0c56"), null, null, "Tối đa 7300MB/s" },
                    { new Guid("59faf6b0-07d9-4a24-96c2-c8b0f3c98d7a"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "Tốc độ", new Guid("5ad4a9fa-8a4d-4c2e-90f1-5aeddfdc1ed4"), null, null, "6000MHz CL36" },
                    { new Guid("5c0f3d66-0df8-4d9b-9d12-12547695798c"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "Xung boost", new Guid("b2511ad3-68af-4bc0-8eba-3150ce9eeb43"), null, null, "2520MHz" },
                    { new Guid("5ca4a436-3db2-43a2-ace2-09ef6db45ad6"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "Tần số quét", new Guid("9777084f-78f5-4f9b-9af5-7782251c1c97"), null, null, "144Hz (OC 160Hz), 1ms GTG" },
                    { new Guid("5d3eea3a-8485-4c2d-8040-35ba0c9ed0b3"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "VRAM", new Guid("b2511ad3-68af-4bc0-8eba-3150ce9eeb43"), null, null, "24GB GDDR6X 384-bit" },
                    { new Guid("5db3f7f4-30fd-45b4-8b4f-9e6b7f9e0f3e"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Form factor", new Guid("d8a66d65-3432-4b46-88b3-4891e26ad336"), null, null, "M.2 2280, có heatsink" },
                    { new Guid("5f3e4fbd-3a5c-4c7f-9ad2-2c64d6fbd5c3"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "Pin", new Guid("829af3be-473d-4407-a1b4-221cefcbb40f"), null, null, "Sạc USB-C, dùng 70 ngày" },
                    { new Guid("61c61cf5-2499-4f0a-a5c9-a5dc6c991a20"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "CPU", new Guid("d0bd0b3f-34b6-4cf2-a0e7-6a4a0d72ab35"), null, null, "Intel Core i7-1355U (10 nhân, 5.0GHz)" },
                    { new Guid("693ef0d7-cc20-4a2d-80b7-760297e8b66a"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "Lưu trữ", new Guid("9e48a618-bd1f-4a3e-b8b4-8cf9952c98d0"), null, null, "SSD 512GB PCIe 4.0" },
                    { new Guid("6b5a3bfc-5e7f-4c6e-86dc-6bbf3e98a2bd"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "Lưu trữ", new Guid("e4a79a66-7bf6-4d0c-bc63-7f787f5a4b37"), null, null, "SSD 512GB PCIe 4.0" },
                    { new Guid("6f4e4b7a-4e73-4bc9-92a2-c1ba85b5d303"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "GPU", new Guid("c3a9af55-6bf9-4e7e-9df2-3ade41b1a2f5"), null, null, "NVIDIA GeForce RTX 4080 12GB" },
                    { new Guid("6f57efc8-7da6-4703-92f1-5b8b8a3a8b91"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Cổng kết nối", new Guid("9777084f-78f5-4f9b-9af5-7782251c1c97"), null, null, "2x HDMI 2.1, 1x DisplayPort 1.4, USB 3.0" },
                    { new Guid("77b2e5da-8cf9-4487-9d05-07af6cc6bb6f"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Màn hình", new Guid("e4a79a66-7bf6-4d0c-bc63-7f787f5a4b37"), null, null, "13.4\" FHD+ InfinityEdge, 500 nits" },
                    { new Guid("78cd5d1e-1df4-4ad6-9476-2dff0b87532a"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "Số nhân / luồng", new Guid("9cf5b582-1d67-4cde-b693-18495df2da13"), null, null, "24 nhân / 32 luồng" },
                    { new Guid("7b8d5f18-4113-45f3-9354-7c3b6d96488c"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Màn hình", new Guid("0af8fe75-5fb6-4ef4-9de8-9c64979b1f8b"), null, null, "16\" QHD 240Hz, 100% DCI-P3" },
                    { new Guid("7d8a0b4d-d1c2-4f9b-88d7-58cf48dbea23"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "GPU", new Guid("0af8fe75-5fb6-4ef4-9de8-9c64979b1f8b"), null, null, "NVIDIA GeForce RTX 4070 8GB" },
                    { new Guid("7de45313-6f06-4505-9c2a-1d6416b76b4c"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Tản nhiệt", new Guid("13f5ff76-8751-4f24-b336-900d43a7f2af"), null, null, "Custom loop Lian Li RGB" },
                    { new Guid("7f0e2c3b-b2f6-4d40-9d50-7f34af2d9820"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "CPU", new Guid("13f5ff76-8751-4f24-b336-900d43a7f2af"), null, null, "AMD Ryzen 9 7950X3D" },
                    { new Guid("81d5d6f6-f734-4960-803b-68b1f96defcb"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Màn hình", new Guid("c3a9af55-6bf9-4e7e-9df2-3ade41b1a2f5"), null, null, "16\" Mini LED 250Hz, 1000 nits" },
                    { new Guid("8259a3ac-5d80-4c47-b716-d7df3e57626f"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "GPU", new Guid("5c01d1df-a436-46ee-bfa9-5b739d53295d"), null, null, "NVIDIA GeForce RTX 4080 12GB" },
                    { new Guid("8a4e3f78-53a6-4b09-8a6f-0c1a1a1529de"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Cảm biến", new Guid("829af3be-473d-4407-a1b4-221cefcbb40f"), null, null, "Darkfield 8K DPI" },
                    { new Guid("8a79cdd1-9fb4-4d65-a5c9-9a6c4d5e8f60"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "Lưu trữ", new Guid("d0bd0b3f-34b6-4cf2-a0e7-6a4a0d72ab35"), null, null, "SSD 1TB PCIe 4.0" },
                    { new Guid("8f20f5f3-d47a-4a50-90d2-fb4014cf3454"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "Tốc độ ghi", new Guid("caa8dd12-73f6-4f47-a891-0652ddbd0c56"), null, null, "Tối đa 6600MB/s" },
                    { new Guid("94dbd73d-9f75-4f6b-8d9f-2d2a3e3b9e0e"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Socket", new Guid("f5db51be-6a5d-44f4-8d37-478255537c65"), null, null, "AM5" },
                    { new Guid("95d8f1f8-97ee-4f99-9f30-5451b6ad2fa1"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "CPU", new Guid("9e48a618-bd1f-4a3e-b8b4-8cf9952c98d0"), null, null, "Intel Core i7-1360P" },
                    { new Guid("9d5c3ac9-7270-4e82-914b-625944f2c5bb"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "Xung boost", new Guid("f5db51be-6a5d-44f4-8d37-478255537c65"), null, null, "Tối đa 5.7GHz" },
                    { new Guid("9efb9ba4-69b7-4e2b-81e8-37d7726470cb"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "RAM", new Guid("9e48a618-bd1f-4a3e-b8b4-8cf9952c98d0"), null, null, "16GB LPDDR5 4800MHz" },
                    { new Guid("a3b2d21e-1501-46f3-91a2-b7d85de510fa"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Socket", new Guid("9cf5b582-1d67-4cde-b693-18495df2da13"), null, null, "LGA1700" },
                    { new Guid("a5c8e4f0-4f5a-41c1-8e5a-d39e5eb4b52d"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "Tốc độ ghi", new Guid("d8a66d65-3432-4b46-88b3-4891e26ad336"), null, null, "Tối đa 6900MB/s" },
                    { new Guid("a6f81043-d8cd-4f97-bc30-9c751d23d6b7"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "CPU", new Guid("5c01d1df-a436-46ee-bfa9-5b739d53295d"), null, null, "Intel Core i9-13900HX" },
                    { new Guid("a8d6a1d9-8f48-4c7f-91f0-52c28bb459e9"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "RAM", new Guid("7d65f277-8ee0-4565-929e-b3560e1ec8c8"), null, null, "32GB DDR5 5600MHz (2x16GB)" },
                    { new Guid("acb3f18f-6c05-4f16-b5e6-23a22d7d25e3"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "Xung boost", new Guid("0cb3d2de-47b7-4dcd-8f87-8127781d78b2"), null, null, "2730MHz (OC Mode)" },
                    { new Guid("b37ae206-f4e1-4d49-9487-667e7d3b8b7d"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Nguồn khuyến nghị", new Guid("b2511ad3-68af-4bc0-8eba-3150ce9eeb43"), null, null, "850W trở lên (3x8-pin)" },
                    { new Guid("b3dd6434-1c55-4273-a76b-e1f3b29ef7c6"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "RAM", new Guid("13f5ff76-8751-4f24-b336-900d43a7f2af"), null, null, "64GB DDR5 6000MHz" },
                    { new Guid("b6e3a5f9-4f61-467d-ac99-7142ab2de64e"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Nguồn khuyến nghị", new Guid("0cb3d2de-47b7-4dcd-8f87-8127781d78b2"), null, null, "750W trở lên" },
                    { new Guid("b6f8ce87-7a59-4d8a-9d66-7f80ad403a6c"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "RAM", new Guid("c3a9af55-6bf9-4e7e-9df2-3ade41b1a2f5"), null, null, "32GB DDR5 5600MHz" },
                    { new Guid("b95ac21b-c6c4-43c5-8dd7-fd1c1dce3e49"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "GPU", new Guid("c47cf9ab-fd55-48dd-8fdb-0a71b8d1d855"), null, null, "NVIDIA RTX 4080 Super 16GB" },
                    { new Guid("bb902d3e-7317-4d72-8898-7f0c1f90f015"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "Tốc độ đọc", new Guid("d8a66d65-3432-4b46-88b3-4891e26ad336"), null, null, "Tối đa 7450MB/s" },
                    { new Guid("c0b18e90-152e-4aa9-8f3c-1a7d09dbdcef"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "RAM", new Guid("5c01d1df-a436-46ee-bfa9-5b739d53295d"), null, null, "32GB DDR5 5600MHz" },
                    { new Guid("c139b5d7-d6b7-4bfe-8f4a-89e49215f179"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Kết nối", new Guid("403f2d30-3e21-4652-86b8-409775d390d4"), null, null, "USB-C 90W PD, RJ45, DisplayPort, HDMI" },
                    { new Guid("c3c98538-88a7-41a9-8c77-4b30d3418c0e"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "Độ phủ màu", new Guid("403f2d30-3e21-4652-86b8-409775d390d4"), null, null, "100% sRGB, 98% DCI-P3" },
                    { new Guid("c63bbc34-8939-4b80-916e-4cf13aacd4f7"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "RAM", new Guid("c47cf9ab-fd55-48dd-8fdb-0a71b8d1d855"), null, null, "64GB DDR5 6000MHz (4x16GB)" },
                    { new Guid("c6c373a3-55b2-4db4-9e32-d0cb0e8f84c8"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Kiến trúc", new Guid("9cf5b582-1d67-4cde-b693-18495df2da13"), null, null, "Intel 7, Raptor Lake Refresh" },
                    { new Guid("c7d80e9b-8a2c-49ad-9bb0-42bf9d0f808b"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Màn hình", new Guid("9e48a618-bd1f-4a3e-b8b4-8cf9952c98d0"), null, null, "14\" OLED 2.8K 90Hz, 100% DCI-P3" },
                    { new Guid("d0e8e8d7-2300-4df3-9f69-1b9d8a1c2f0a"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "RAM", new Guid("0af8fe75-5fb6-4ef4-9de8-9c64979b1f8b"), null, null, "32GB DDR5 5600MHz" },
                    { new Guid("d2e20a8c-8baf-43da-9170-43e066d6640e"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Màn hình", new Guid("d0bd0b3f-34b6-4cf2-a0e7-6a4a0d72ab35"), null, null, "13.5\" OLED 3K2K cảm ứng, 100% DCI-P3" },
                    { new Guid("d30f28d5-5b56-4d3e-87e0-4d2eaf6670a6"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "Độ phân giải", new Guid("9777084f-78f5-4f9b-9af5-7782251c1c97"), null, null, "3840 x 2160 (4K UHD)" },
                    { new Guid("d61a9405-e07f-4f5f-86f1-3580e4137700"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Kích thước", new Guid("403f2d30-3e21-4652-86b8-409775d390d4"), null, null, "27\" IPS Black" },
                    { new Guid("d6b6f0a6-ef65-4c75-8c8a-53d8a0c27f57"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Lưu trữ", new Guid("c47cf9ab-fd55-48dd-8fdb-0a71b8d1d855"), null, null, "SSD 2TB NVMe + HDD 4TB 7200rpm" },
                    { new Guid("d802c944-4d44-4e1d-81a2-9761f1046e87"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 3, false, "Xung cơ bản", new Guid("9cf5b582-1d67-4cde-b693-18495df2da13"), null, null, "P-core 3.2GHz / E-core 2.4GHz" },
                    { new Guid("de623af1-0a9d-4e3d-8c44-68450c77f0a7"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Màn hình", new Guid("d229df2c-637e-4af7-8f8b-864add863e61"), null, null, "14\" 2.8K (2880x1800) 400 nits" },
                    { new Guid("e09bdd49-173a-43a8-bb1d-a1d9010fe4d4"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "CUDA cores", new Guid("b2511ad3-68af-4bc0-8eba-3150ce9eeb43"), null, null, "16,384" },
                    { new Guid("e3bcbf83-f1bf-4f38-a8d7-1cc362777bc7"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "GPU", new Guid("13f5ff76-8751-4f24-b336-900d43a7f2af"), null, null, "NVIDIA GeForce RTX 4090 24GB" },
                    { new Guid("e4b3c9e4-b4cc-49fa-ba50-46d4284a5e00"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 4, false, "Màn hình", new Guid("7d65f277-8ee0-4565-929e-b3560e1ec8c8"), null, null, "17\" QHD+ 240Hz, 100% DCI-P3" },
                    { new Guid("e4f311e8-6bb8-4f6a-a692-9e0f6d5e735e"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "CUDA cores", new Guid("0cb3d2de-47b7-4dcd-8f87-8127781d78b2"), null, null, "7,680" },
                    { new Guid("eeb3eb5e-6c4c-4d60-8e05-9c2d57988f38"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "VRAM", new Guid("0cb3d2de-47b7-4dcd-8f87-8127781d78b2"), null, null, "12GB GDDR6X 192-bit" },
                    { new Guid("f2a20d84-2d38-44c8-8d6d-1e044b2d35b5"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "CPU", new Guid("0af8fe75-5fb6-4ef4-9de8-9c64979b1f8b"), null, null, "Intel Core i9-14900HX" },
                    { new Guid("f2e947d7-58b9-4b78-9c0a-424c2331322f"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "CPU", new Guid("d229df2c-637e-4af7-8f8b-864add863e61"), null, null, "Intel Core i7-1370P vPro" },
                    { new Guid("f33746cf-09d2-4b54-a2a7-b3146fbd9e59"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "CPU", new Guid("7d65f277-8ee0-4565-929e-b3560e1ec8c8"), null, null, "Intel Core i9-14900HX" },
                    { new Guid("f3b8a422-7cc7-4c23-a61b-5b3dfeb314b7"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "Số nhân / luồng", new Guid("f5db51be-6a5d-44f4-8d37-478255537c65"), null, null, "16 nhân / 32 luồng" },
                    { new Guid("f3d97d0e-91ce-4ae3-9f70-5a8f9fdfc1c2"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Chuẩn giao tiếp", new Guid("d8a66d65-3432-4b46-88b3-4891e26ad336"), null, null, "NVMe PCIe 4.0 x4" },
                    { new Guid("f62b6322-4f0d-45c6-b9c4-0bdf8a1dd7bf"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "RAM", new Guid("d229df2c-637e-4af7-8f8b-864add863e61"), null, null, "32GB LPDDR5 6000MHz" },
                    { new Guid("fb7a1b76-407a-4c9b-8c51-1c8a5eb8f6c2"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Dung lượng", new Guid("5ad4a9fa-8a4d-4c2e-90f1-5aeddfdc1ed4"), null, null, "32GB (2x16GB)" }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f0bdbde0-4fd0-4cb7-949f-e75a88d1c3f2", "AQAAAAIAAYagAAAAEH6bnva24SPn3FA3epI/crYOY36YVVE0slk7yiURvhaR/M44mUbKfqiO+SsxJn/c3g==", "eb8196b6-4e50-4c88-af7b-751fdf6336fe" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("06e8b6f5-bc15-45fc-b7fa-9a19541b3c27"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("0ab3d86d-7b43-4e24-8a83-1fb682a9d3a9"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("0b22a0cf-0569-4d6a-9d23-7c8fdfb5b1cc"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("0c24fc02-fd77-41ad-9dba-2a1bbf9d5bd5"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("15f50d8b-4f0d-4d25-bcda-b5db2bcbf3fb"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("1b7a4d52-6a77-4c71-9a3d-9d2ef0dbf06b"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("1d5379b6-4c13-4bd1-9b02-8d980a56a6dc"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("1fb8d2a0-0a6a-4d4d-9f12-0ff35b8d0e6a"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("27c1fc85-54bc-4a12-b886-e80dd4beb135"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("2ac3d54d-5cb3-4d3c-9e72-bd1b8c8c1f4e"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("2db5f8ab-9c31-4c71-8f88-4a5f6bb47e33"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("2f6f3cc8-2513-49fe-87f2-539e0e861f64"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("3c23ed1d-3bfb-44ed-bc70-0f2b20de75df"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("4ae07d4f-0df4-44f8-a168-83c3480a53d5"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("4b4d231c-9fa2-4d41-b8f0-70fbcc1a916a"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("4d6df7d6-7f8a-49bc-bb5d-db13d9f7c308"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("4fc0f3fa-4f63-4d85-b4cc-c4be980f0d40"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("507a3cf4-3e08-43a0-874b-4f0a4b659832"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("59faf6b0-07d9-4a24-96c2-c8b0f3c98d7a"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("5c0f3d66-0df8-4d9b-9d12-12547695798c"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("5ca4a436-3db2-43a2-ace2-09ef6db45ad6"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("5d3eea3a-8485-4c2d-8040-35ba0c9ed0b3"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("5db3f7f4-30fd-45b4-8b4f-9e6b7f9e0f3e"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("5f3e4fbd-3a5c-4c7f-9ad2-2c64d6fbd5c3"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("61c61cf5-2499-4f0a-a5c9-a5dc6c991a20"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("693ef0d7-cc20-4a2d-80b7-760297e8b66a"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("6b5a3bfc-5e7f-4c6e-86dc-6bbf3e98a2bd"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("6f4e4b7a-4e73-4bc9-92a2-c1ba85b5d303"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("6f57efc8-7da6-4703-92f1-5b8b8a3a8b91"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("77b2e5da-8cf9-4487-9d05-07af6cc6bb6f"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("78cd5d1e-1df4-4ad6-9476-2dff0b87532a"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("7b8d5f18-4113-45f3-9354-7c3b6d96488c"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("7d8a0b4d-d1c2-4f9b-88d7-58cf48dbea23"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("7de45313-6f06-4505-9c2a-1d6416b76b4c"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("7f0e2c3b-b2f6-4d40-9d50-7f34af2d9820"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("81d5d6f6-f734-4960-803b-68b1f96defcb"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("8259a3ac-5d80-4c47-b716-d7df3e57626f"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("8a4e3f78-53a6-4b09-8a6f-0c1a1a1529de"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("8a79cdd1-9fb4-4d65-a5c9-9a6c4d5e8f60"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("8f20f5f3-d47a-4a50-90d2-fb4014cf3454"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("94dbd73d-9f75-4f6b-8d9f-2d2a3e3b9e0e"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("95d8f1f8-97ee-4f99-9f30-5451b6ad2fa1"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("9d5c3ac9-7270-4e82-914b-625944f2c5bb"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("9efb9ba4-69b7-4e2b-81e8-37d7726470cb"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("a3b2d21e-1501-46f3-91a2-b7d85de510fa"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("a5c8e4f0-4f5a-41c1-8e5a-d39e5eb4b52d"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("a6f81043-d8cd-4f97-bc30-9c751d23d6b7"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("a8d6a1d9-8f48-4c7f-91f0-52c28bb459e9"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("acb3f18f-6c05-4f16-b5e6-23a22d7d25e3"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("b37ae206-f4e1-4d49-9487-667e7d3b8b7d"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("b3dd6434-1c55-4273-a76b-e1f3b29ef7c6"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("b6e3a5f9-4f61-467d-ac99-7142ab2de64e"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("b6f8ce87-7a59-4d8a-9d66-7f80ad403a6c"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("b95ac21b-c6c4-43c5-8dd7-fd1c1dce3e49"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("bb902d3e-7317-4d72-8898-7f0c1f90f015"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("c0b18e90-152e-4aa9-8f3c-1a7d09dbdcef"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("c139b5d7-d6b7-4bfe-8f4a-89e49215f179"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("c3c98538-88a7-41a9-8c77-4b30d3418c0e"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("c63bbc34-8939-4b80-916e-4cf13aacd4f7"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("c6c373a3-55b2-4db4-9e32-d0cb0e8f84c8"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("c7d80e9b-8a2c-49ad-9bb0-42bf9d0f808b"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("d0e8e8d7-2300-4df3-9f69-1b9d8a1c2f0a"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("d2e20a8c-8baf-43da-9170-43e066d6640e"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("d30f28d5-5b56-4d3e-87e0-4d2eaf6670a6"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("d61a9405-e07f-4f5f-86f1-3580e4137700"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("d6b6f0a6-ef65-4c75-8c8a-53d8a0c27f57"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("d802c944-4d44-4e1d-81a2-9761f1046e87"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("de623af1-0a9d-4e3d-8c44-68450c77f0a7"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("e09bdd49-173a-43a8-bb1d-a1d9010fe4d4"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("e3bcbf83-f1bf-4f38-a8d7-1cc362777bc7"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("e4b3c9e4-b4cc-49fa-ba50-46d4284a5e00"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("e4f311e8-6bb8-4f6a-a692-9e0f6d5e735e"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("eeb3eb5e-6c4c-4d60-8e05-9c2d57988f38"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("f2a20d84-2d38-44c8-8d6d-1e044b2d35b5"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("f2e947d7-58b9-4b78-9c0a-424c2331322f"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("f33746cf-09d2-4b54-a2a7-b3146fbd9e59"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("f3b8a422-7cc7-4c23-a61b-5b3dfeb314b7"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("f3d97d0e-91ce-4ae3-9f70-5a8f9fdfc1c2"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("f62b6322-4f0d-45c6-b9c4-0bdf8a1dd7bf"));

            migrationBuilder.DeleteData(
                table: "ProductSpecifications",
                keyColumn: "ProductSpecificationId",
                keyValue: new Guid("fb7a1b76-407a-4c9b-8c51-1c8a5eb8f6c2"));

            migrationBuilder.AlterColumn<string>(
                name: "Token",
                table: "PasswordResetTokens",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(512)",
                oldMaxLength: 512);

            migrationBuilder.InsertData(
                table: "ProductSpecifications",
                columns: new[] { "ProductSpecificationId", "CreatedAt", "CreatedBy", "DeletedAt", "DeletedBy", "DisplayOrder", "IsDeleted", "Label", "ProductId", "UpdatedAt", "UpdatedBy", "Value" },
                values: new object[,]
                {
                    { new Guid("03f7b5be-8bc8-4eb2-8adc-0588d29aef37"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "RAM", new Guid("e4a79a66-7bf6-4d0c-bc63-7f787f5a4b37"), null, null, "16GB LPDDR5 5200MHz" },
                    { new Guid("0fb2f6de-bf31-45f5-8670-0a307e1ebc16"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Số nhân", new Guid("9cf5b582-1d67-4cde-b693-18495df2da13"), null, null, "24 nhân (8P + 16E)" },
                    { new Guid("39f3be53-0d40-4cce-9714-3cfbe38e2466"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Trọng lượng", new Guid("d229df2c-637e-4af7-8f8b-864add863e61"), null, null, "1.12 kg" },
                    { new Guid("413ba064-64a6-4737-8f6d-56a7079fe3e5"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Màn hình", new Guid("7d65f277-8ee0-4565-929e-b3560e1ec8c8"), null, null, "17\" QHD+ 240Hz" },
                    { new Guid("4ad49b05-0ccb-4f5f-870f-bc262de91f49"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Kết nối", new Guid("829af3be-473d-4407-a1b4-221cefcbb40f"), null, null, "Bluetooth / Logi Bolt" },
                    { new Guid("97a04fdf-4d0f-4a51-ba24-4f768a2fb9bd"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Màn hình", new Guid("d0bd0b3f-34b6-4cf2-a0e7-6a4a0d72ab35"), null, null, "OLED 13.5\" 3K2K cảm ứng" },
                    { new Guid("a5f2dbe3-6186-4f66-b7b1-f18d6a78a2af"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Tần số quét", new Guid("9777084f-78f5-4f9b-9af5-7782251c1c97"), null, null, "144Hz (OC 160Hz)" },
                    { new Guid("a9ff2544-6b3b-4cc0-8f5d-9221a3721e4a"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "GPU", new Guid("0af8fe75-5fb6-4ef4-9de8-9c64979b1f8b"), null, null, "NVIDIA GeForce RTX 4070 8GB" },
                    { new Guid("bcb8d739-7e57-4d3b-86dd-57e633f0cacb"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Tốc độ đọc", new Guid("d8a66d65-3432-4b46-88b3-4891e26ad336"), null, null, "7450MB/s" },
                    { new Guid("d71d0bfd-8747-4a43-8f64-88d0c0ff2c28"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "VRAM", new Guid("b2511ad3-68af-4bc0-8eba-3150ce9eeb43"), null, null, "24GB GDDR6X" },
                    { new Guid("da8c4a09-6c75-48b8-85c9-975f35d4051a"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Socket", new Guid("f5db51be-6a5d-44f4-8d37-478255537c65"), null, null, "AM5" },
                    { new Guid("f8a9cf1a-968e-4d4c-9cd9-4eab6c0e7017"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "CPU", new Guid("e4a79a66-7bf6-4d0c-bc63-7f787f5a4b37"), null, null, "Intel Core i7-1360P" }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d2194ade-4a9a-437c-a66e-108b0c23e80a", "AQAAAAEAACcQAAAAEDzT8hYwET4qkOF4i/Dy6PCjPSx4sm4fRilNBgVZj5i6kwZtCSDF6bkwu5rBkJs2zA==", "333aa50f-f08e-46b0-820a-96aaaf89d768" });
        }
    }
}

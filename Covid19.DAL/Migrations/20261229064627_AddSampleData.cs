using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Covid19.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddSampleData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "TinhTrang",
                columns: new[] { "MaTT", "TenTT" },
                values: new object[,]
                {
                    { 1, "Âm Tính" },
                    { 2, "Dương Tính" },
                    { 3, "Tái Nhiễm" }
                });

            migrationBuilder.InsertData(
                table: "BenhNhan",
                columns: new[] { "MaBN", "BNTXG", "GhiChu", "MaTT", "TenBN" },
                values: new object[,]
                {
                    { "BN1342", null, "Sau khi trở về từ khu cách ly tập trung để cách ly tại nhà, bệnh nhân 1342 không tuân thủ quy định.", 2, "Nguyễn Văn A" },
                    { "BN1347", "BN1342", "Nhập cảnh trên chuyến bay VN5301 từ Nhật – Cần Thơ – Sài Gòn; cách ly tại khu cách ly của hãng hàng không Vietnam Airlines.", 2, "Nguyễn Văn B" },
                    { "BN1515", null, "Từ Qatar nhập cảnh Sân bay Tân Sơn Nhất trên chuyến bay QR970 ngày 9/1/2021; cách ly ngay sau khi nhập cảnh tại TP. Hồ Chí Minh.", 2, "Nguyễn Văn C" },
                    { "BN2222", "BN1347", "Tiếp xúc gần với bệnh nhân 1347.", 3, "Nguyễn Văn D" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BenhNhan",
                keyColumn: "MaBN",
                keyValue: "BN1342");

            migrationBuilder.DeleteData(
                table: "BenhNhan",
                keyColumn: "MaBN",
                keyValue: "BN1347");

            migrationBuilder.DeleteData(
                table: "BenhNhan",
                keyColumn: "MaBN",
                keyValue: "BN1515");

            migrationBuilder.DeleteData(
                table: "BenhNhan",
                keyColumn: "MaBN",
                keyValue: "BN2222");

            migrationBuilder.DeleteData(
                table: "TinhTrang",
                keyColumn: "MaTT",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TinhTrang",
                keyColumn: "MaTT",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TinhTrang",
                keyColumn: "MaTT",
                keyValue: 3);
        }
    }
}

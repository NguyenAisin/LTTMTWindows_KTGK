using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Covid19.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TinhTrang",
                columns: table => new
                {
                    MaTT = table.Column<int>(type: "int", nullable: false),
                    TenTT = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TinhTrang", x => x.MaTT);
                });

            migrationBuilder.CreateTable(
                name: "BenhNhan",
                columns: table => new
                {
                    MaBN = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    TenBN = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    MaTT = table.Column<int>(type: "int", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BNTXG = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BenhNhan", x => x.MaBN);
                    table.ForeignKey(
                        name: "FK_BenhNhan_TinhTrang_MaTT",
                        column: x => x.MaTT,
                        principalTable: "TinhTrang",
                        principalColumn: "MaTT",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BenhNhan_MaTT",
                table: "BenhNhan",
                column: "MaTT");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BenhNhan");

            migrationBuilder.DropTable(
                name: "TinhTrang");
        }
    }
}

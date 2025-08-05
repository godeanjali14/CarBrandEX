using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarBrandEX.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BrandTbl",
                columns: table => new
                {
                    BrandID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BrandName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BrandTbl", x => x.BrandID);
                });

            migrationBuilder.CreateTable(
                name: "CityTbl",
                columns: table => new
                {
                    CityID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CityName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CityTbl", x => x.CityID);
                });

            migrationBuilder.CreateTable(
                name: "CarTbl",
                columns: table => new
                {
                    CarID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CarName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CarDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BrandID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarTbl", x => x.CarID);
                    table.ForeignKey(
                        name: "FK_CarTbl_BrandTbl_BrandID",
                        column: x => x.BrandID,
                        principalTable: "BrandTbl",
                        principalColumn: "BrandID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CarOwnerTbl",
                columns: table => new
                {
                    CarOwnerID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CarOwnerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    
                    CarID = table.Column<long>(type: "bigint", nullable: true),
                    CityID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarOwnerTbl", x => x.CarOwnerID);
                    table.ForeignKey(
                        name: "FK_CarOwnerTbl_CarTbl_CarID",
                        column: x => x.CarID,
                        principalTable: "CarTbl",
                        principalColumn: "CarID");
                    table.ForeignKey(
                        name: "FK_CarOwnerTbl_CityTbl_CityID",
                        column: x => x.CityID,
                        principalTable: "CityTbl",
                        principalColumn: "CityID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CarOwnerTbl_CarID",
                table: "CarOwnerTbl",
                column: "CarID");

            migrationBuilder.CreateIndex(
                name: "IX_CarOwnerTbl_CityID",
                table: "CarOwnerTbl",
                column: "CityID");

            migrationBuilder.CreateIndex(
                name: "IX_CarTbl_BrandID",
                table: "CarTbl",
                column: "BrandID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CarOwnerTbl");

            migrationBuilder.DropTable(
                name: "CarTbl");

            migrationBuilder.DropTable(
                name: "CityTbl");

            migrationBuilder.DropTable(
                name: "BrandTbl");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIMPEDAK.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AlatKesehatans",
                columns: table => new
                {
                    IdAlat = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NamaAlat = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Kategori = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Satuan = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    JumlahStok = table.Column<int>(type: "int", nullable: false),
                    StokMinimum = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlatKesehatans", x => x.IdAlat);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    IdUser = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nama = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.IdUser);
                });

            migrationBuilder.CreateTable(
                name: "BarangMasuks",
                columns: table => new
                {
                    IdMasuk = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IdAlat = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    JumlahMasuk = table.Column<int>(type: "int", nullable: false),
                    TanggalMasuk = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Supplier = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Keterangan = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BarangMasuks", x => x.IdMasuk);
                    table.ForeignKey(
                        name: "FK_BarangMasuks_AlatKesehatans_IdAlat",
                        column: x => x.IdAlat,
                        principalTable: "AlatKesehatans",
                        principalColumn: "IdAlat",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Permintaans",
                columns: table => new
                {
                    IdPermintaan = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IdUser = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IdAlat = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TanggalMinta = table.Column<DateTime>(type: "datetime2", nullable: false),
                    JumlahMinta = table.Column<int>(type: "int", nullable: false),
                    StatusPermintaan = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AlasanTolak = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permintaans", x => x.IdPermintaan);
                    table.ForeignKey(
                        name: "FK_Permintaans_AlatKesehatans_IdAlat",
                        column: x => x.IdAlat,
                        principalTable: "AlatKesehatans",
                        principalColumn: "IdAlat",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Permintaans_Users_IdUser",
                        column: x => x.IdUser,
                        principalTable: "Users",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Distribusis",
                columns: table => new
                {
                    IdDistribusi = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IdPermintaan = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IdUser = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TanggalDistribusi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    JumlahKeluar = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Distribusis", x => x.IdDistribusi);
                    table.ForeignKey(
                        name: "FK_Distribusis_Permintaans_IdPermintaan",
                        column: x => x.IdPermintaan,
                        principalTable: "Permintaans",
                        principalColumn: "IdPermintaan",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Distribusis_Users_IdUser",
                        column: x => x.IdUser,
                        principalTable: "Users",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BarangMasuks_IdAlat",
                table: "BarangMasuks",
                column: "IdAlat");

            migrationBuilder.CreateIndex(
                name: "IX_Distribusis_IdPermintaan",
                table: "Distribusis",
                column: "IdPermintaan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Distribusis_IdUser",
                table: "Distribusis",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_Permintaans_IdAlat",
                table: "Permintaans",
                column: "IdAlat");

            migrationBuilder.CreateIndex(
                name: "IX_Permintaans_IdUser",
                table: "Permintaans",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BarangMasuks");

            migrationBuilder.DropTable(
                name: "Distribusis");

            migrationBuilder.DropTable(
                name: "Permintaans");

            migrationBuilder.DropTable(
                name: "AlatKesehatans");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerKlinigiOtomasyonu.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class YoneticiSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Personeller",
                columns: new[] { "Id", "Ad", "AktifMi", "Eposta", "KayitTarihi", "KullaniciAdi", "Rol", "SifreHash", "Soyad", "Telefon" },
                values: new object[] { 1, "Sistem", true, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin", 0, "100000.BF/9KGq1iLNq/U4+qfb/NQ==.uOv5jRGgTWLAG648615/8yFvstJaKuoGebSB1sn8DvU=", "Yöneticisi", "05000000000" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Personeller",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}

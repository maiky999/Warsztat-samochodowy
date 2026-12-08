using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarWorkshop.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreServices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "Description", "DurationMinutes", "Name", "Price" },
                values: new object[,]
                {
                    { 6, "Nowa mapa sterownika bez zmian w osprzęcie, pomiar na hamowni przed i po.", 240, "Chiptuning Stage 1", 1200 },
                    { 7, "Mapa pod sportowy wydech, dolot i intercooler, pomiar na hamowni.", 360, "Chiptuning Stage 2", 2200 },
                    { 8, "Wykres mocy i momentu obrotowego.", 60, "Pomiar mocy na hamowni", 300 },
                    { 9, "Pasek z napinaczem, rolkami i pompą wody.", 300, "Wymiana rozrządu", 1400 },
                    { 10, "Tarcza, docisk i łożysko oporowe.", 360, "Wymiana sprzęgła", 1100 },
                    { 11, "Odgrzybianie, uzupełnienie czynnika i kontrola szczelności.", 60, "Serwis klimatyzacji", 200 },
                    { 12, "Ustawienie zbieżności i pochylenia kół.", 60, "Geometria kół", 150 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 12);
        }
    }
}

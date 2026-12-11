using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalk.API.Migrations
{
    /// <inheritdoc />
    public partial class Dataseedingfordifficultiesandregions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("56c0a89c-f72f-40f4-ba03-3325b6655ee0"), "Hard" },
                    { new Guid("649dd209-0cb8-41b2-88d7-e460ffe31ce4"), "Medium" },
                    { new Guid("b8bc5e08-d71c-4f41-8f29-ba464130325f"), "Easy" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("304c4e1d-a75e-4422-910f-2091970315e3"), "AKL", "Auckland", "Auckland image" },
                    { new Guid("30ee17fe-e5c0-4804-855e-0cb749d1c09c"), "STL", "Southland", "Southland image" },
                    { new Guid("3dd7a27d-f057-4bfa-b70b-c0a6b139ed9d"), "BOP", "Bay Of Plenty", null },
                    { new Guid("8fba4bba-a1ba-4c7e-b55d-d1c4134ae8aa"), "NTL", "Northland", "Northland Image" },
                    { new Guid("df65e660-314c-4c96-8899-a8650fc2e705"), "NSN", "Nelson", "Nelson image" },
                    { new Guid("fafacfe7-61e2-42a8-93f2-79283f27495e"), "WGN", "Wellington", "Wellington image" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("56c0a89c-f72f-40f4-ba03-3325b6655ee0"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("649dd209-0cb8-41b2-88d7-e460ffe31ce4"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("b8bc5e08-d71c-4f41-8f29-ba464130325f"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("304c4e1d-a75e-4422-910f-2091970315e3"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("30ee17fe-e5c0-4804-855e-0cb749d1c09c"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("3dd7a27d-f057-4bfa-b70b-c0a6b139ed9d"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("8fba4bba-a1ba-4c7e-b55d-d1c4134ae8aa"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("df65e660-314c-4c96-8899-a8650fc2e705"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("fafacfe7-61e2-42a8-93f2-79283f27495e"));
        }
    }
}

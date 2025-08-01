using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GazpromBackendTest.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "suppliers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_suppliers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "offers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Brand = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RegistrationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    SupplierId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_offers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_offers_suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "suppliers",
                columns: new[] { "Id", "CreatedDate", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Global Logistics Inc." },
                    { 2, new DateTime(2023, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tech Solutions Ltd." },
                    { 3, new DateTime(2023, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Eco Products Co." },
                    { 4, new DateTime(2023, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Innovate Supply Chain" },
                    { 5, new DateTime(2023, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Prime Manufacturers" },
                    { 6, new DateTime(2023, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Future Ventures Group" },
                    { 7, new DateTime(2023, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Alpha Distributors" },
                    { 8, new DateTime(2023, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Beta Components" },
                    { 9, new DateTime(2023, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sigma Services LLC" },
                    { 10, new DateTime(2023, 10, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Delta Innovations" },
                    { 11, new DateTime(2023, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Evergreen Supplies" },
                    { 12, new DateTime(2023, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Peak Performance Parts" },
                    { 13, new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "United Industrial" },
                    { 14, new DateTime(2024, 2, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dynamic Solutions AG" },
                    { 15, new DateTime(2024, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nexus Global Corp." }
                });

            migrationBuilder.InsertData(
                table: "offers",
                columns: new[] { "Id", "Brand", "Model", "RegistrationDate", "SupplierId" },
                values: new object[,]
                {
                    { 1, "Apple", "Macbook m3 pro", new DateTime(2023, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 2, "Apple", "Macbook m4 pro", new DateTime(2023, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 3, "Apple", "Macbook m1 pro", new DateTime(2023, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 4, "Apple", "Macbook m3 pro", new DateTime(2023, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 5, "Apple", "Macbook m2 pro", new DateTime(2023, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Offers_Brand",
                table: "offers",
                column: "Brand");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_Model",
                table: "offers",
                column: "Model");

            migrationBuilder.CreateIndex(
                name: "IX_offers_SupplierId",
                table: "offers",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_Name",
                table: "suppliers",
                column: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "offers");

            migrationBuilder.DropTable(
                name: "suppliers");
        }
    }
}

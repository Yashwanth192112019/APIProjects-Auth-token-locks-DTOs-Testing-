using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace assessmentonAPI.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Areas",
                columns: table => new
                {
                    AreaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AreaName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pincode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Areas", x => x.AreaId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "PGs",
                columns: table => new
                {
                    PGId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PGName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Rent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AvailableFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AreaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PGs", x => x.PGId);
                    table.ForeignKey(
                        name: "FK_PGs_Areas_AreaId",
                        column: x => x.AreaId,
                        principalTable: "Areas",
                        principalColumn: "AreaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Facilities",
                columns: table => new
                {
                    FacilityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FacilityName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    ExtraCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PGId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Facilities", x => x.FacilityId);
                    table.ForeignKey(
                        name: "FK_Facilities_PGs_PGId",
                        column: x => x.PGId,
                        principalTable: "PGs",
                        principalColumn: "PGId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Areas",
                columns: new[] { "AreaId", "AreaName", "City", "Pincode", "State" },
                values: new object[,]
                {
                    { 1, "Koramangala", "Bengaluru", "560034", "Karnataka" },
                    { 2, "Madhapur", "Hyderabad", "500081", "Telangana" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Email", "PasswordHash", "Role", "UserName" },
                values: new object[,]
                {
                    { "U001", "admin@pgportal.com", "hashed123", "Admin", "AdminMaster" },
                    { "U002", "owner@pgportal.com", "hashed456", "Owner", "OwnerRaj" },
                    { "U003", "tenant@pgportal.com", "hashed789", "Tenant", "TenantMeera" }
                });

            migrationBuilder.InsertData(
                table: "PGs",
                columns: new[] { "PGId", "Address", "AreaId", "AvailableFrom", "PGName", "Rent" },
                values: new object[,]
                {
                    { 1, "12, Koramangala 5th Block", 1, new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sunrise PG", 8000m },
                    { 2, "45, Madhapur Road", 2, new DateTime(2025, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Comfort Stay", 7000m }
                });

            migrationBuilder.InsertData(
                table: "Facilities",
                columns: new[] { "FacilityId", "Description", "ExtraCost", "FacilityName", "IsAvailable", "PGId" },
                values: new object[,]
                {
                    { 1, "High speed internet", 0m, "WiFi", true, 1 },
                    { 2, "Two-wheeler parking", 0m, "Parking", true, 1 },
                    { 3, "Washing machine available", 0m, "Laundry", true, 2 },
                    { 4, "24/7 Security", 0m, "CCTV", true, 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Facilities_PGId",
                table: "Facilities",
                column: "PGId");

            migrationBuilder.CreateIndex(
                name: "IX_PGs_AreaId",
                table: "PGs",
                column: "AreaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Facilities");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "PGs");

            migrationBuilder.DropTable(
                name: "Areas");
        }
    }
}

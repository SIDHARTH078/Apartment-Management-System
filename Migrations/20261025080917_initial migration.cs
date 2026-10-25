using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apartment_Management_System.Migrations
{
    /// <inheritdoc />
    public partial class initialmigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Residents",
                columns: table => new
                {
                    Flat_Number = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    Resident_Type = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                    Owner_Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Regn_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Flat_Type = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    Sqft = table.Column<int>(type: "int", nullable: false),
                    Alt_Address = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Mobile_Number = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    First_Payment = table.Column<DateOnly>(type: "date", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Residents", x => x.Flat_Number);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Residents");
        }
    }
}

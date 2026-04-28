using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpressVoitures.Data.Migrations
{
    /// <inheritdoc />
    public partial class MoveSaleAvailabilityDateToVehicleFile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SaleAvailabilityDate",
                table: "Listings");

            migrationBuilder.AddColumn<DateOnly>(
                name: "SaleAvailabilityDate",
                table: "VehicleFiles",
                type: "date",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SaleAvailabilityDate",
                table: "VehicleFiles");

            migrationBuilder.AddColumn<DateOnly>(
                name: "SaleAvailabilityDate",
                table: "Listings",
                type: "date",
                nullable: true);
        }
    }
}

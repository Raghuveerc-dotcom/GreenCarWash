using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GreenCarWash.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixBookingAddOnRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookingAddOns_AddOns_AddOnId1",
                table: "BookingAddOns");

            migrationBuilder.DropForeignKey(
                name: "FK_BookingAddOns_Bookings_BookingId1",
                table: "BookingAddOns");

            migrationBuilder.DropIndex(
                name: "IX_BookingAddOns_AddOnId1",
                table: "BookingAddOns");

            migrationBuilder.DropIndex(
                name: "IX_BookingAddOns_BookingId1",
                table: "BookingAddOns");

            migrationBuilder.DropColumn(
                name: "AddOnId1",
                table: "BookingAddOns");

            migrationBuilder.DropColumn(
                name: "BookingId1",
                table: "BookingAddOns");

            migrationBuilder.AlterColumn<decimal>(
                name: "Longitude",
                table: "Bookings",
                type: "decimal(9,6)",
                precision: 9,
                scale: 6,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Latitude",
                table: "Bookings",
                type: "decimal(9,6)",
                precision: 9,
                scale: 6,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BookingId",
                table: "AddOns",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AddOns_BookingId",
                table: "AddOns",
                column: "BookingId");

            migrationBuilder.AddForeignKey(
                name: "FK_AddOns_Bookings_BookingId",
                table: "AddOns",
                column: "BookingId",
                principalTable: "Bookings",
                principalColumn: "BookingId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AddOns_Bookings_BookingId",
                table: "AddOns");

            migrationBuilder.DropIndex(
                name: "IX_AddOns_BookingId",
                table: "AddOns");

            migrationBuilder.DropColumn(
                name: "BookingId",
                table: "AddOns");

            migrationBuilder.AlterColumn<decimal>(
                name: "Longitude",
                table: "Bookings",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(9,6)",
                oldPrecision: 9,
                oldScale: 6,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Latitude",
                table: "Bookings",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(9,6)",
                oldPrecision: 9,
                oldScale: 6,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AddOnId1",
                table: "BookingAddOns",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BookingId1",
                table: "BookingAddOns",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_BookingAddOns_AddOnId1",
                table: "BookingAddOns",
                column: "AddOnId1");

            migrationBuilder.CreateIndex(
                name: "IX_BookingAddOns_BookingId1",
                table: "BookingAddOns",
                column: "BookingId1");

            migrationBuilder.AddForeignKey(
                name: "FK_BookingAddOns_AddOns_AddOnId1",
                table: "BookingAddOns",
                column: "AddOnId1",
                principalTable: "AddOns",
                principalColumn: "AddOnId");

            migrationBuilder.AddForeignKey(
                name: "FK_BookingAddOns_Bookings_BookingId1",
                table: "BookingAddOns",
                column: "BookingId1",
                principalTable: "Bookings",
                principalColumn: "BookingId");
        }
    }
}

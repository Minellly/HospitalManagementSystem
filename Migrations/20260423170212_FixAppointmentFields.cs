using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HospitalManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class FixAppointmentFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Appointments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "Id", "AppointmentDate", "Description", "DoctorId", "PatientId", "Status" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 4, 24, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3225), "Genel Kontrol - Muayene 1", 2, 1, null },
                    { 2, new DateTime(2026, 4, 25, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3245), "Genel Kontrol - Muayene 2", 3, 2, null },
                    { 3, new DateTime(2026, 4, 26, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3247), "Genel Kontrol - Muayene 3", 4, 3, null },
                    { 4, new DateTime(2026, 4, 27, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3248), "Genel Kontrol - Muayene 4", 5, 4, null },
                    { 5, new DateTime(2026, 4, 28, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3249), "Genel Kontrol - Muayene 5", 6, 5, null },
                    { 6, new DateTime(2026, 4, 29, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3251), "Genel Kontrol - Muayene 6", 7, 6, null },
                    { 7, new DateTime(2026, 4, 30, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3253), "Genel Kontrol - Muayene 7", 8, 7, null },
                    { 8, new DateTime(2026, 5, 1, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3254), "Genel Kontrol - Muayene 8", 9, 8, null },
                    { 9, new DateTime(2026, 5, 2, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3255), "Genel Kontrol - Muayene 9", 10, 9, null },
                    { 10, new DateTime(2026, 5, 3, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3257), "Genel Kontrol - Muayene 10", 1, 10, null },
                    { 11, new DateTime(2026, 5, 4, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3258), "Genel Kontrol - Muayene 11", 2, 11, null },
                    { 12, new DateTime(2026, 5, 5, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3260), "Genel Kontrol - Muayene 12", 3, 12, null },
                    { 13, new DateTime(2026, 5, 6, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3261), "Genel Kontrol - Muayene 13", 4, 13, null },
                    { 14, new DateTime(2026, 5, 7, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3262), "Genel Kontrol - Muayene 14", 5, 14, null },
                    { 15, new DateTime(2026, 5, 8, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3263), "Genel Kontrol - Muayene 15", 6, 15, null },
                    { 16, new DateTime(2026, 5, 9, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3264), "Genel Kontrol - Muayene 16", 7, 16, null },
                    { 17, new DateTime(2026, 5, 10, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3265), "Genel Kontrol - Muayene 17", 8, 17, null },
                    { 18, new DateTime(2026, 5, 11, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3267), "Genel Kontrol - Muayene 18", 9, 18, null },
                    { 19, new DateTime(2026, 5, 12, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3268), "Genel Kontrol - Muayene 19", 10, 19, null },
                    { 20, new DateTime(2026, 5, 13, 20, 2, 11, 211, DateTimeKind.Local).AddTicks(3270), "Genel Kontrol - Muayene 20", 1, 20, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Appointments");
        }
    }
}

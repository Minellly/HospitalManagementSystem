using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class FinalProfessionalSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 21,
                column: "FullName",
                value: "Dr. Selçuk İnanlı");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 22,
                column: "FullName",
                value: "Dr. Fevzi Özgönül");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 23,
                column: "FullName",
                value: "Dr. Gökhan Mamur");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 24,
                column: "FullName",
                value: "Dr. Ayşegül Çoruhlu");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 25,
                column: "FullName",
                value: "Dr. Serkan Aygın");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 26,
                column: "FullName",
                value: "Dr. Koray Erdoğan");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 27,
                column: "FullName",
                value: "Dr. Alp Arslan");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 28,
                column: "FullName",
                value: "Dr. Belma Bayar");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 29,
                column: "FullName",
                value: "Dr. Cihan Aksoy");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 30,
                column: "FullName",
                value: "Dr. Deniz Şener");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 31,
                column: "FullName",
                value: "Dr. Emre Arslan");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 32,
                column: "FullName",
                value: "Dr. Fahrettin Koca");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 33,
                column: "FullName",
                value: "Dr. Günseli Baş");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 34,
                column: "FullName",
                value: "Dr. Hande Ulusal");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 35,
                column: "FullName",
                value: "Dr. Itır Erhart");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 36,
                column: "FullName",
                value: "Dr. Jale Necdet");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 37,
                column: "FullName",
                value: "Dr. Kerem Dündar");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 38,
                column: "FullName",
                value: "Dr. Lale Ergene");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 39,
                column: "FullName",
                value: "Dr. Mert Dumantepe");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 40,
                column: "FullName",
                value: "Dr. Neslihan İskit");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 41,
                column: "FullName",
                value: "Dr. Orhan Kural");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 42,
                column: "FullName",
                value: "Dr. Pelin Alp");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 43,
                column: "FullName",
                value: "Dr. Rıza Nur");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 44,
                column: "FullName",
                value: "Dr. Sadi Konuk");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 45,
                column: "FullName",
                value: "Dr. Tevfik Özlü");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 46,
                column: "FullName",
                value: "Dr. Umut Akyol");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 47,
                column: "FullName",
                value: "Dr. Vefik Uluç");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 48,
                column: "FullName",
                value: "Dr. Yahya Laleli");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 49,
                column: "FullName",
                value: "Dr. Zehra Neşe");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 50,
                column: "FullName",
                value: "Dr. Ahmet Mete");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1961, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-201-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1962, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-202-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1963, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-203-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1964, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-204-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1965, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-205-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1966, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-206-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1967, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-207-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1968, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-208-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1969, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-209-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1970, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-210-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1971, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-211-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1972, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-212-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1973, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-213-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1974, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-214-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1975, 4, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-215-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1976, 5, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pınar Deniz", "0532-216-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1977, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kaan Urgancıoğlu", "0532-217-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1978, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Beren Saat", "0532-218-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1979, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kıvanç Tatlıtuğ", "0532-219-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1980, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hazal Kaya", "0532-220-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1981, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aras Bulut İynemli", "0532-221-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1982, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dilan Çiçek Deniz", "0532-222-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1983, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Çağatay Ulusoy", "0532-223-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1984, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Serenay Sarıkaya", "0532-224-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1985, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Halit Ergenç", "0532-225-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1986, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bergüzar Korel", "0532-226-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1987, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kenan İmirzalıoğlu", "0532-227-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1988, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sinem Kobal", "0532-228-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1989, 6, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Burak Özçivit", "0532-229-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1990, 7, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Fahriye Evcen", "0532-230-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1991, 8, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Neslihan Atagül", "0532-231-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1992, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kadir Doğulu", "0532-232-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1993, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Eda Ece", "0532-233-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1994, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Şevval Sam", "0532-234-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1995, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Onur Tuna", "0532-235-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1996, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Taner Ölmez", "0532-236-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1997, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sinem Ünsal", "0532-237-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1998, 3, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Biran Damla Yılmaz", "0532-238-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1999, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Engin Akyürek", "0532-239-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(2000, 5, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tuba Büyüküstün", "0532-240-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(2001, 6, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Demit Özdemir", "0532-241-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(2002, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Can Yaman", "0532-242-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(2003, 8, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Özge Gürel", "0532-243-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(2004, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Serkan Çayoğlu", "0532-244-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1960, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Alina Boz", "0532-245-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1961, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tarık Emir Tekin", "0532-246-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1962, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Melis Sezen", "0532-247-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1963, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cansu Dere", "0532-248-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1964, 2, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Caner Cindoruk", "0532-249-4455" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1965, 3, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Berkay Ateş", "0532-250-4455" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 21,
                column: "FullName",
                value: "Dr. Specialist_21");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 22,
                column: "FullName",
                value: "Dr. Specialist_22");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 23,
                column: "FullName",
                value: "Dr. Specialist_23");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 24,
                column: "FullName",
                value: "Dr. Specialist_24");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 25,
                column: "FullName",
                value: "Dr. Specialist_25");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 26,
                column: "FullName",
                value: "Dr. Specialist_26");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 27,
                column: "FullName",
                value: "Dr. Specialist_27");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 28,
                column: "FullName",
                value: "Dr. Specialist_28");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 29,
                column: "FullName",
                value: "Dr. Specialist_29");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 30,
                column: "FullName",
                value: "Dr. Specialist_30");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 31,
                column: "FullName",
                value: "Dr. Specialist_31");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 32,
                column: "FullName",
                value: "Dr. Specialist_32");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 33,
                column: "FullName",
                value: "Dr. Specialist_33");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 34,
                column: "FullName",
                value: "Dr. Specialist_34");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 35,
                column: "FullName",
                value: "Dr. Specialist_35");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 36,
                column: "FullName",
                value: "Dr. Specialist_36");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 37,
                column: "FullName",
                value: "Dr. Specialist_37");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 38,
                column: "FullName",
                value: "Dr. Specialist_38");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 39,
                column: "FullName",
                value: "Dr. Specialist_39");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 40,
                column: "FullName",
                value: "Dr. Specialist_40");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 41,
                column: "FullName",
                value: "Dr. Specialist_41");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 42,
                column: "FullName",
                value: "Dr. Specialist_42");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 43,
                column: "FullName",
                value: "Dr. Specialist_43");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 44,
                column: "FullName",
                value: "Dr. Specialist_44");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 45,
                column: "FullName",
                value: "Dr. Specialist_45");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 46,
                column: "FullName",
                value: "Dr. Specialist_46");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 47,
                column: "FullName",
                value: "Dr. Specialist_47");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 48,
                column: "FullName",
                value: "Dr. Specialist_48");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 49,
                column: "FullName",
                value: "Dr. Specialist_49");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 50,
                column: "FullName",
                value: "Dr. Specialist_50");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1971, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-101-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1972, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-102-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1973, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-103-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1974, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-104-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1975, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-105-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1976, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-106-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1977, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-107-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1978, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-108-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1979, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-109-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1980, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-110-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1981, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-111-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1982, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-112-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1983, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-113-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1984, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-114-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BirthDate", "Phone" },
                values: new object[] { new DateTime(1985, 4, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532-115-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1986, 5, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_16", "0532-116-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1987, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_17", "0532-117-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1988, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_18", "0532-118-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1989, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_19", "0532-119-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1990, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_20", "0532-120-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1991, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_21", "0532-121-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1992, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_22", "0532-122-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1993, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_23", "0532-123-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1994, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_24", "0532-124-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1995, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_25", "0532-125-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1996, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_26", "0532-126-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1997, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_27", "0532-127-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1998, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_28", "0532-128-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1999, 6, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_29", "0532-129-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(2000, 7, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_30", "0532-130-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(2001, 8, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_31", "0532-131-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(2002, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_32", "0532-132-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(2003, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_33", "0532-133-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(2004, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_34", "0532-134-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(2005, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_35", "0532-135-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(2006, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_36", "0532-136-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(2007, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_37", "0532-137-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(2008, 3, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_38", "0532-138-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(2009, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_39", "0532-139-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1970, 5, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_40", "0532-140-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1971, 6, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_41", "0532-141-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1972, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_42", "0532-142-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1973, 8, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_43", "0532-143-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1974, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_44", "0532-144-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1975, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_45", "0532-145-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1976, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_46", "0532-146-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1977, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_47", "0532-147-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1978, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_48", "0532-148-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1979, 2, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_49", "0532-149-0000" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "BirthDate", "FullName", "Phone" },
                values: new object[] { new DateTime(1980, 3, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patient_User_50", "0532-150-0000" });
        }
    }
}

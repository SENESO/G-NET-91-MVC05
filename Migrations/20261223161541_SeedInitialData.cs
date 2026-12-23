using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GymManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "Id", "CreatedAt", "DateOfBirth", "Email", "Gender", "JoinDate", "Name", "Phone", "Photo", "UpdatedAt", "Address_BuildingNumber", "Address_City", "Address_Street" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1998, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "omar.adel@mail.com", 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Omar Adel", "01098765432", null, null, 12, "Cairo", "Tahrir Street" },
                    { 2, new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2000, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "nour.samy@mail.com", 2, new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nour Samy", "01198765432", null, null, 8, "Giza", "Nile Street" },
                    { 3, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2000, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "ahmed@example.com", 1, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ahmed Mohamed", "01012345678", null, null, 25, "Cairo", "Nasr City" }
                });

            migrationBuilder.InsertData(
                table: "Plans",
                columns: new[] { "Id", "Description", "DurationDays", "IsActive", "Name", "PlanType", "Price", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Full gym floor access during staffed hours.", 30, true, "Basic Monthly", 1, 700m, null },
                    { 2, "Gym floor + group classes, one free PT session.", 90, true, "Standard Quarterly", 2, 1800m, null },
                    { 3, "Unlimited classes, locker and a monthly body scan.", 180, true, "Premium Half-Year", 3, 3200m, null },
                    { 4, "Everything included, 4 PT sessions and guest passes.", 365, true, "Annual Elite", 4, 5500m, null },
                    { 5, "Off-peak access for students with a valid ID.", 30, false, "Student Monthly", 1, 450m, null }
                });

            migrationBuilder.InsertData(
                table: "Trainers",
                columns: new[] { "Id", "CreatedAt", "DateOfBirth", "Email", "Gender", "HireDate", "Name", "Phone", "Speciality", "UpdatedAt", "Address_BuildingNumber", "Address_City", "Address_Street" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1990, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "ahmed.ali@gym.com", 1, new DateTime(2023, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ahmed Ali", "01012345678", 1, null, 12, "Giza", "Tahrir" },
                    { 2, new DateTime(2021, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1995, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "sara.mahmoud@gym.com", 2, new DateTime(2021, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sara Mahmoud", "01123456789", 2, null, 45, "Cairo", "Abbas El Akkad" },
                    { 3, new DateTime(2019, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1988, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "omar.hassan@gym.com", 1, new DateTime(2019, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Omar Hassan", "01234567890", 4, null, 8, "Cairo", "Road 9" },
                    { 4, new DateTime(2020, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1992, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "mona.khaled@gym.com", 2, new DateTime(2020, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mona Khaled", "01098765432", 3, null, 22, "Cairo", "El Merghany" },
                    { 5, new DateTime(2022, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1994, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "youssef.samir@gym.com", 1, new DateTime(2022, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Youssef Samir", "01187654321", 5, null, 5, "Giza", "Syria" },
                    { 6, new DateTime(2023, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1997, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "nour.elsayed@gym.com", 2, new DateTime(2023, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nour Elsayed", "01276543210", 6, null, 17, "Alexandria", "Fouad" }
                });

            migrationBuilder.InsertData(
                table: "MemberPlans",
                columns: new[] { "Id", "EndDate", "MemberId", "PlanId", "StartDate" },
                values: new object[] { 1, new DateTime(2027, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 4, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "Sessions",
                columns: new[] { "Id", "Capacity", "CreatedAt", "Description", "EndDate", "StartDate", "TrainerId", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 15, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Strength basics for beginners", new DateTime(2027, 1, 5, 11, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 1, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), 1, null },
                    { 2, 20, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Morning yoga flow", new DateTime(2027, 1, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 1, 6, 8, 0, 0, 0, DateTimeKind.Unspecified), 2, null },
                    { 3, 12, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "CrossFit conditioning", new DateTime(2026, 12, 10, 19, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 18, 0, 0, 0, DateTimeKind.Unspecified), 3, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MemberPlans",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Plans",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Plans",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Plans",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Plans",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Sessions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Sessions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Sessions",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Trainers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Trainers",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Trainers",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Plans",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Trainers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Trainers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Trainers",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AdvSWEProject.Migrations
{
    /// <inheritdoc />
    public partial class initialClean : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Admins",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admins", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MembershipPlans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(700)", maxLength: 700, nullable: true),
                    Price = table.Column<double>(type: "float", nullable: false),
                    DurationInDays = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MembershipPlans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Trainers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Speciality = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Bio = table.Column<string>(type: "nvarchar(700)", maxLength: 700, nullable: true),
                    HireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trainers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(700)", maxLength: 700, nullable: true),
                    JoinDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    MembershipPlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Members_MembershipPlans_MembershipPlanId",
                        column: x => x.MembershipPlanId,
                        principalTable: "MembershipPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkoutClasses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(700)", maxLength: 700, nullable: true),
                    ScheduledAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DurationInMinutes = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    TrainerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkoutClasses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkoutClasses_Trainers_TrainerId",
                        column: x => x.TrainerId,
                        principalTable: "Trainers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<double>(type: "float", nullable: false),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MembershipPlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payments_MembershipPlans_MembershipPlanId",
                        column: x => x.MembershipPlanId,
                        principalTable: "MembershipPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Enrollment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EnrolledAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkoutClassId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enrollment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Enrollment_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Enrollment_WorkoutClasses_WorkoutClassId",
                        column: x => x.WorkoutClassId,
                        principalTable: "WorkoutClasses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Admins",
                columns: new[] { "Id", "PasswordHash", "Username" },
                values: new object[] { new Guid("00000000-0000-0000-0000-000000000001"), "$2a$11$Ife2qr7inZ4nUg5nu25ImuVD1.q7C5YHNd9.uo7N1ue6Mako/uiu2", "admin" });

            migrationBuilder.InsertData(
                table: "MembershipPlans",
                columns: new[] { "Id", "Description", "DurationInDays", "IsActive", "Name", "Price" },
                values: new object[,]
                {
                    { new Guid("11111111-aaaa-1111-aaaa-111111111111"), "Access to gym equipment during working hours with no additional services.", 30, true, "Basic Plan", 300.0 },
                    { new Guid("22222222-bbbb-2222-bbbb-222222222222"), "Includes full gym access plus group workout classes and basic trainer support.", 30, true, "Standard Plan", 500.0 },
                    { new Guid("33333333-cccc-3333-cccc-333333333333"), "Full access to gym, personalized workout plans, and dedicated trainer sessions.", 30, true, "Premium Plan", 900.0 },
                    { new Guid("44444444-dddd-4444-dddd-444444444444"), "3-month membership with discounted price and full access to all facilities.", 90, true, "Quarterly Plan", 1300.0 },
                    { new Guid("55555555-eeee-5555-eeee-555555555555"), "12-month membership with maximum savings, VIP support, and priority booking.", 365, true, "Annual Plan", 4500.0 }
                });

            migrationBuilder.InsertData(
                table: "Trainers",
                columns: new[] { "Id", "Bio", "Email", "FullName", "HireDate", "IsActive", "Phone", "Speciality" },
                values: new object[,]
                {
                    { new Guid("a1111111-1111-1111-1111-111111111111"), "Certified strength coach specializing in muscle building and performance improvement.", "ahmed.fitness@gym.com", "Ahmed Fathy", new DateTime(2021, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "01510020001", "Strength Training" },
                    { new Guid("b2222222-2222-2222-2222-222222222222"), "Expert in weight loss programs and cardiovascular fitness training.", "Ali.fit@gym.com", "Ali Sabry", new DateTime(2022, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "01025693647", "Weight Loss & Cardio" },
                    { new Guid("c3333333-3333-3333-3333-333333333333"), "Professional powerlifting coach with experience in competitive training.", "hema.power@gym.com", "Ibrahim Gaber", new DateTime(2020, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "01110025102", "Powerlifting" },
                    { new Guid("d4444444-4444-4444-4444-444444444444"), "Yoga instructor focused on flexibility, balance, and stress reduction.", "sameer.yoga@gym.com", "Sameer Abdallah", new DateTime(2019, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "01245023304", "Yoga & Flexibility" },
                    { new Guid("e5555555-5555-5555-5555-555555555555"), "CrossFit trainer specializing in high-intensity functional training programs.", "khaled.crossfit@gym.com", "Khaled Waleed", new DateTime(2023, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "01050241803", "CrossFit" }
                });

            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "Id", "Address", "Email", "FullName", "IsActive", "JoinDate", "MembershipPlanId", "PhoneNumber" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "Cairo, Egypt", "ahmedhassan001@gmail.com", "Ahmed Hassan", true, new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("11111111-aaaa-1111-aaaa-111111111111"), "01012345678" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Alexandria, Egypt", "mohamedali77@gmail.com", "Mohamed Ali", true, new DateTime(2023, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("22222222-bbbb-2222-bbbb-222222222222"), "01098765432" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "Giza, Egypt", "saraibrahim120@gmail.com", "Sara Ibrahim", true, new DateTime(2022, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("33333333-cccc-3333-cccc-333333333333"), "01122334455" },
                    { new Guid("44444444-4444-4444-4444-444444444444"), "Tanta, Egypt", "omarkhaled15@gmail.com", "Omar Khaled", true, new DateTime(2024, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("44444444-dddd-4444-dddd-444444444444"), "01234567890" }
                });

            migrationBuilder.InsertData(
                table: "WorkoutClasses",
                columns: new[] { "Id", "Description", "DurationInMinutes", "IsActive", "Name", "ScheduledAt", "TrainerId" },
                values: new object[,]
                {
                    { new Guid("2e56a424-21b9-4358-8543-22878f8bb3eb"), "High-energy dance workout combining fitness and fun Latin music.", 55, true, "Zumba Dance Fitness", new DateTime(2026, 5, 4, 16, 0, 0, 0, DateTimeKind.Unspecified), new Guid("d4444444-4444-4444-4444-444444444444") },
                    { new Guid("41a162c3-87bd-4118-b807-81d66ad24dde"), "Learn basic boxing techniques, footwork, and defensive movements.", 90, true, "Boxing Fundamentals", new DateTime(2026, 5, 3, 19, 0, 0, 0, DateTimeKind.Unspecified), new Guid("d4444444-4444-4444-4444-444444444444") },
                    { new Guid("5ef6c286-501a-4b87-982d-70a0cbd85e18"), "Early morning strength training session focused on compound movements.", 60, true, "Morning Strength", new DateTime(2026, 5, 1, 7, 0, 0, 0, DateTimeKind.Unspecified), new Guid("a1111111-1111-1111-1111-111111111111") },
                    { new Guid("6a2b3c4d-5e6f-7a8b-9c0d-1e2f3a4b5c6d"), "Daily CrossFit workout of the day combining strength and conditioning.", 50, true, "CrossFit WOD", new DateTime(2026, 5, 2, 17, 0, 0, 0, DateTimeKind.Unspecified), new Guid("e5555555-5555-5555-5555-555555555555") },
                    { new Guid("789ff493-9c8c-43be-9947-a740744cd919"), "Introduction to powerlifting with focus on squat, bench press, and deadlift.", 75, true, "Powerlifting Basics", new DateTime(2026, 5, 2, 11, 0, 0, 0, DateTimeKind.Unspecified), new Guid("c3333333-3333-3333-3333-333333333333") },
                    { new Guid("dd9a743f-05bd-4d0b-9263-e7c935fd9174"), "High-intensity cardio session designed to burn fat and improve endurance.", 45, true, "Cardio Blast", new DateTime(2026, 5, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new Guid("b2222222-2222-2222-2222-222222222222") }
                });

            migrationBuilder.InsertData(
                table: "Enrollment",
                columns: new[] { "Id", "EnrolledAt", "MemberId", "Status", "WorkoutClassId" },
                values: new object[,]
                {
                    { new Guid("0014b0b4-a56b-42ba-a51f-c3098f419cde"), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("44444444-4444-4444-4444-444444444444"), "Cancelled", new Guid("2e56a424-21b9-4358-8543-22878f8bb3eb") },
                    { new Guid("4299e075-269c-4c40-9a8a-2bfc60347e59"), new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("22222222-2222-2222-2222-222222222222"), "Completed", new Guid("dd9a743f-05bd-4d0b-9263-e7c935fd9174") },
                    { new Guid("a8d17be7-b4c5-4849-ab5a-7e398a045d40"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("33333333-3333-3333-3333-333333333333"), "Active", new Guid("789ff493-9c8c-43be-9947-a740744cd919") },
                    { new Guid("cd947ba2-2f91-49ff-99e4-27fff60d4dee"), new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("11111111-1111-1111-1111-111111111111"), "Active", new Guid("5ef6c286-501a-4b87-982d-70a0cbd85e18") },
                    { new Guid("d3377f33-31cd-4bc2-99f8-63890f019422"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("11111111-1111-1111-1111-111111111111"), "Active", new Guid("41a162c3-87bd-4118-b807-81d66ad24dde") }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "MemberId", "MembershipPlanId", "PaidAt", "PaymentMethod", "Status" },
                values: new object[,]
                {
                    { new Guid("486f8af6-316d-4bae-95e2-1e5b10ab191e"), 1300.0, new Guid("44444444-4444-4444-4444-444444444444"), new Guid("44444444-dddd-4444-dddd-444444444444"), new DateTime(2026, 2, 4, 18, 45, 0, 0, DateTimeKind.Unspecified), "Bank Transfer", "Completed" },
                    { new Guid("6765e42e-70c0-4669-b89e-f4cd5e4c2c5e"), 300.0, new Guid("11111111-1111-1111-1111-111111111111"), new Guid("11111111-aaaa-1111-aaaa-111111111111"), new DateTime(2026, 3, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Cash", "Completed" },
                    { new Guid("cd2621fb-d300-4044-af01-53e9c7c633f8"), 900.0, new Guid("33333333-3333-3333-3333-333333333333"), new Guid("33333333-cccc-3333-cccc-333333333333"), new DateTime(2026, 1, 3, 9, 15, 0, 0, DateTimeKind.Unspecified), "Vodafone Cash", "Pending" },
                    { new Guid("f2051698-d9d6-48f4-b29a-1f1b586f6159"), 500.0, new Guid("22222222-2222-2222-2222-222222222222"), new Guid("22222222-bbbb-2222-bbbb-222222222222"), new DateTime(2026, 4, 2, 12, 30, 0, 0, DateTimeKind.Unspecified), "Credit Card", "Completed" },
                    { new Guid("f4fdc59f-3db4-46ef-be60-b137dbab9575"), 450.0, new Guid("11111111-1111-1111-1111-111111111111"), new Guid("55555555-eeee-5555-eeee-555555555555"), new DateTime(2026, 4, 5, 14, 0, 0, 0, DateTimeKind.Unspecified), "Cash", "Failed" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Enrollment_MemberId",
                table: "Enrollment",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollment_WorkoutClassId",
                table: "Enrollment",
                column: "WorkoutClassId");

            migrationBuilder.CreateIndex(
                name: "IX_Members_MembershipPlanId",
                table: "Members",
                column: "MembershipPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_MemberId",
                table: "Payments",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_MembershipPlanId",
                table: "Payments",
                column: "MembershipPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkoutClasses_TrainerId",
                table: "WorkoutClasses",
                column: "TrainerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Admins");

            migrationBuilder.DropTable(
                name: "Enrollment");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "WorkoutClasses");

            migrationBuilder.DropTable(
                name: "Members");

            migrationBuilder.DropTable(
                name: "Trainers");

            migrationBuilder.DropTable(
                name: "MembershipPlans");
        }
    }
}

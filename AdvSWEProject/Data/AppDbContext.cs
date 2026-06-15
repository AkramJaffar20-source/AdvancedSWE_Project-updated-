using AdvSWEProject.Models;
using Microsoft.EntityFrameworkCore;

namespace AdvSWEProject.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<MembershipPlan> MembershipPlans { get; set; }
        public DbSet<WorkoutClass> WorkoutClasses { get; set; }
        public DbSet<Enrollment> Enrollment { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Admin> Admins { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // -------- Seed Admin --------
            modelBuilder.Entity<Admin>().HasData(
                new Admin
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                    Username = "admin",
                    // Password: admin123
                    PasswordHash = "$2a$11$Ife2qr7inZ4nUg5nu25ImuVD1.q7C5YHNd9.uo7N1ue6Mako/uiu2"
                }
            );

            // -------- Seed MembershipPlans --------
            modelBuilder.Entity<MembershipPlan>().HasData(
                new MembershipPlan
                {
                    Id = Guid.Parse("11111111-aaaa-1111-aaaa-111111111111"),
                    Name = "Basic Plan",
                    Description = "Access to gym equipment during working hours with no additional services.",
                    Price = 300,
                    DurationInDays = 30,
                    IsActive = true
                },
                new MembershipPlan
                {
                    Id = Guid.Parse("22222222-bbbb-2222-bbbb-222222222222"),
                    Name = "Standard Plan",
                    Description = "Includes full gym access plus group workout classes and basic trainer support.",
                    Price = 500,
                    DurationInDays = 30,
                    IsActive = true
                },
                new MembershipPlan
                {
                    Id = Guid.Parse("33333333-cccc-3333-cccc-333333333333"),
                    Name = "Premium Plan",
                    Description = "Full access to gym, personalized workout plans, and dedicated trainer sessions.",
                    Price = 900,
                    DurationInDays = 30,
                    IsActive = true
                },
                new MembershipPlan
                {
                    Id = Guid.Parse("44444444-dddd-4444-dddd-444444444444"),
                    Name = "Quarterly Plan",
                    Description = "3-month membership with discounted price and full access to all facilities.",
                    Price = 1300,
                    DurationInDays = 90,
                    IsActive = true
                },
                new MembershipPlan
                {
                    Id = Guid.Parse("55555555-eeee-5555-eeee-555555555555"),
                    Name = "Annual Plan",
                    Description = "12-month membership with maximum savings, VIP support, and priority booking.",
                    Price = 4500,
                    DurationInDays = 365,
                    IsActive = true
                }
            );

            // -------- Seed Members --------
            modelBuilder.Entity<Member>().HasData(
                new Member
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    FullName = "Ahmed Hassan",
                    Email = "ahmedhassan001@gmail.com",
                    PhoneNumber = "01012345678",
                    Address = "Cairo, Egypt",
                    JoinDate = new DateTime(2024, 1, 10),
                    IsActive = true,
                    MembershipPlanId = Guid.Parse("11111111-aaaa-1111-aaaa-111111111111"),
                },
                new Member
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    FullName = "Mohamed Ali",
                    Email = "mohamedali77@gmail.com",
                    PhoneNumber = "01098765432",
                    Address = "Alexandria, Egypt",
                    JoinDate = new DateTime(2023, 6, 15),
                    IsActive = true,
                    MembershipPlanId = Guid.Parse("22222222-bbbb-2222-bbbb-222222222222"),
                },
                new Member
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    FullName = "Sara Ibrahim",
                    Email = "saraibrahim120@gmail.com",
                    PhoneNumber = "01122334455",
                    Address = "Giza, Egypt",
                    JoinDate = new DateTime(2022, 3, 20),
                    IsActive = true,
                    MembershipPlanId = Guid.Parse("33333333-cccc-3333-cccc-333333333333"),
                },
                new Member
                {
                    Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    FullName = "Omar Khaled",
                    Email = "omarkhaled15@gmail.com",
                    PhoneNumber = "01234567890",
                    Address = "Tanta, Egypt",
                    JoinDate = new DateTime(2024, 9, 1),
                    IsActive = true,
                    MembershipPlanId = Guid.Parse("44444444-dddd-4444-dddd-444444444444"),
                }
            );

            // -------- Seed Trainers --------
            modelBuilder.Entity<Trainer>().HasData(
                new Trainer
                {
                    Id = Guid.Parse("a1111111-1111-1111-1111-111111111111"),
                    FullName = "Ahmed Fathy",
                    Email = "ahmed.fitness@gym.com",
                    Phone = "01510020001",
                    Speciality = "Strength Training",
                    Bio = "Certified strength coach specializing in muscle building and performance improvement.",
                    HireDate = new DateTime(2021, 5, 10),
                    IsActive = true
                },
                new Trainer
                {
                    Id = Guid.Parse("b2222222-2222-2222-2222-222222222222"),
                    FullName = "Ali Sabry",
                    Email = "Ali.fit@gym.com",
                    Phone = "01025693647",
                    Speciality = "Weight Loss & Cardio",
                    Bio = "Expert in weight loss programs and cardiovascular fitness training.",
                    HireDate = new DateTime(2022, 3, 15),
                    IsActive = true
                },
                new Trainer
                {
                    Id = Guid.Parse("c3333333-3333-3333-3333-333333333333"),
                    FullName = "Ibrahim Gaber",
                    Email = "hema.power@gym.com",
                    Phone = "01110025102",
                    Speciality = "Powerlifting",
                    Bio = "Professional powerlifting coach with experience in competitive training.",
                    HireDate = new DateTime(2020, 11, 20),
                    IsActive = true
                },
                new Trainer
                {
                    Id = Guid.Parse("d4444444-4444-4444-4444-444444444444"),
                    FullName = "Sameer Abdallah",
                    Email = "sameer.yoga@gym.com",
                    Phone = "01245023304",
                    Speciality = "Yoga & Flexibility",
                    Bio = "Yoga instructor focused on flexibility, balance, and stress reduction.",
                    HireDate = new DateTime(2019, 7, 5),
                    IsActive = true
                },
                new Trainer
                {
                    Id = Guid.Parse("e5555555-5555-5555-5555-555555555555"),
                    FullName = "Khaled Waleed",
                    Email = "khaled.crossfit@gym.com",
                    Phone = "01050241803",
                    Speciality = "CrossFit",
                    Bio = "CrossFit trainer specializing in high-intensity functional training programs.",
                    HireDate = new DateTime(2023, 1, 12),
                    IsActive = true
                }
            );

            // -------- Seed WorkoutClasses --------
            modelBuilder.Entity<WorkoutClass>().HasData(
                new WorkoutClass
                {
                    Id = Guid.Parse("5EF6C286-501A-4B87-982D-70A0CBD85E18"),
                    Name = "Morning Strength",
                    Description = "Early morning strength training session focused on compound movements.",
                    ScheduledAt = new DateTime(2026, 5, 1, 7, 0, 0),
                    DurationInMinutes = 60,
                    IsActive = true,
                    TrainerId = Guid.Parse("A1111111-1111-1111-1111-111111111111")
                },
                new WorkoutClass
                {
                    Id = Guid.Parse("DD9A743F-05BD-4D0B-9263-E7C935FD9174"),
                    Name = "Cardio Blast",
                    Description = "High-intensity cardio session designed to burn fat and improve endurance.",
                    ScheduledAt = new DateTime(2026, 5, 1, 9, 0, 0),
                    DurationInMinutes = 45,
                    IsActive = true,
                    TrainerId = Guid.Parse("B2222222-2222-2222-2222-222222222222")
                },
                new WorkoutClass
                {
                    Id = Guid.Parse("789FF493-9C8C-43BE-9947-A740744CD919"),
                    Name = "Powerlifting Basics",
                    Description = "Introduction to powerlifting with focus on squat, bench press, and deadlift.",
                    ScheduledAt = new DateTime(2026, 5, 2, 11, 0, 0),
                    DurationInMinutes = 75,
                    IsActive = true,
                    TrainerId = Guid.Parse("C3333333-3333-3333-3333-333333333333")
                },
                new WorkoutClass
                {
                    Id = Guid.Parse("6A2B3C4D-5E6F-7A8B-9C0D-1E2F3A4B5C6D"),
                    Name = "CrossFit WOD",
                    Description = "Daily CrossFit workout of the day combining strength and conditioning.",
                    ScheduledAt = new DateTime(2026, 5, 2, 17, 0, 0),
                    DurationInMinutes = 50,
                    IsActive = true,
                    TrainerId = Guid.Parse("E5555555-5555-5555-5555-555555555555")
                },
                new WorkoutClass
                {
                    Id = Guid.Parse("41A162C3-87BD-4118-B807-81D66AD24DDE"),
                    Name = "Boxing Fundamentals",
                    Description = "Learn basic boxing techniques, footwork, and defensive movements.",
                    ScheduledAt = new DateTime(2026, 5, 3, 19, 0, 0),
                    DurationInMinutes = 90,
                    IsActive = true,
                    TrainerId = Guid.Parse("D4444444-4444-4444-4444-444444444444")
                },
                new WorkoutClass
                {
                    Id = Guid.Parse("2E56A424-21B9-4358-8543-22878F8BB3EB"),
                    Name = "Zumba Dance Fitness",
                    Description = "High-energy dance workout combining fitness and fun Latin music.",
                    ScheduledAt = new DateTime(2026, 5, 4, 16, 0, 0),
                    DurationInMinutes = 55,
                    IsActive = true,
                    TrainerId = Guid.Parse("D4444444-4444-4444-4444-444444444444")
                }
            );

            // -------- Seed Enrollments --------
            modelBuilder.Entity<Enrollment>().HasData(
                new Enrollment
                {
                    Id = Guid.Parse("CD947BA2-2F91-49FF-99E4-27FFF60D4DEE"),
                    EnrolledAt = new DateTime(2026, 2, 1),
                    Status = "Active",
                    MemberId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    WorkoutClassId = Guid.Parse("5EF6C286-501A-4B87-982D-70A0CBD85E18")
                },
                new Enrollment
                {
                    Id = Guid.Parse("4299E075-269C-4C40-9A8A-2BFC60347E59"),
                    EnrolledAt = new DateTime(2026, 2, 5),
                    Status = "Completed",
                    MemberId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    WorkoutClassId = Guid.Parse("DD9A743F-05BD-4D0B-9263-E7C935FD9174")
                },
                new Enrollment
                {
                    Id = Guid.Parse("A8D17BE7-B4C5-4849-AB5A-7E398A045D40"),
                    EnrolledAt = new DateTime(2026, 3, 10),
                    Status = "Active",
                    MemberId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    WorkoutClassId = Guid.Parse("789FF493-9C8C-43BE-9947-A740744CD919")
                },
                new Enrollment
                {
                    Id = Guid.Parse("0014B0B4-A56B-42BA-A51F-C3098F419CDE"),
                    EnrolledAt = new DateTime(2026, 3, 15),
                    Status = "Cancelled",
                    MemberId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    WorkoutClassId = Guid.Parse("2E56A424-21B9-4358-8543-22878F8BB3EB")
                },
                new Enrollment
                {
                    Id = Guid.Parse("D3377F33-31CD-4BC2-99F8-63890F019422"),
                    EnrolledAt = new DateTime(2026, 4, 1),
                    Status = "Active",
                    MemberId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    WorkoutClassId = Guid.Parse("41A162C3-87BD-4118-B807-81D66AD24DDE")
                }
            );

            // -------- Seed Payments --------
            modelBuilder.Entity<Payment>().HasData(
                new Payment
                {
                    Id = Guid.Parse("6765E42E-70C0-4669-B89E-F4CD5E4C2C5E"),
                    Amount = 300,
                    PaidAt = new DateTime(2026, 3, 1, 10, 0, 0),
                    PaymentMethod = "Cash",
                    Status = "Completed",
                    MemberId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    MembershipPlanId = Guid.Parse("11111111-AAAA-1111-AAAA-111111111111")
                },
                new Payment
                {
                    Id = Guid.Parse("F2051698-D9D6-48F4-B29A-1F1B586F6159"),
                    Amount = 500,
                    PaidAt = new DateTime(2026, 4, 2, 12, 30, 0),
                    PaymentMethod = "Credit Card",
                    Status = "Completed",
                    MemberId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    MembershipPlanId = Guid.Parse("22222222-BBBB-2222-BBBB-222222222222")
                },
                new Payment
                {
                    Id = Guid.Parse("CD2621FB-D300-4044-AF01-53E9C7C633F8"),
                    Amount = 900,
                    PaidAt = new DateTime(2026, 1, 3, 9, 15, 0),
                    PaymentMethod = "Vodafone Cash",
                    Status = "Pending",
                    MemberId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    MembershipPlanId = Guid.Parse("33333333-CCCC-3333-CCCC-333333333333")
                },
                new Payment
                {
                    Id = Guid.Parse("486F8AF6-316D-4BAE-95E2-1E5B10AB191E"),
                    Amount = 1300,
                    PaidAt = new DateTime(2026, 2, 4, 18, 45, 0),
                    PaymentMethod = "Bank Transfer",
                    Status = "Completed",
                    MemberId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    MembershipPlanId = Guid.Parse("44444444-DDDD-4444-DDDD-444444444444")
                },
                new Payment
                {
                    Id = Guid.Parse("F4FDC59F-3DB4-46EF-BE60-B137DBAB9575"),
                    Amount = 450,
                    PaidAt = new DateTime(2026, 4, 5, 14, 0, 0),
                    PaymentMethod = "Cash",
                    Status = "Failed",
                    MemberId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    MembershipPlanId = Guid.Parse("55555555-EEEE-5555-EEEE-555555555555")
                }
            );

            // -------- Relationships --------
            // Member - Enrollments
            modelBuilder.Entity<Member>()
                .HasMany(m => m.Enrollments)
                .WithOne(e => e.Member)
                .HasForeignKey(e => e.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            // Member - Payments
            modelBuilder.Entity<Member>()
                .HasMany(m => m.Payments)
                .WithOne(p => p.Member)
                .HasForeignKey(p => p.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            // WorkoutClass - Enrollments
            modelBuilder.Entity<WorkoutClass>()
                .HasMany(w => w.Enrollments)
                .WithOne(e => e.WorkoutClass)
                .HasForeignKey(e => e.WorkoutClassId)
                .OnDelete(DeleteBehavior.Cascade);

            // Trainer - WorkoutClasses
            modelBuilder.Entity<Trainer>()
                .HasMany(t => t.WorkoutClasses)
                .WithOne(w => w.Trainer)
                .HasForeignKey(w => w.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            // MembershipPlan - Payments
            modelBuilder.Entity<MembershipPlan>()
                .HasMany(mp => mp.Payments)
                .WithOne(p => p.MembershipPlan)
                .HasForeignKey(p => p.MembershipPlanId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Member)
            .WithMany(m => m.Enrollments)
            .HasForeignKey(e => e.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.WorkoutClass)
                .WithMany(w => w.Enrollments)
                .HasForeignKey(e => e.WorkoutClassId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}

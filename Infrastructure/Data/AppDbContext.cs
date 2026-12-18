using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Reflection.Emit;

namespace Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        
        // CRM Entities
        public DbSet<Branch> Branches { get; set; }
        public DbSet<AcademicPeriod> AcademicPeriods { get; set; }
        public DbSet<Parent> Parents { get; set; }
        public DbSet<StudentParent> StudentParents { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<PaymentPlan> PaymentPlans { get; set; }
        public DbSet<Installment> Installments { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PaymentReminder> PaymentReminders { get; set; }
        public DbSet<LevelPrice> LevelPrices { get; set; }
        public DbSet<Classroom> Classrooms { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);



            // Student Custom Index
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.TcKimlikNo)
                .IsUnique();

            // Branch relations
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Branch)
                .WithMany(b => b.Students)
                .HasForeignKey(s => s.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Lesson>()
                .HasOne(l => l.Branch)
                .WithMany(b => b.Lessons)
                .HasForeignKey(l => l.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Lesson>()
                .Property(l => l.Price)
                .HasColumnType("decimal(18,2)");

            // Parent Custom Index
            modelBuilder.Entity<Parent>()
                .HasIndex(p => p.TcKimlikNo)
                .IsUnique();

            // StudentParent relations (Many-to-Many)
            modelBuilder.Entity<StudentParent>()
                .HasIndex(sp => new { sp.StudentId, sp.ParentId })
                .IsUnique();

            modelBuilder.Entity<StudentParent>()
                .HasOne(sp => sp.Student)
                .WithMany(s => s.StudentParents)
                .HasForeignKey(sp => sp.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StudentParent>()
                .HasOne(sp => sp.Parent)
                .WithMany(p => p.StudentParents)
                .HasForeignKey(sp => sp.ParentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Enrollment relations
            modelBuilder.Entity<Enrollment>()
                .HasIndex(e => e.ContractNumber)
                .IsUnique();

            modelBuilder.Entity<Enrollment>()
                .Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Enrollment>()
                .Property(e => e.DiscountAmount).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Enrollment>()
                .Property(e => e.NetAmount).HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Lesson)
                .WithMany()
                .HasForeignKey(e => e.LessonId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.AcademicPeriod)
                .WithMany()
                .HasForeignKey(e => e.AcademicPeriodId)
                .OnDelete(DeleteBehavior.Restrict);



            // PaymentPlan relations
            modelBuilder.Entity<PaymentPlan>()
                .Property(p => p.TotalAmount).HasColumnType("decimal(18,2)");

            modelBuilder.Entity<PaymentPlan>()
                .HasOne(p => p.Enrollment)
                .WithOne(e => e.PaymentPlan)
                .HasForeignKey<PaymentPlan>(p => p.EnrollmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Installment relations
            modelBuilder.Entity<Installment>()
                .Property(i => i.Amount).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Installment>()
                .Property(i => i.PaidAmount).HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Installment>()
                .HasOne(i => i.PaymentPlan)
                .WithMany(p => p.Installments)
                .HasForeignKey(i => i.PaymentPlanId)
                .OnDelete(DeleteBehavior.Cascade);

            // Payment relations
            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount).HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Enrollment)
                .WithMany(e => e.Payments)
                .HasForeignKey(p => p.EnrollmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // SQL Server: multiple cascade paths engeli — yalnız Enrollment→Payment cascade kalsın
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Installment)
                .WithMany(i => i.Payments)
                .HasForeignKey(p => p.InstallmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Parent)
                .WithMany(pt => pt.Payments)
                .HasForeignKey(p => p.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            // PaymentReminder
            modelBuilder.Entity<PaymentReminder>()
                .HasOne(pr => pr.Installment)
                .WithMany()
                .HasForeignKey(pr => pr.InstallmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // LevelPrice Configuration & Seed
            modelBuilder.Entity<LevelPrice>()
                .Property(lp => lp.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<LevelPrice>().HasData(
                new LevelPrice { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Level = Domain.Enums.LanguageLevel.Starter, Price = 5000 },
                new LevelPrice { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Level = Domain.Enums.LanguageLevel.A1, Price = 6000 },
                new LevelPrice { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Level = Domain.Enums.LanguageLevel.A2, Price = 6500 },
                new LevelPrice { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Level = Domain.Enums.LanguageLevel.B1, Price = 7000 },
                new LevelPrice { Id = Guid.Parse("55555555-5555-5555-5555-555555555555"), Level = Domain.Enums.LanguageLevel.B2, Price = 7500 },
                new LevelPrice { Id = Guid.Parse("66666666-6666-6666-6666-666666666666"), Level = Domain.Enums.LanguageLevel.C1, Price = 8000 },
                new LevelPrice { Id = Guid.Parse("77777777-7777-7777-7777-777777777777"), Level = Domain.Enums.LanguageLevel.C2, Price = 9000 },
                new LevelPrice { Id = Guid.Parse("88888888-8888-8888-8888-888888888888"), Level = Domain.Enums.LanguageLevel.ExamPrep, Price = 10000 },
                new LevelPrice { Id = Guid.Parse("99999999-9999-9999-9999-999999999999"), Level = Domain.Enums.LanguageLevel.Kids, Price = 5500 }
            );

            // Classroom Configuration
            modelBuilder.Entity<Classroom>()
                .HasOne(c => c.Branch)
                .WithMany(b => b.Classrooms)
                .HasForeignKey(c => c.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Classroom)
                .WithMany(c => c.Students)
                .HasForeignKey(s => s.ClassroomId)
                .OnDelete(DeleteBehavior.Restrict);

            var seedDate = DateTime.SpecifyKind(DateTime.Parse("2026-05-25"), DateTimeKind.Utc);
            var branchMerkez = Guid.Parse("933a2aae-06a1-4885-a9e3-5b41a9871f21");
            var branchSube = Guid.Parse("e643295b-d437-4cb8-99ae-6a0b9412253e");

            modelBuilder.Entity<Branch>().HasData(
                new Branch { Id = branchMerkez, Name = "Merkez", AktifMi = true, EklemeTarihi = seedDate },
                new Branch { Id = branchSube, Name = "Şube", AktifMi = true, EklemeTarihi = seedDate }
            );

            modelBuilder.Entity<Classroom>().HasData(
                new Classroom { Id = Guid.Parse("aaaaaaaa-1111-1111-1111-aaaaaaaaaaaa"), Name = "10-A", BranchId = branchMerkez, AktifMi = true, EklemeTarihi = seedDate },
                new Classroom { Id = Guid.Parse("bbbbbbbb-2222-2222-2222-bbbbbbbbbbbb"), Name = "B2-Güz", BranchId = branchSube, AktifMi = true, EklemeTarihi = seedDate },
                new Classroom { Id = Guid.Parse("cccccccc-3333-3333-3333-cccccccccccc"), Name = "Prep-1", BranchId = branchMerkez, AktifMi = true, EklemeTarihi = seedDate }
            );
        }
    }
}



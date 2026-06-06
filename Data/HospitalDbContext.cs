using HospitalNLH.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalNLH.Data;

public class HospitalDbContext : DbContext
{
    public HospitalDbContext(DbContextOptions<HospitalDbContext> options) : base(options) { }

    public DbSet<AppUser> Users { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Insurance> Insurances { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<BedType> BedTypes { get; set; }
    public DbSet<Bed> Beds { get; set; }
    public DbSet<Admission> Admissions { get; set; }
    public DbSet<Consultation> Consultations { get; set; }
    public DbSet<Leave> Leaves { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<AppUser>()
            .HasOne(u => u.Doctor)
            .WithOne(d => d.User)
            .HasForeignKey<AppUser>(u => u.DoctorId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Patient>()
            .HasOne(p => p.Insurance)
            .WithMany(i => i.Patients)
            .HasForeignKey(p => p.InsuranceId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Admission>()
            .HasOne(a => a.Patient)
            .WithMany(p => p.Admissions)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Admission>()
            .HasOne(a => a.Doctor)
            .WithMany(d => d.Admissions)
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Admission>()
            .HasOne(a => a.Bed)
            .WithMany(b => b.Admissions)
            .HasForeignKey(a => a.BedId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Consultation>()
            .HasOne(c => c.Patient)
            .WithMany(p => p.Consultations)
            .HasForeignKey(c => c.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Consultation>()
            .HasOne(c => c.Doctor)
            .WithMany(d => d.Consultations)
            .HasForeignKey(c => c.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Leave>()
            .HasOne(l => l.Doctor)
            .WithMany(d => d.Leaves)
            .HasForeignKey(l => l.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Bed>()
            .HasOne(b => b.Department)
            .WithMany(d => d.Beds)
            .HasForeignKey(b => b.DepartmentId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Bed>()
            .HasOne(b => b.BedType)
            .WithMany(bt => bt.Beds)
            .HasForeignKey(b => b.BedTypeId)
            .OnDelete(DeleteBehavior.SetNull);

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BedType>().HasData(
            new BedType { Id = 1, NomType = "Standard" },
            new BedType { Id = 2, NomType = "Private" },
            new BedType { Id = 3, NomType = "ICU" },
            new BedType { Id = 4, NomType = "Pediatric" }
        );

        modelBuilder.Entity<Department>().HasData(
            new Department { Id = 1, NomDep = "Emergency", Description = "Emergency & Trauma" },
            new Department { Id = 2, NomDep = "Cardiology", Description = "Heart & Cardiovascular" },
            new Department { Id = 3, NomDep = "Pediatrics", Description = "Children's Medicine" },
            new Department { Id = 4, NomDep = "Surgery", Description = "General Surgery" },
            new Department { Id = 5, NomDep = "Neurology", Description = "Brain & Nervous System" },
            new Department { Id = 6, NomDep = "Orthopedics", Description = "Bones & Joints" }
        );

        modelBuilder.Entity<Insurance>().HasData(
            new Insurance { Id = 1, NomCieAss = "Blue Cross Blue Shield" },
            new Insurance { Id = 2, NomCieAss = "Aetna" },
            new Insurance { Id = 3, NomCieAss = "United Healthcare" },
            new Insurance { Id = 4, NomCieAss = "Cigna" },
            new Insurance { Id = 5, NomCieAss = "Humana" }
        );

        // Admin user: password = Admin@123
        modelBuilder.Entity<AppUser>().HasData(
            new AppUser
            {
                Id = 1,
                FullName = "System Administrator",
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = "Admin",
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}

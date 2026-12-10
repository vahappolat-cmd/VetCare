using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetCareSystem.Models.Entities;

namespace VetCareSystem.Data;

/// <summary>
/// Uygulamanın Entity Framework Core veritabanı bağlamı.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<AppUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Clinic> Clinics => Set<Clinic>();
    public DbSet<ServiceItem> ServiceItems => Set<ServiceItem>();
    public DbSet<Veterinarian> Veterinarians => Set<Veterinarian>();
    public DbSet<VetService> VetServices => Set<VetService>();
    public DbSet<VetAvailability> VetAvailabilities => Set<VetAvailability>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<VaccinationRecord> VaccinationRecords => Set<VaccinationRecord>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // VetService çoka-çok birleşik anahtar
        builder.Entity<VetService>(entity =>
        {
            entity.HasKey(vs => new { vs.VeterinarianId, vs.ServiceItemId });

            entity.HasOne(vs => vs.Veterinarian)
                .WithMany(v => v.VetServices)
                .HasForeignKey(vs => vs.VeterinarianId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(vs => vs.ServiceItem)
                .WithMany(s => s.VetServices)
                .HasForeignKey(vs => vs.ServiceItemId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Veterinarian - AppUser bire-bir ilişki
        builder.Entity<Veterinarian>(entity =>
        {
            entity.HasIndex(v => v.AppUserId).IsUnique();

            entity.HasOne(v => v.AppUser)
                .WithOne(u => u.Veterinarian)
                .HasForeignKey<Veterinarian>(v => v.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(v => v.Clinic)
                .WithMany(c => c.Veterinarians)
                .HasForeignKey(v => v.ClinicId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ServiceItem - Clinic
        builder.Entity<ServiceItem>(entity =>
        {
            entity.HasOne(s => s.Clinic)
                .WithMany(c => c.ServiceItems)
                .HasForeignKey(s => s.ClinicId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // VetAvailability - Veterinarian
        builder.Entity<VetAvailability>(entity =>
        {
            entity.HasOne(a => a.Veterinarian)
                .WithMany(v => v.Availabilities)
                .HasForeignKey(a => a.VeterinarianId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Pet - AppUser (Owner)
        builder.Entity<Pet>(entity =>
        {
            entity.HasOne(p => p.Owner)
                .WithMany(u => u.Pets)
                .HasForeignKey(p => p.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // VaccinationRecord - Pet
        builder.Entity<VaccinationRecord>(entity =>
        {
            entity.HasOne(vr => vr.Pet)
                .WithMany(p => p.VaccinationRecords)
                .HasForeignKey(vr => vr.PetId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Appointment ilişkileri
        builder.Entity<Appointment>(entity =>
        {
            entity.HasOne(a => a.Pet)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PetId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.Veterinarian)
                .WithMany(v => v.Appointments)
                .HasForeignKey(a => a.VeterinarianId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.ServiceItem)
                .WithMany(s => s.Appointments)
                .HasForeignKey(a => a.ServiceItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}

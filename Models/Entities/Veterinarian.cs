using System.ComponentModel.DataAnnotations;

namespace VetCareSystem.Models.Entities;

/// <summary>
/// Identity kullanıcısına bağlı veteriner hekim profili.
/// </summary>
public class Veterinarian
{
    public int Id { get; set; }

    [Required]
    public string AppUserId { get; set; } = string.Empty;
    public AppUser AppUser { get; set; } = null!;

    public int ClinicId { get; set; }
    public Clinic Clinic { get; set; } = null!;

    [Required]
    [MaxLength(150)]
    public string UzmanlikAlani { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Biyografi { get; set; }

    public ICollection<VetService> VetServices { get; set; } = new List<VetService>();
    public ICollection<VetAvailability> Availabilities { get; set; } = new List<VetAvailability>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}

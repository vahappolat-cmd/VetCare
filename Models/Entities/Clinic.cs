using System.ComponentModel.DataAnnotations;

namespace VetCareSystem.Models.Entities;

/// <summary>
/// Veteriner kliniği bilgilerini temsil eder.
/// </summary>
public class Clinic
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Ad { get; set; } = string.Empty;

    [Required]
    [MaxLength(300)]
    public string Adres { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Telefon { get; set; } = string.Empty;

    public TimeSpan AcilisSaati { get; set; }
    public TimeSpan KapanisSaati { get; set; }
    public bool AktifMi { get; set; } = true;

    public ICollection<ServiceItem> ServiceItems { get; set; } = new List<ServiceItem>();
    public ICollection<Veterinarian> Veterinarians { get; set; } = new List<Veterinarian>();
}

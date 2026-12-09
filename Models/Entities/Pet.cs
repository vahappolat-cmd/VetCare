using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VetCareSystem.Models.Entities;

/// <summary>
/// Hayvan sahibine ait evcil hayvan hasta kaydı.
/// </summary>
public class Pet
{
    public int Id { get; set; }

    [Required]
    public string OwnerId { get; set; } = string.Empty;
    public AppUser Owner { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Ad { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Tur { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Irk { get; set; }

    public DateTime DogumTarihi { get; set; }

    [Column(TypeName = "decimal(6,2)")]
    [Range(0.05, 500)]
    public decimal Kilo { get; set; }

    [MaxLength(300)]
    public string? FotografYolu { get; set; }

    public ICollection<VaccinationRecord> VaccinationRecords { get; set; } = new List<VaccinationRecord>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}

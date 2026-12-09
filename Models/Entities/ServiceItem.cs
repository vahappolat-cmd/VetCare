using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VetCareSystem.Models.Entities;

/// <summary>
/// Klinikler tarafından sunulan veterinerlik hizmetleri (Muayene, Aşı, Cerrahi vb.).
/// </summary>
public class ServiceItem
{
    public int Id { get; set; }

    public int ClinicId { get; set; }
    public Clinic Clinic { get; set; } = null!;

    [Required]
    [MaxLength(150)]
    public string Ad { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Aciklama { get; set; }

    [Range(5, 480)]
    public int SureDakika { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    [Range(0, 100000)]
    public decimal Ucret { get; set; }

    public ICollection<VetService> VetServices { get; set; } = new List<VetService>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}

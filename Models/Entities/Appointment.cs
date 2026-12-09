using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using VetCareSystem.Models.Enums;

namespace VetCareSystem.Models.Entities;

/// <summary>
/// Randevu ve muayene kaydı.
/// </summary>
public class Appointment
{
    public int Id { get; set; }

    public int PetId { get; set; }
    public Pet Pet { get; set; } = null!;

    public int VeterinarianId { get; set; }
    public Veterinarian Veterinarian { get; set; } = null!;

    public int ServiceItemId { get; set; }
    public ServiceItem ServiceItem { get; set; } = null!;

    public DateTime RandevuBaslangic { get; set; }
    public DateTime RandevuBitis { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal ToplamUcret { get; set; }

    public AppointmentStatus Durum { get; set; } = AppointmentStatus.Bekliyor;

    [MaxLength(2000)]
    public string? MuayeneNotu { get; set; }

    public DateTime OlusturulmaTarihi { get; set; } = DateTime.UtcNow;
}

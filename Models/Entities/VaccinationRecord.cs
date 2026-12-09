using System.ComponentModel.DataAnnotations;

namespace VetCareSystem.Models.Entities;

/// <summary>
/// Evcil hayvana uygulanan veya planlanan aşı kaydı.
/// </summary>
public class VaccinationRecord
{
    public int Id { get; set; }

    public int PetId { get; set; }
    public Pet Pet { get; set; } = null!;

    [Required]
    [MaxLength(150)]
    public string AsiAdi { get; set; } = string.Empty;

    public DateTime YapildigiTarih { get; set; }
    public DateTime? SonrakiDozTarihi { get; set; }

    [MaxLength(500)]
    public string? Notlar { get; set; }
}

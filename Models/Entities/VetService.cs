namespace VetCareSystem.Models.Entities;

/// <summary>
/// Veteriner hekim ile verebildiği hizmetler arasındaki çoka-çok ilişki tablosu.
/// </summary>
public class VetService
{
    public int VeterinarianId { get; set; }
    public Veterinarian Veterinarian { get; set; } = null!;

    public int ServiceItemId { get; set; }
    public ServiceItem ServiceItem { get; set; } = null!;
}

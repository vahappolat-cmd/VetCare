using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VetCareSystem.Models.Entities;

/// <summary>
/// Sistemdeki tüm kullanıcılar (Admin, Veteriner, Üye/Hayvan Sahibi) için Identity tabanlı kullanıcı varlığı.
/// </summary>
public class AppUser : IdentityUser
{
    [Required]
    [MaxLength(100)]
    public string Ad { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Soyad { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Telefon { get; set; }

    public string TamAd => $"{Ad} {Soyad}".Trim();

    public Veterinarian? Veterinarian { get; set; }
    public ICollection<Pet> Pets { get; set; } = new List<Pet>();
}

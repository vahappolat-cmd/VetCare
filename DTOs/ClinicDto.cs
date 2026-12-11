using System.ComponentModel.DataAnnotations;

namespace VetCareSystem.DTOs;

public class ClinicDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public TimeSpan AcilisSaati { get; set; }
    public TimeSpan KapanisSaati { get; set; }
    public bool AktifMi { get; set; }
    public int HekimSayisi { get; set; }
    public int HizmetSayisi { get; set; }
}

public class CreateClinicDto
{
    [Required, MaxLength(150)]
    public string Ad { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string Adres { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Telefon { get; set; } = string.Empty;

    public TimeSpan AcilisSaati { get; set; }
    public TimeSpan KapanisSaati { get; set; }
    public bool AktifMi { get; set; } = true;
}

public class UpdateClinicDto : CreateClinicDto
{
    public int Id { get; set; }
}

public class ServiceItemDto
{
    public int Id { get; set; }
    public int ClinicId { get; set; }
    public string ClinicAd { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
}

public class CreateServiceItemDto
{
    public int ClinicId { get; set; }

    [Required, MaxLength(150)]
    public string Ad { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Aciklama { get; set; }

    [Range(5, 480)]
    public int SureDakika { get; set; }

    [Range(0, 100000)]
    public decimal Ucret { get; set; }
}

public class UpdateServiceItemDto : CreateServiceItemDto
{
    public int Id { get; set; }
}

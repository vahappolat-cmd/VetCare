using System.ComponentModel.DataAnnotations;

namespace VetCareSystem.DTOs;

public class VetDto
{
    public int Id { get; set; }
    public string AppUserId { get; set; } = string.Empty;
    public string TamAd { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefon { get; set; }
    public int ClinicId { get; set; }
    public string ClinicAd { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public string? Biyografi { get; set; }
    public List<ServiceItemDto> Hizmetler { get; set; } = [];
    public List<VetAvailabilityDto> Musaitlikler { get; set; } = [];
}

public class AvailableVetWithSlotsDto
{
    public int VeterinarianId { get; set; }
    public string TamAd { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public string ClinicAd { get; set; } = string.Empty;
    public List<AvailableSlotDto> MusaitSaatler { get; set; } = [];
}

public class VetAvailabilityDto
{
    public int Id { get; set; }
    public int VeterinarianId { get; set; }
    public DayOfWeek Gun { get; set; }
    public TimeSpan BaslangicSaati { get; set; }
    public TimeSpan BitisSaati { get; set; }
}

public class CreateVetAvailabilityDto
{
    public int VeterinarianId { get; set; }
    public DayOfWeek Gun { get; set; }
    public TimeSpan BaslangicSaati { get; set; }
    public TimeSpan BitisSaati { get; set; }
}

public class CreateVetDto
{
    [Required, MaxLength(100)]
    public string Ad { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Soyad { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Telefon { get; set; }

    [Required]
    public string Sifre { get; set; } = string.Empty;

    public int ClinicId { get; set; }

    [Required, MaxLength(150)]
    public string UzmanlikAlani { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Biyografi { get; set; }

    public List<int> ServiceItemIds { get; set; } = [];
}

public class UpdateVetDto
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Ad { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Soyad { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Telefon { get; set; }

    public int ClinicId { get; set; }

    [Required, MaxLength(150)]
    public string UzmanlikAlani { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Biyografi { get; set; }

    public List<int> ServiceItemIds { get; set; } = [];
}

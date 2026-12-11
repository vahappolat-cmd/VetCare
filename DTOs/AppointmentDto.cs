using System.ComponentModel.DataAnnotations;
using VetCareSystem.Models.Enums;

namespace VetCareSystem.DTOs;

public class AppointmentDto
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public string PetAd { get; set; } = string.Empty;
    public string PetTur { get; set; } = string.Empty;
    public string OwnerId { get; set; } = string.Empty;
    public string OwnerAd { get; set; } = string.Empty;
    public int VeterinarianId { get; set; }
    public string VeterinarianAd { get; set; } = string.Empty;
    public int ServiceItemId { get; set; }
    public string ServiceItemAd { get; set; } = string.Empty;
    public int SureDakika { get; set; }
    public DateTime RandevuBaslangic { get; set; }
    public DateTime RandevuBitis { get; set; }
    public decimal ToplamUcret { get; set; }
    public AppointmentStatus Durum { get; set; }
    public string DurumMetni => Durum.ToString();
    public string? MuayeneNotu { get; set; }
    public DateTime OlusturulmaTarihi { get; set; }
}

public class CreateAppointmentDto
{
    public int PetId { get; set; }
    public int VeterinarianId { get; set; }
    public int ServiceItemId { get; set; }
    public DateTime RandevuBaslangic { get; set; }
}

public class CompleteAppointmentDto
{
    public int AppointmentId { get; set; }

    [Required, MaxLength(2000)]
    public string MuayeneNotu { get; set; } = string.Empty;
}

public class AvailableSlotDto
{
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public string SaatEtiketi => $"{Baslangic:HH:mm} - {Bitis:HH:mm}";
}

public class ScheduleSlotDto : AvailableSlotDto
{
    public bool DoluMu { get; set; }
}

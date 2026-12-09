namespace VetCareSystem.Models.Enums;

/// <summary>
/// Randevu yaşam döngüsü durumları.
/// </summary>
public enum AppointmentStatus
{
    Bekliyor = 0,
    Onaylandi = 1,
    Reddedildi = 2,
    Tamamlandi = 3,
    IptalEdildi = 4
}

namespace VetCareSystem.Models.Entities;

/// <summary>
/// Veteriner hekimin haftalık çalışma/müsaitlik saatleri.
/// </summary>
public class VetAvailability
{
    public int Id { get; set; }

    public int VeterinarianId { get; set; }
    public Veterinarian Veterinarian { get; set; } = null!;

    public DayOfWeek Gun { get; set; }
    public TimeSpan BaslangicSaati { get; set; }
    public TimeSpan BitisSaati { get; set; }
}

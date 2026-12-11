using VetCareSystem.DTOs;

namespace VetCareSystem.ViewModels;

public class HomeDashboardViewModel
{
    public List<ClinicDto> Clinics { get; set; } = [];
    public List<ServiceItemDto> Services { get; set; } = [];
    public List<VetDto> Vets { get; set; } = [];
    public DashboardReportDto Summary { get; set; } = new();

    public bool IsAuthenticated { get; set; }
    public string UserRole { get; set; } = string.Empty;
    public int PetCount { get; set; }
    public int PendingAppointmentCount { get; set; }
    public List<AppointmentDto> UpcomingAppointments { get; set; } = [];
    public List<VaccinationRecordDto> UpcomingVaccinations { get; set; } = [];
}

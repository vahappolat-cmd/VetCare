using VetCareSystem.DTOs;

namespace VetCareSystem.Services.Interfaces;

public interface IAppointmentService
{
    Task<List<AppointmentDto>> GetAllAppointmentsAsync();
    Task<List<AppointmentDto>> GetAppointmentsByOwnerAsync(string ownerId);
    Task<List<AppointmentDto>> GetAppointmentsByVetAsync(int vetId);
    Task<AppointmentDto?> GetAppointmentByIdAsync(int id);
    Task<List<AvailableSlotDto>> GetAvailableSlotsAsync(int vetId, int serviceItemId, DateTime date);
    Task<List<ScheduleSlotDto>> GetScheduleSlotsAsync(int vetId, int serviceItemId, DateTime date);
    Task<List<AvailableVetWithSlotsDto>> GetAvailableVetsWithSlotsAsync(int serviceItemId, DateTime date);

    Task<ServiceResult<AppointmentDto>> CreateAppointmentAsync(CreateAppointmentDto dto, string actorUserId, bool isAdmin);
    Task<ServiceResult> ApproveAsync(int appointmentId, string actorUserId, bool isAdmin);
    Task<ServiceResult> RejectAsync(int appointmentId, string actorUserId, bool isAdmin);
    Task<ServiceResult> CompleteAsync(CompleteAppointmentDto dto, string actorUserId, bool isAdmin);
    Task<ServiceResult> CancelAsync(int appointmentId, string actorUserId, bool isAdmin);
    Task<ServiceResult> DeleteAsync(int appointmentId, string actorUserId, bool isAdmin);
}

using VetCareSystem.DTOs;

namespace VetCareSystem.Services.Interfaces;

public interface IVetService
{
    Task<List<VetDto>> GetAllVetsAsync(int? clinicId = null, int? serviceItemId = null, string? uzmanlik = null);
    Task<VetDto?> GetVetByIdAsync(int id);
    Task<VetDto?> GetVetByUserIdAsync(string appUserId);
    Task<ServiceResult<VetDto>> CreateVetAsync(CreateVetDto dto);
    Task<ServiceResult<VetDto>> UpdateVetAsync(UpdateVetDto dto);
    Task<ServiceResult> DeleteVetAsync(int id);
    Task<ServiceResult> AddAvailabilityAsync(CreateVetAvailabilityDto dto);
    Task<ServiceResult> RemoveAvailabilityAsync(int availabilityId, int vetId);
    Task<List<VetAvailabilityDto>> GetVetAvailabilitiesAsync(int vetId);
}

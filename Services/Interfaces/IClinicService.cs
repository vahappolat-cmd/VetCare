using VetCareSystem.DTOs;

namespace VetCareSystem.Services.Interfaces;

public interface IClinicService
{
    Task<List<ClinicDto>> GetAllClinicsAsync(bool onlyActive = false);
    Task<ClinicDto?> GetClinicByIdAsync(int id);
    Task<ServiceResult<ClinicDto>> CreateClinicAsync(CreateClinicDto dto);
    Task<ServiceResult<ClinicDto>> UpdateClinicAsync(UpdateClinicDto dto);
    Task<ServiceResult> DeleteClinicAsync(int id);

    Task<List<ServiceItemDto>> GetServiceItemsAsync(int? clinicId = null);
    Task<ServiceItemDto?> GetServiceItemByIdAsync(int id);
    Task<ServiceResult<ServiceItemDto>> CreateServiceItemAsync(CreateServiceItemDto dto);
    Task<ServiceResult<ServiceItemDto>> UpdateServiceItemAsync(UpdateServiceItemDto dto);
    Task<ServiceResult> DeleteServiceItemAsync(int id);
}

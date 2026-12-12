using VetCareSystem.DTOs;

namespace VetCareSystem.Services.Interfaces;

public interface IPetService
{
    Task<List<PetDto>> GetPetsByOwnerAsync(string ownerId);
    Task<List<PetDto>> GetAllPetsAsync();
    Task<PetDto?> GetPetByIdAsync(int id);
    Task<ServiceResult<PetDto>> CreatePetAsync(CreatePetDto dto);
    Task<ServiceResult<PetDto>> UpdatePetAsync(UpdatePetDto dto, string actorUserId, bool isAdmin);
    Task<ServiceResult> DeletePetAsync(int id, string actorUserId, bool isAdmin);
    Task<ServiceResult<VaccinationRecordDto>> AddVaccinationRecordAsync(CreateVaccinationRecordDto dto, string actorUserId, bool isAdminOrVet);
    Task<VaccinationRecordDto?> GetVaccinationByIdAsync(int id);
    Task<ServiceResult<VaccinationRecordDto>> UpdateVaccinationRecordAsync(UpdateVaccinationRecordDto dto, string actorUserId, bool isAdminOrVet);
    Task<ServiceResult> DeleteVaccinationRecordAsync(int id, string actorUserId, bool isAdminOrVet);
    Task<PetVaccinationsResponseDto?> GetPetVaccinationsSplitAsync(int petId);
    Task<List<VaccinationRecordDto>> GetUpcomingVaccinationsAsync(int withinDays = 30, string? ownerId = null);
}

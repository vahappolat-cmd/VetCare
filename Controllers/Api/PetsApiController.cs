using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCareSystem.DTOs;
using VetCareSystem.Services.Interfaces;

namespace VetCareSystem.Controllers.Api;

[ApiController]
[Authorize]
[Route("api/pets")]
public class PetsApiController : ControllerBase
{
    private readonly IPetService _petService;

    public PetsApiController(IPetService petService)
    {
        _petService = petService;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpGet]
    public async Task<ActionResult<List<PetDto>>> GetPets()
    {
        if (User.IsInRole("Admin") || User.IsInRole("Veteriner"))
        {
            return Ok(await _petService.GetAllPetsAsync());
        }

        return Ok(await _petService.GetPetsByOwnerAsync(CurrentUserId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PetDto>> GetPet(int id)
    {
        var pet = await _petService.GetPetByIdAsync(id);
        if (pet is null)
        {
            return NotFound();
        }

        if (!User.IsInRole("Admin") && !User.IsInRole("Veteriner") && pet.OwnerId != CurrentUserId)
        {
            return Forbid();
        }

        return Ok(pet);
    }

    [HttpPost]
    public async Task<ActionResult<PetDto>> CreatePet([FromBody] CreatePetDto dto)
    {
        if (!User.IsInRole("Admin"))
        {
            dto.OwnerId = CurrentUserId;
        }

        var result = await _petService.CreatePetAsync(dto);
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return CreatedAtAction(nameof(GetPet), new { id = result.Data!.Id }, result.Data);
    }

    [HttpGet("{petId:int}/vaccinations")]
    public async Task<ActionResult<PetVaccinationsResponseDto>> GetPetVaccinations(int petId)
    {
        var pet = await _petService.GetPetByIdAsync(petId);
        if (pet is null)
        {
            return NotFound(ServiceResult.Fail("Evcil hayvan bulunamadı."));
        }

        if (!User.IsInRole("Admin") && !User.IsInRole("Veteriner") && pet.OwnerId != CurrentUserId)
        {
            return Forbid();
        }

        var vaccinations = await _petService.GetPetVaccinationsSplitAsync(petId);
        return Ok(vaccinations);
    }
}

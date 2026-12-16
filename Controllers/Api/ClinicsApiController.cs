using Microsoft.AspNetCore.Mvc;
using VetCareSystem.DTOs;
using VetCareSystem.Services.Interfaces;

namespace VetCareSystem.Controllers.Api;

[ApiController]
[Route("api/clinics")]
public class ClinicsApiController : ControllerBase
{
    private readonly IClinicService _clinicService;

    public ClinicsApiController(IClinicService clinicService)
    {
        _clinicService = clinicService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ClinicDto>>> GetClinics([FromQuery] bool onlyActive = true)
    {
        return Ok(await _clinicService.GetAllClinicsAsync(onlyActive));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClinicDto>> GetClinic(int id)
    {
        var clinic = await _clinicService.GetClinicByIdAsync(id);
        return clinic is null ? NotFound() : Ok(clinic);
    }

    [HttpGet("{id:int}/services")]
    public async Task<ActionResult<List<ServiceItemDto>>> GetClinicServices(int id)
    {
        return Ok(await _clinicService.GetServiceItemsAsync(id));
    }
}

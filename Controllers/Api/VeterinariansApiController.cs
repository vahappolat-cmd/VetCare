using Microsoft.AspNetCore.Mvc;
using VetCareSystem.DTOs;
using VetCareSystem.Services.Interfaces;

namespace VetCareSystem.Controllers.Api;

[ApiController]
[Route("api/veterinarians")]
public class VeterinariansApiController : ControllerBase
{
    private readonly IVetService _vetService;
    private readonly IAppointmentService _appointmentService;
    private readonly IClinicService _clinicService;

    public VeterinariansApiController(
        IVetService vetService,
        IAppointmentService appointmentService,
        IClinicService clinicService)
    {
        _vetService = vetService;
        _appointmentService = appointmentService;
        _clinicService = clinicService;
    }

    [HttpGet]
    public async Task<ActionResult<List<VetDto>>> GetVeterinarians(
        [FromQuery] string? uzmanlik = null,
        [FromQuery] int? serviceId = null,
        [FromQuery] int? clinicId = null)
    {
        var vets = await _vetService.GetAllVetsAsync(clinicId, serviceId, uzmanlik);
        return Ok(vets);
    }

    [HttpGet("available")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<ActionResult<List<AvailableVetWithSlotsDto>>> GetAvailableVeterinarians(
        [FromQuery] int serviceId,
        [FromQuery] DateTime? date)
    {
        if (serviceId <= 0 || !date.HasValue)
        {
            return BadRequest(ServiceResult.Fail("Geçerli bir serviceId ve date (yyyy-MM-dd) parametresi gereklidir."));
        }

        var serviceItem = await _clinicService.GetServiceItemByIdAsync(serviceId);
        if (serviceItem is null)
        {
            return NotFound(ServiceResult.Fail("Seçilen hizmet bulunamadı."));
        }

        var available = await _appointmentService.GetAvailableVetsWithSlotsAsync(serviceId, date.Value);
        return Ok(available);
    }
}

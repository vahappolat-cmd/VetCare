using Microsoft.AspNetCore.Mvc;
using VetCareSystem.DTOs;
using VetCareSystem.Services.Interfaces;

namespace VetCareSystem.Controllers.Api;

[ApiController]
[Route("api/vets")]
public class VetsApiController : ControllerBase
{
    private readonly IVetService _vetService;
    private readonly IAppointmentService _appointmentService;

    public VetsApiController(IVetService vetService, IAppointmentService appointmentService)
    {
        _vetService = vetService;
        _appointmentService = appointmentService;
    }

    [HttpGet]
    public async Task<ActionResult<List<VetDto>>> GetVets([FromQuery] int? clinicId = null, [FromQuery] int? serviceItemId = null)
    {
        return Ok(await _vetService.GetAllVetsAsync(clinicId, serviceItemId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VetDto>> GetVet(int id)
    {
        var vet = await _vetService.GetVetByIdAsync(id);
        return vet is null ? NotFound() : Ok(vet);
    }

    [HttpGet("{id:int}/available-slots")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<ActionResult<List<AvailableSlotDto>>> GetAvailableSlots(
        int id,
        [FromQuery] int serviceItemId,
        [FromQuery] DateTime date)
    {
        var slots = await _appointmentService.GetAvailableSlotsAsync(id, serviceItemId, date);
        return Ok(slots);
    }

    [HttpGet("{id:int}/schedule-slots")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<ActionResult<List<ScheduleSlotDto>>> GetScheduleSlots(
        int id,
        [FromQuery] int serviceItemId,
        [FromQuery] DateTime date)
    {
        var slots = await _appointmentService.GetScheduleSlotsAsync(id, serviceItemId, date);
        return Ok(slots);
    }
}

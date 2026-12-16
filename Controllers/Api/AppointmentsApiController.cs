using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCareSystem.DTOs;
using VetCareSystem.Services.Interfaces;

namespace VetCareSystem.Controllers.Api;

[ApiController]
[Authorize]
[Route("api/appointments")]
public class AppointmentsApiController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;
    private readonly IVetService _vetService;

    public AppointmentsApiController(IAppointmentService appointmentService, IVetService vetService)
    {
        _appointmentService = appointmentService;
        _vetService = vetService;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpGet]
    public async Task<ActionResult<List<AppointmentDto>>> GetAppointments()
    {
        if (User.IsInRole("Admin"))
        {
            return Ok(await _appointmentService.GetAllAppointmentsAsync());
        }

        if (User.IsInRole("Veteriner"))
        {
            var vet = await _vetService.GetVetByUserIdAsync(CurrentUserId);
            return Ok(vet is null ? [] : await _appointmentService.GetAppointmentsByVetAsync(vet.Id));
        }

        return Ok(await _appointmentService.GetAppointmentsByOwnerAsync(CurrentUserId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AppointmentDto>> GetAppointment(int id)
    {
        var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
        if (appointment is null)
        {
            return NotFound();
        }

        if (User.IsInRole("Admin"))
        {
            return Ok(appointment);
        }

        if (User.IsInRole("Veteriner"))
        {
            var vet = await _vetService.GetVetByUserIdAsync(CurrentUserId);
            if (vet is not null && appointment.VeterinarianId == vet.Id)
            {
                return Ok(appointment);
            }
            return Forbid();
        }

        if (appointment.OwnerId != CurrentUserId)
        {
            return Forbid();
        }

        return Ok(appointment);
    }

    [HttpPost]
    public async Task<ActionResult<AppointmentDto>> CreateAppointment([FromBody] CreateAppointmentDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _appointmentService.CreateAppointmentAsync(dto, CurrentUserId, User.IsInRole("Admin"));
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return CreatedAtAction(nameof(GetAppointment), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await _appointmentService.CancelAsync(id, CurrentUserId, User.IsInRole("Admin"));
        return result.Success ? Ok(result) : BadRequest(result);
    }
}

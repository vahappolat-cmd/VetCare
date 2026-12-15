using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCareSystem.DTOs;
using VetCareSystem.Services.Interfaces;
using VetCareSystem.ViewModels;

namespace VetCareSystem.Controllers;

[Authorize(Roles = "Veteriner")]
public class VetController : Controller
{
    private readonly IVetService _vetService;
    private readonly IAppointmentService _appointmentService;

    public VetController(IVetService vetService, IAppointmentService appointmentService)
    {
        _vetService = vetService;
        _appointmentService = appointmentService;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    public async Task<IActionResult> Index()
    {
        var vet = await _vetService.GetVetByUserIdAsync(CurrentUserId);
        if (vet is null)
        {
            return Forbid();
        }

        ViewBag.Vet = vet;
        var appointments = await _appointmentService.GetAppointmentsByVetAsync(vet.Id);
        return View(appointments);
    }

    [HttpGet]
    public async Task<IActionResult> Availability()
    {
        var vet = await _vetService.GetVetByUserIdAsync(CurrentUserId);
        if (vet is null)
        {
            return Forbid();
        }

        ViewBag.Vet = vet;
        var availabilities = await _vetService.GetVetAvailabilitiesAsync(vet.Id);
        return View(availabilities);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAvailability(VetAvailabilityFormViewModel model)
    {
        var vet = await _vetService.GetVetByUserIdAsync(CurrentUserId);
        if (vet is null)
        {
            return Forbid();
        }

        var result = await _vetService.AddAvailabilityAsync(new CreateVetAvailabilityDto
        {
            VeterinarianId = vet.Id,
            Gun = model.Gun,
            BaslangicSaati = model.BaslangicSaati,
            BitisSaati = model.BitisSaati
        });

        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Availability));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveAvailability(int availabilityId)
    {
        var vet = await _vetService.GetVetByUserIdAsync(CurrentUserId);
        if (vet is null)
        {
            return Forbid();
        }

        var result = await _vetService.RemoveAvailabilityAsync(availabilityId, vet.Id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Availability));
    }
}

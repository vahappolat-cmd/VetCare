using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCareSystem.DTOs;
using VetCareSystem.Services.Interfaces;
using VetCareSystem.ViewModels;

namespace VetCareSystem.Controllers;

[Authorize]
public class AppointmentsController : Controller
{
    private readonly IAppointmentService _appointmentService;
    private readonly IPetService _petService;
    private readonly IClinicService _clinicService;
    private readonly IVetService _vetService;

    public AppointmentsController(
        IAppointmentService appointmentService,
        IPetService petService,
        IClinicService clinicService,
        IVetService vetService)
    {
        _appointmentService = appointmentService;
        _petService = petService;
        _clinicService = clinicService;
        _vetService = vetService;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    public async Task<IActionResult> Index()
    {
        List<AppointmentDto> appointments;

        if (User.IsInRole("Admin"))
        {
            appointments = await _appointmentService.GetAllAppointmentsAsync();
        }
        else if (User.IsInRole("Veteriner"))
        {
            var vet = await _vetService.GetVetByUserIdAsync(CurrentUserId);
            appointments = vet is not null
                ? await _appointmentService.GetAppointmentsByVetAsync(vet.Id)
                : [];
        }
        else
        {
            appointments = await _appointmentService.GetAppointmentsByOwnerAsync(CurrentUserId);
        }

        return View(appointments);
    }

    public async Task<IActionResult> Details(int id)
    {
        var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
        if (appointment is null)
        {
            return NotFound();
        }

        if (!await CanAccessAppointmentAsync(appointment))
        {
            return Forbid();
        }

        return View(appointment);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new AppointmentCreateViewModel
        {
            KullaniciHayvanlari = User.IsInRole("Admin")
                ? await _petService.GetAllPetsAsync()
                : await _petService.GetPetsByOwnerAsync(CurrentUserId),
            Hizmetler = await _clinicService.GetServiceItemsAsync(),
            Veterinerler = await _vetService.GetAllVetsAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AppointmentCreateViewModel model)
    {
        if (!TimeSpan.TryParse(model.SecilenSaat, out var secilenTimeSpan))
        {
            ModelState.AddModelError(nameof(model.SecilenSaat), "Geçerli bir randevu saati seçiniz.");
        }

        if (ModelState.IsValid)
        {
            var start = model.Tarih.Date.Add(secilenTimeSpan);
            var result = await _appointmentService.CreateAppointmentAsync(
                new CreateAppointmentDto
                {
                    PetId = model.PetId,
                    VeterinarianId = model.VeterinarianId,
                    ServiceItemId = model.ServiceItemId,
                    RandevuBaslangic = start
                },
                CurrentUserId,
                User.IsInRole("Admin"));

            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, result.Message ?? "Randevu oluşturulamadı.");
            TempData["Error"] = result.Message ?? "Randevu oluşturulamadı.";
            model.SecilenSaat = string.Empty;
        }

        model.KullaniciHayvanlari = User.IsInRole("Admin")
            ? await _petService.GetAllPetsAsync()
            : await _petService.GetPetsByOwnerAsync(CurrentUserId);
        model.Hizmetler = await _clinicService.GetServiceItemsAsync();
        model.Veterinerler = await _vetService.GetAllVetsAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> Approve(int id)
    {
        var result = await _appointmentService.ApproveAsync(id, CurrentUserId, User.IsInRole("Admin"));
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> Reject(int id)
    {
        var result = await _appointmentService.RejectAsync(id, CurrentUserId, User.IsInRole("Admin"));
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> Complete(int id)
    {
        var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
        if (appointment is null)
        {
            return NotFound();
        }

        if (!User.IsInRole("Admin"))
        {
            var vet = await _vetService.GetVetByUserIdAsync(CurrentUserId);
            if (vet is null || appointment.VeterinarianId != vet.Id)
            {
                return Forbid();
            }
        }

        return View(new AppointmentCompleteViewModel
        {
            AppointmentId = appointment.Id,
            PetAd = appointment.PetAd,
            ServiceAd = appointment.ServiceItemAd,
            RandevuBaslangic = appointment.RandevuBaslangic,
            MuayeneNotu = appointment.MuayeneNotu ?? string.Empty
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> Complete(AppointmentCompleteViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _appointmentService.CompleteAsync(
            new CompleteAppointmentDto
            {
                AppointmentId = model.AppointmentId,
                MuayeneNotu = model.MuayeneNotu
            },
            CurrentUserId,
            User.IsInRole("Admin"));

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "İşlem tamamlanamadı.");
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
        if (appointment is null)
        {
            return NotFound();
        }

        if (!await CanAccessAppointmentAsync(appointment))
        {
            return Forbid();
        }

        var result = await _appointmentService.CancelAsync(id, CurrentUserId, User.IsInRole("Admin"));
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
        if (appointment is null)
        {
            return NotFound();
        }

        if (!User.IsInRole("Admin") && appointment.OwnerId != CurrentUserId)
        {
            return Forbid();
        }

        var result = await _appointmentService.DeleteAsync(id, CurrentUserId, User.IsInRole("Admin"));
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> CanAccessAppointmentAsync(AppointmentDto appointment)
    {
        if (User.IsInRole("Admin"))
        {
            return true;
        }

        if (User.IsInRole("Veteriner"))
        {
            var vet = await _vetService.GetVetByUserIdAsync(CurrentUserId);
            return vet is not null && appointment.VeterinarianId == vet.Id;
        }

        return appointment.OwnerId == CurrentUserId;
    }
}

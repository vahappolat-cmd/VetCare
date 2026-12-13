using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using VetCareSystem.DTOs;
using VetCareSystem.Models.Enums;
using VetCareSystem.Services.Interfaces;
using VetCareSystem.ViewModels;

namespace VetCareSystem.Controllers;

public class HomeController : Controller
{
    private readonly IClinicService _clinicService;
    private readonly IVetService _vetService;
    private readonly IPetService _petService;
    private readonly IAppointmentService _appointmentService;
    private readonly IReportService _reportService;

    public HomeController(
        IClinicService clinicService,
        IVetService vetService,
        IPetService petService,
        IAppointmentService appointmentService,
        IReportService reportService)
    {
        _clinicService = clinicService;
        _vetService = vetService;
        _petService = petService;
        _appointmentService = appointmentService;
        _reportService = reportService;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeDashboardViewModel
        {
            Clinics = await _clinicService.GetAllClinicsAsync(onlyActive: true),
            Services = await _clinicService.GetServiceItemsAsync(),
            Vets = await _vetService.GetAllVetsAsync(),
            Summary = await _reportService.GetDashboardReportAsync(),
            IsAuthenticated = User.Identity?.IsAuthenticated == true
        };

        if (model.IsAuthenticated)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var now = DateTime.Now;

            if (User.IsInRole("Admin"))
            {
                model.UserRole = "Admin";
                var appointments = await _appointmentService.GetAllAppointmentsAsync();
                model.PetCount = model.Summary.ToplamHastaSayisi;
                model.PendingAppointmentCount = appointments.Count(a => a.Durum == AppointmentStatus.Bekliyor);
                model.UpcomingAppointments = appointments
                    .Where(a => a.RandevuBaslangic >= now && a.Durum is AppointmentStatus.Bekliyor or AppointmentStatus.Onaylandi)
                    .OrderBy(a => a.RandevuBaslangic)
                    .Take(5)
                    .ToList();
                model.UpcomingVaccinations = await _petService.GetUpcomingVaccinationsAsync(withinDays: 30);
            }
            else if (User.IsInRole("Veteriner"))
            {
                model.UserRole = "Veteriner";
                var vet = await _vetService.GetVetByUserIdAsync(userId);
                var appointments = vet is not null
                    ? await _appointmentService.GetAppointmentsByVetAsync(vet.Id)
                    : new List<AppointmentDto>();
                model.PetCount = model.Summary.ToplamHastaSayisi;
                model.PendingAppointmentCount = appointments.Count(a => a.Durum == AppointmentStatus.Bekliyor);
                model.UpcomingAppointments = appointments
                    .Where(a => a.RandevuBaslangic >= now && a.Durum is AppointmentStatus.Bekliyor or AppointmentStatus.Onaylandi)
                    .OrderBy(a => a.RandevuBaslangic)
                    .Take(5)
                    .ToList();
                model.UpcomingVaccinations = await _petService.GetUpcomingVaccinationsAsync(withinDays: 30);
            }
            else
            {
                model.UserRole = "Uye";
                var myPets = await _petService.GetPetsByOwnerAsync(userId);
                var myAppointments = await _appointmentService.GetAppointmentsByOwnerAsync(userId);
                model.PetCount = myPets.Count;
                model.PendingAppointmentCount = myAppointments.Count(a => a.Durum == AppointmentStatus.Bekliyor);
                model.UpcomingAppointments = myAppointments
                    .Where(a => a.RandevuBaslangic >= now && a.Durum is AppointmentStatus.Bekliyor or AppointmentStatus.Onaylandi)
                    .OrderBy(a => a.RandevuBaslangic)
                    .Take(5)
                    .ToList();
                model.UpcomingVaccinations = await _petService.GetUpcomingVaccinationsAsync(withinDays: 30, ownerId: userId);
            }
        }

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}

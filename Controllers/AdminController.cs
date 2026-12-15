using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCareSystem.DTOs;
using VetCareSystem.Services.Interfaces;
using VetCareSystem.ViewModels;

namespace VetCareSystem.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IClinicService _clinicService;
    private readonly IVetService _vetService;
    private readonly IReportService _reportService;

    public AdminController(
        IClinicService clinicService,
        IVetService vetService,
        IReportService reportService)
    {
        _clinicService = clinicService;
        _vetService = vetService;
        _reportService = reportService;
    }

    public async Task<IActionResult> Index()
    {
        var report = await _reportService.GetDashboardReportAsync();
        return View(report);
    }

    public async Task<IActionResult> Reports()
    {
        ViewBag.Services = await _clinicService.GetServiceItemsAsync();
        return View();
    }

    // --- KLİNİK CRUD ---
    public async Task<IActionResult> Clinics()
    {
        var clinics = await _clinicService.GetAllClinicsAsync();
        return View(clinics);
    }

    [HttpGet]
    public IActionResult CreateClinic()
    {
        return View(new ClinicFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateClinic(ClinicFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _clinicService.CreateClinicAsync(new CreateClinicDto
        {
            Ad = model.Ad,
            Adres = model.Adres,
            Telefon = model.Telefon,
            AcilisSaati = model.AcilisSaati,
            KapanisSaati = model.KapanisSaati,
            AktifMi = model.AktifMi
        });

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Klinik oluşturulamadı.");
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Clinics));
    }

    [HttpGet]
    public async Task<IActionResult> EditClinic(int id)
    {
        var clinic = await _clinicService.GetClinicByIdAsync(id);
        if (clinic is null)
        {
            return NotFound();
        }

        return View(new ClinicFormViewModel
        {
            Id = clinic.Id,
            Ad = clinic.Ad,
            Adres = clinic.Adres,
            Telefon = clinic.Telefon,
            AcilisSaati = clinic.AcilisSaati,
            KapanisSaati = clinic.KapanisSaati,
            AktifMi = clinic.AktifMi
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditClinic(ClinicFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _clinicService.UpdateClinicAsync(new UpdateClinicDto
        {
            Id = model.Id,
            Ad = model.Ad,
            Adres = model.Adres,
            Telefon = model.Telefon,
            AcilisSaati = model.AcilisSaati,
            KapanisSaati = model.KapanisSaati,
            AktifMi = model.AktifMi
        });

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Klinik güncellenemedi.");
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Clinics));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteClinic(int id)
    {
        var result = await _clinicService.DeleteClinicAsync(id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Clinics));
    }

    // --- HİZMET CRUD ---
    public async Task<IActionResult> Services()
    {
        ViewBag.Clinics = await _clinicService.GetAllClinicsAsync();
        var services = await _clinicService.GetServiceItemsAsync();
        return View(services);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateService(ServiceItemFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Lütfen hizmet bilgilerini eksiksiz giriniz.";
            return RedirectToAction(nameof(Services));
        }

        var result = await _clinicService.CreateServiceItemAsync(new CreateServiceItemDto
        {
            ClinicId = model.ClinicId,
            Ad = model.Ad,
            Aciklama = model.Aciklama,
            SureDakika = model.SureDakika,
            Ucret = model.Ucret
        });

        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Services));
    }

    [HttpGet]
    public async Task<IActionResult> EditService(int id)
    {
        var item = await _clinicService.GetServiceItemByIdAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        ViewBag.Clinics = await _clinicService.GetAllClinicsAsync();
        return View(new ServiceItemFormViewModel
        {
            Id = item.Id,
            ClinicId = item.ClinicId,
            Ad = item.Ad,
            Aciklama = item.Aciklama,
            SureDakika = item.SureDakika,
            Ucret = item.Ucret
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditService(ServiceItemFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Clinics = await _clinicService.GetAllClinicsAsync();
            return View(model);
        }

        var result = await _clinicService.UpdateServiceItemAsync(new UpdateServiceItemDto
        {
            Id = model.Id,
            ClinicId = model.ClinicId,
            Ad = model.Ad,
            Aciklama = model.Aciklama,
            SureDakika = model.SureDakika,
            Ucret = model.Ucret
        });

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Hizmet güncellenemedi.");
            ViewBag.Clinics = await _clinicService.GetAllClinicsAsync();
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Services));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteService(int id)
    {
        var result = await _clinicService.DeleteServiceItemAsync(id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Services));
    }

    // --- VETERİNER HEKİM CRUD ---
    public async Task<IActionResult> Vets()
    {
        var vets = await _vetService.GetAllVetsAsync();
        return View(vets);
    }

    [HttpGet]
    public async Task<IActionResult> CreateVet()
    {
        ViewBag.Clinics = await _clinicService.GetAllClinicsAsync();
        ViewBag.Services = await _clinicService.GetServiceItemsAsync();
        return View(new VetCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateVet(VetCreateViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _vetService.CreateVetAsync(new CreateVetDto
            {
                Ad = model.Ad,
                Soyad = model.Soyad,
                Email = model.Email,
                Telefon = model.Telefon,
                Sifre = model.Sifre,
                ClinicId = model.ClinicId,
                UzmanlikAlani = model.UzmanlikAlani,
                Biyografi = model.Biyografi,
                ServiceItemIds = model.SecilenHizmetIdleri
            });

            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction(nameof(Vets));
            }

            foreach (var err in result.Errors)
            {
                ModelState.AddModelError(string.Empty, err);
            }
        }

        ViewBag.Clinics = await _clinicService.GetAllClinicsAsync();
        ViewBag.Services = await _clinicService.GetServiceItemsAsync();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> EditVet(int id)
    {
        var vet = await _vetService.GetVetByIdAsync(id);
        if (vet is null)
        {
            return NotFound();
        }

        var parts = vet.TamAd.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        ViewBag.Clinics = await _clinicService.GetAllClinicsAsync();
        ViewBag.Services = await _clinicService.GetServiceItemsAsync();

        return View(new VetEditViewModel
        {
            Id = vet.Id,
            Ad = parts.Length > 0 ? parts[0] : vet.TamAd,
            Soyad = parts.Length > 1 ? parts[1] : string.Empty,
            Telefon = vet.Telefon,
            ClinicId = vet.ClinicId,
            UzmanlikAlani = vet.UzmanlikAlani,
            Biyografi = vet.Biyografi,
            SecilenHizmetIdleri = vet.Hizmetler.Select(h => h.Id).ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditVet(VetEditViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _vetService.UpdateVetAsync(new UpdateVetDto
            {
                Id = model.Id,
                Ad = model.Ad,
                Soyad = model.Soyad,
                Telefon = model.Telefon,
                ClinicId = model.ClinicId,
                UzmanlikAlani = model.UzmanlikAlani,
                Biyografi = model.Biyografi,
                ServiceItemIds = model.SecilenHizmetIdleri
            });

            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction(nameof(Vets));
            }

            ModelState.AddModelError(string.Empty, result.Message ?? "Hekim güncellenemedi.");
        }

        ViewBag.Clinics = await _clinicService.GetAllClinicsAsync();
        ViewBag.Services = await _clinicService.GetServiceItemsAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteVet(int id)
    {
        var result = await _vetService.DeleteVetAsync(id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Vets));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAvailability(VetAvailabilityFormViewModel model)
    {
        var result = await _vetService.AddAvailabilityAsync(new CreateVetAvailabilityDto
        {
            VeterinarianId = model.VeterinarianId,
            Gun = model.Gun,
            BaslangicSaati = model.BaslangicSaati,
            BitisSaati = model.BitisSaati
        });

        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Vets));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveAvailability(int availabilityId, int vetId)
    {
        var result = await _vetService.RemoveAvailabilityAsync(availabilityId, vetId);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Vets));
    }
}

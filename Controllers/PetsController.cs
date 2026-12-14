using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCareSystem.DTOs;
using VetCareSystem.Services.Interfaces;
using VetCareSystem.ViewModels;

namespace VetCareSystem.Controllers;

[Authorize]
public class PetsController : Controller
{
    private readonly IPetService _petService;
    private readonly IWebHostEnvironment _environment;

    public PetsController(IPetService petService, IWebHostEnvironment environment)
    {
        _petService = petService;
        _environment = environment;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
    private bool IsAdminOrVet => User.IsInRole("Admin") || User.IsInRole("Veteriner");

    public async Task<IActionResult> Index()
    {
        var pets = IsAdminOrVet
            ? await _petService.GetAllPetsAsync()
            : await _petService.GetPetsByOwnerAsync(CurrentUserId);

        ViewBag.UpcomingVaccinations = await _petService.GetUpcomingVaccinationsAsync(
            withinDays: 30,
            ownerId: IsAdminOrVet ? null : CurrentUserId);

        return View(pets);
    }

    public async Task<IActionResult> Details(int id)
    {
        var pet = await _petService.GetPetByIdAsync(id);
        if (pet is null)
        {
            return NotFound();
        }

        if (!IsAdminOrVet && pet.OwnerId != CurrentUserId)
        {
            return Forbid();
        }

        return View(pet);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new PetFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PetFormViewModel model)
    {
        var (photoPath, photoError) = await SavePetPhotoAsync(model.FotografDosyasi);
        if (photoError is not null)
        {
            ModelState.AddModelError(nameof(model.FotografDosyasi), photoError);
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var dto = new CreatePetDto
        {
            OwnerId = CurrentUserId,
            Ad = model.Ad,
            Tur = model.Tur,
            Irk = model.Irk,
            DogumTarihi = model.DogumTarihi,
            Kilo = model.Kilo,
            FotografYolu = photoPath
        };

        var result = await _petService.CreatePetAsync(dto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Kayıt oluşturulamadı.");
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var pet = await _petService.GetPetByIdAsync(id);
        if (pet is null)
        {
            return NotFound();
        }

        if (!User.IsInRole("Admin") && pet.OwnerId != CurrentUserId)
        {
            return Forbid();
        }

        return View(new PetFormViewModel
        {
            Id = pet.Id,
            Ad = pet.Ad,
            Tur = pet.Tur,
            Irk = pet.Irk,
            DogumTarihi = pet.DogumTarihi,
            Kilo = pet.Kilo,
            MevcutFotografYolu = pet.FotografYolu
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(PetFormViewModel model)
    {
        var (photoPath, photoError) = await SavePetPhotoAsync(model.FotografDosyasi);
        if (photoError is not null)
        {
            ModelState.AddModelError(nameof(model.FotografDosyasi), photoError);
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var dto = new UpdatePetDto
        {
            Id = model.Id,
            OwnerId = CurrentUserId,
            Ad = model.Ad,
            Tur = model.Tur,
            Irk = model.Irk,
            DogumTarihi = model.DogumTarihi,
            Kilo = model.Kilo,
            FotografYolu = photoPath
        };

        var result = await _petService.UpdatePetAsync(dto, CurrentUserId, User.IsInRole("Admin"));
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Güncelleme başarısız.");
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var pet = await _petService.GetPetByIdAsync(id);
        if (pet is null)
        {
            return NotFound();
        }

        if (!User.IsInRole("Admin") && pet.OwnerId != CurrentUserId)
        {
            return Forbid();
        }

        var result = await _petService.DeletePetAsync(id, CurrentUserId, User.IsInRole("Admin"));
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> AddVaccination(int petId)
    {
        var pet = await _petService.GetPetByIdAsync(petId);
        if (pet is null)
        {
            return NotFound();
        }

        if (!IsAdminOrVet && pet.OwnerId != CurrentUserId)
        {
            return Forbid();
        }

        return View(new VaccinationFormViewModel
        {
            PetId = pet.Id,
            PetAd = pet.Ad
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddVaccination(VaccinationFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _petService.AddVaccinationRecordAsync(
            new CreateVaccinationRecordDto
            {
                PetId = model.PetId,
                AsiAdi = model.AsiAdi,
                YapildigiTarih = model.YapildigiTarih,
                SonrakiDozTarihi = model.SonrakiDozTarihi,
                Notlar = model.Notlar
            },
            CurrentUserId,
            IsAdminOrVet);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Aşı kaydı eklenemedi.");
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = model.PetId });
    }

    [HttpGet]
    public async Task<IActionResult> EditVaccination(int id)
    {
        var record = await _petService.GetVaccinationByIdAsync(id);
        if (record is null)
        {
            return NotFound();
        }

        var pet = await _petService.GetPetByIdAsync(record.PetId);
        if (pet is null)
        {
            return NotFound();
        }

        if (!IsAdminOrVet && pet.OwnerId != CurrentUserId)
        {
            return Forbid();
        }

        return View(new VaccinationFormViewModel
        {
            Id = record.Id,
            PetId = record.PetId,
            PetAd = record.PetAd,
            AsiAdi = record.AsiAdi,
            YapildigiTarih = record.YapildigiTarih,
            SonrakiDozTarihi = record.SonrakiDozTarihi,
            Notlar = record.Notlar
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditVaccination(VaccinationFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _petService.UpdateVaccinationRecordAsync(
            new UpdateVaccinationRecordDto
            {
                Id = model.Id,
                PetId = model.PetId,
                AsiAdi = model.AsiAdi,
                YapildigiTarih = model.YapildigiTarih,
                SonrakiDozTarihi = model.SonrakiDozTarihi,
                Notlar = model.Notlar
            },
            CurrentUserId,
            IsAdminOrVet);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Aşı kaydı güncellenemedi.");
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = model.PetId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteVaccination(int id, int petId)
    {
        var result = await _petService.DeleteVaccinationRecordAsync(id, CurrentUserId, IsAdminOrVet);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = petId });
    }

    private async Task<(string? Path, string? Error)> SavePetPhotoAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            return (null, null);
        }

        if (file.Length > 5 * 1024 * 1024)
        {
            return (null, "Fotoğraf boyutu en fazla 5 MB olabilir.");
        }

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(ext))
        {
            return (null, "Yalnızca .jpg, .jpeg, .png veya .webp formatları desteklenmektedir.");
        }

        var uploadsDir = Path.Combine(_environment.WebRootPath, "uploads", "pets");
        Directory.CreateDirectory(uploadsDir);

        var fileName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(uploadsDir, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return ($"/uploads/pets/{fileName}", null);
    }
}

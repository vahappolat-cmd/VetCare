using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCareSystem.Services.Interfaces;

namespace VetCareSystem.Controllers;

[Authorize]
[Route("McpPanel")]
public class McpController : Controller
{
    private readonly IClinicService _clinicService;
    private readonly IVetService _vetService;
    private readonly IPetService _petService;

    public McpController(
        IClinicService clinicService,
        IVetService vetService,
        IPetService petService)
    {
        _clinicService = clinicService;
        _vetService = vetService;
        _petService = petService;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var isAdminOrVet = User.IsInRole("Admin") || User.IsInRole("Veteriner");

        ViewBag.Services = await _clinicService.GetServiceItemsAsync();
        ViewBag.Vets = await _vetService.GetAllVetsAsync();
        ViewBag.Pets = isAdminOrVet
            ? await _petService.GetAllPetsAsync()
            : await _petService.GetPetsByOwnerAsync(CurrentUserId);

        return View();
    }
}

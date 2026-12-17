using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using ModelContextProtocol.Server;
using VetCareSystem.DTOs;
using VetCareSystem.Services.Interfaces;

namespace VetCareSystem.McpTools;

/// <summary>
/// Yapay zekâ asistanlarının (Claude Desktop, VS Code, MCP Inspector) kullanabileceği
/// Veteriner Kliniği MCP araçları. Tüm iş kuralları ortak Service katmanı üzerinden yürütülür.
/// </summary>
[McpServerToolType]
public class VetCareMcpTools
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly IClinicService _clinicService;
    private readonly IAppointmentService _appointmentService;
    private readonly IPetService _petService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public VetCareMcpTools(
        IClinicService clinicService,
        IAppointmentService appointmentService,
        IPetService petService,
        IHttpContextAccessor httpContextAccessor)
    {
        _clinicService = clinicService;
        _appointmentService = appointmentService;
        _petService = petService;
        _httpContextAccessor = httpContextAccessor;
    }

    private (string UserId, bool IsAdmin, bool IsVet) GetCurrentActor()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var isAdmin = user?.IsInRole("Admin") ?? false;
        var isVet = user?.IsInRole("Veteriner") ?? false;
        return (userId, isAdmin, isVet);
    }

    [McpServerTool(Name = "hizmetleri_listele")]
    [Description("Klinikteki tüm aktif veteriner hizmetlerini (Id, Ad, Açıklama, SüreDakika, Ücret ve Klinik adı) listeler. Randevu veya uygun saat sorgulamadan önce doğru hizmetId değerini bulmak için kullanılmalıdır.")]
    public async Task<string> HizmetleriListeleAsync()
    {
        var services = await _clinicService.GetServiceItemsAsync();
        return JsonSerializer.Serialize(new
        {
            Basarili = true,
            ToplamHizmet = services.Count,
            Hizmetler = services.Select(s => new
            {
                s.Id,
                s.Ad,
                s.Aciklama,
                s.SureDakika,
                s.Ucret,
                s.ClinicAd
            })
        }, JsonOptions);
    }

    [McpServerTool(Name = "uygun_saatler")]
    [Description("Belirtilen tarihte ve seçilen hizmet için uygun olan veteriner hekimleri ve çakışma olmayan boş randevu saat dilimlerini listeler.")]
    public async Task<string> UygunSaatlerAsync(
        [Description("Hizmetin sayısal ID değeri (ör. hizmetleri_listele aracından alınan Id).")] int hizmetId,
        [Description("Randevu tarihi (yyyy-MM-dd formatında, ör. 2026-12-21).")] string tarih)
    {
        if (!DateTime.TryParseExact(tarih, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
        {
            return JsonSerializer.Serialize(new
            {
                Basarili = false,
                Hata = "Geçersiz tarih formatı. Lütfen 'yyyy-MM-dd' formatında bir tarih giriniz (ör. 2026-12-21)."
            }, JsonOptions);
        }

        var serviceItem = await _clinicService.GetServiceItemByIdAsync(hizmetId);
        if (serviceItem is null)
        {
            return JsonSerializer.Serialize(new
            {
                Basarili = false,
                Hata = $"ID={hizmetId} olan hizmet bulunamadı. Önce hizmetleri_listele aracını kullanabilirsiniz."
            }, JsonOptions);
        }

        var availableVets = await _appointmentService.GetAvailableVetsWithSlotsAsync(hizmetId, parsedDate);
        return JsonSerializer.Serialize(new
        {
            Basarili = true,
            Hizmet = serviceItem.Ad,
            SureDakika = serviceItem.SureDakika,
            Tarih = parsedDate.ToString("yyyy-MM-dd"),
            UygunHekimSayisi = availableVets.Count,
            Hekimler = availableVets.Select(v => new
            {
                v.VeterinarianId,
                v.TamAd,
                v.UzmanlikAlani,
                v.ClinicAd,
                BosSaatler = v.MusaitSaatler.Select(s => new
                {
                    Baslangic = s.Baslangic.ToString("yyyy-MM-dd HH:mm"),
                    Bitis = s.Bitis.ToString("yyyy-MM-dd HH:mm"),
                    s.SaatEtiketi
                })
            })
        }, JsonOptions);
    }

    [McpServerTool(Name = "asi_takvimi")]
    [Description("Yetkili kullanıcının belirtilen isme sahip evcil hayvanının geçmiş aşılarını ve bir sonraki doz tarihi yaklaşan aşılarını döner. Başka bir üyeye ait hayvan sorgulanırsa yetki hatası döner.")]
    public async Task<string> AsiTakvimiAsync(
        [Description("Aşı takvimi sorgulanacak evcil hayvanın adı (ör. Pamuk, Karabaş).")] string hayvanAdi)
    {
        var (userId, isAdmin, isVet) = GetCurrentActor();
        if (string.IsNullOrEmpty(userId))
        {
            return JsonSerializer.Serialize(new { Basarili = false, Hata = "Yetkisiz erişim." }, JsonOptions);
        }

        var allPets = await _petService.GetAllPetsAsync();
        var matchedByName = allPets
            .Where(p => p.Ad.Equals(hayvanAdi.Trim(), StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (matchedByName.Count == 0)
        {
            return JsonSerializer.Serialize(new
            {
                Basarili = false,
                Hata = $"'{hayvanAdi}' isimli evcil hayvan bulunamadı."
            }, JsonOptions);
        }

        var targetPet = (isAdmin || isVet)
            ? matchedByName.First()
            : matchedByName.FirstOrDefault(p => p.OwnerId == userId);

        if (targetPet is null)
        {
            return JsonSerializer.Serialize(new
            {
                Basarili = false,
                Hata = $"Yetki hatası: '{hayvanAdi}' isimli evcil hayvan başka bir üyeye aittir ve erişim yetkiniz yoktur."
            }, JsonOptions);
        }

        var vaccinations = await _petService.GetPetVaccinationsSplitAsync(targetPet.Id);
        return JsonSerializer.Serialize(new
        {
            Basarili = true,
            Hayvan = targetPet.Ad,
            Tur = targetPet.Tur,
            GecmisAsilar = vaccinations?.GecmisAsilar ?? [],
            YaklasanAsilar = vaccinations?.YaklasanAsilar ?? []
        }, JsonOptions);
    }

    [McpServerTool(Name = "randevu_olustur")]
    [Description("Yetkili kullanıcının belirtilen evcil hayvanı için 'Bekliyor' durumunda yeni bir veteriner randevusu oluşturur. Hekim müsait değilse veya zaman çakışması varsa servis katmanından gelen nedeni açıklar.")]
    public async Task<string> RandevuOlusturAsync(
        [Description("Randevu alınacak evcil hayvanın adı (ör. Pamuk).")] string hayvanAdi,
        [Description("Hizmetin sayısal ID değeri (hizmetleri_listele aracından alınır).")] int hizmetId,
        [Description("Veteriner hekimin sayısal ID değeri (uygun_saatler aracından alınır).")] int veterinerId,
        [Description("Randevu başlangıç tarih ve saati ('yyyy-MM-dd HH:mm' formatında, ör. '2026-12-21 10:00').")] string tarihSaat)
    {
        var (userId, isAdmin, _) = GetCurrentActor();
        if (string.IsNullOrEmpty(userId))
        {
            return JsonSerializer.Serialize(new { Basarili = false, Hata = "Yetkisiz erişim." }, JsonOptions);
        }

        if (!DateTime.TryParseExact(
                tarihSaat.Trim(),
                ["yyyy-MM-dd HH:mm", "yyyy-MM-ddTHH:mm", "yyyy-MM-dd HH:mm:ss"],
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var randevuBaslangic))
        {
            return JsonSerializer.Serialize(new
            {
                Basarili = false,
                Hata = "Geçersiz tarih/saat formatı. Lütfen 'yyyy-MM-dd HH:mm' formatında giriniz (ör. 2026-12-21 10:00)."
            }, JsonOptions);
        }

        var allPets = await _petService.GetAllPetsAsync();
        var matchedPets = allPets
            .Where(p => p.Ad.Equals(hayvanAdi.Trim(), StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (matchedPets.Count == 0)
        {
            return JsonSerializer.Serialize(new
            {
                Basarili = false,
                Hata = $"'{hayvanAdi}' isimli evcil hayvan sistemde bulunamadı."
            }, JsonOptions);
        }

        var targetPet = isAdmin
            ? matchedPets.First()
            : matchedPets.FirstOrDefault(p => p.OwnerId == userId);

        if (targetPet is null)
        {
            return JsonSerializer.Serialize(new
            {
                Basarili = false,
                Hata = $"Yetki hatası: '{hayvanAdi}' isimli evcil hayvan size ait olmadığı için randevu oluşturamazsınız."
            }, JsonOptions);
        }

        var result = await _appointmentService.CreateAppointmentAsync(
            new CreateAppointmentDto
            {
                PetId = targetPet.Id,
                ServiceItemId = hizmetId,
                VeterinarianId = veterinerId,
                RandevuBaslangic = randevuBaslangic
            },
            userId,
            isAdmin);

        if (!result.Success)
        {
            return JsonSerializer.Serialize(new
            {
                Basarili = false,
                Hata = result.Message
            }, JsonOptions);
        }

        return JsonSerializer.Serialize(new
        {
            Basarili = true,
            Mesaj = result.Message,
            Randevu = result.Data
        }, JsonOptions);
    }
}

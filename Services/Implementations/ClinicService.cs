using Microsoft.EntityFrameworkCore;
using VetCareSystem.Data;
using VetCareSystem.DTOs;
using VetCareSystem.Models.Entities;
using VetCareSystem.Services.Interfaces;

namespace VetCareSystem.Services.Implementations;

public class ClinicService : IClinicService
{
    private readonly ApplicationDbContext _context;

    public ClinicService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ClinicDto>> GetAllClinicsAsync(bool onlyActive = false)
    {
        var query = _context.Clinics.AsNoTracking();
        if (onlyActive)
        {
            query = query.Where(c => c.AktifMi);
        }

        return await query
            .OrderBy(c => c.Ad)
            .Select(c => new ClinicDto
            {
                Id = c.Id,
                Ad = c.Ad,
                Adres = c.Adres,
                Telefon = c.Telefon,
                AcilisSaati = c.AcilisSaati,
                KapanisSaati = c.KapanisSaati,
                AktifMi = c.AktifMi,
                HekimSayisi = c.Veterinarians.Count,
                HizmetSayisi = c.ServiceItems.Count
            })
            .ToListAsync();
    }

    public async Task<ClinicDto?> GetClinicByIdAsync(int id)
    {
        return await _context.Clinics
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new ClinicDto
            {
                Id = c.Id,
                Ad = c.Ad,
                Adres = c.Adres,
                Telefon = c.Telefon,
                AcilisSaati = c.AcilisSaati,
                KapanisSaati = c.KapanisSaati,
                AktifMi = c.AktifMi,
                HekimSayisi = c.Veterinarians.Count,
                HizmetSayisi = c.ServiceItems.Count
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ServiceResult<ClinicDto>> CreateClinicAsync(CreateClinicDto dto)
    {
        if (dto.KapanisSaati <= dto.AcilisSaati)
        {
            return ServiceResult<ClinicDto>.Fail("Kapanış saati açılış saatinden sonra olmalıdır.");
        }

        var clinic = new Clinic
        {
            Ad = dto.Ad.Trim(),
            Adres = dto.Adres.Trim(),
            Telefon = dto.Telefon.Trim(),
            AcilisSaati = dto.AcilisSaati,
            KapanisSaati = dto.KapanisSaati,
            AktifMi = dto.AktifMi
        };

        _context.Clinics.Add(clinic);
        await _context.SaveChangesAsync();

        var resultDto = (await GetClinicByIdAsync(clinic.Id))!;
        return ServiceResult<ClinicDto>.Ok(resultDto, "Klinik başarıyla oluşturuldu.");
    }

    public async Task<ServiceResult<ClinicDto>> UpdateClinicAsync(UpdateClinicDto dto)
    {
        if (dto.KapanisSaati <= dto.AcilisSaati)
        {
            return ServiceResult<ClinicDto>.Fail("Kapanış saati açılış saatinden sonra olmalıdır.");
        }

        var clinic = await _context.Clinics.FindAsync(dto.Id);
        if (clinic is null)
        {
            return ServiceResult<ClinicDto>.Fail("Klinik bulunamadı.");
        }

        clinic.Ad = dto.Ad.Trim();
        clinic.Adres = dto.Adres.Trim();
        clinic.Telefon = dto.Telefon.Trim();
        clinic.AcilisSaati = dto.AcilisSaati;
        clinic.KapanisSaati = dto.KapanisSaati;
        clinic.AktifMi = dto.AktifMi;

        await _context.SaveChangesAsync();
        var resultDto = (await GetClinicByIdAsync(clinic.Id))!;
        return ServiceResult<ClinicDto>.Ok(resultDto, "Klinik güncellendi.");
    }

    public async Task<ServiceResult> DeleteClinicAsync(int id)
    {
        var clinic = await _context.Clinics
            .Include(c => c.Veterinarians)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (clinic is null)
        {
            return ServiceResult.Fail("Klinik bulunamadı.");
        }

        if (clinic.Veterinarians.Count > 0)
        {
            return ServiceResult.Fail("Bu klinikte kayıtlı veteriner hekimler bulunduğu için silinemez.");
        }

        _context.Clinics.Remove(clinic);
        await _context.SaveChangesAsync();
        return ServiceResult.Ok("Klinik silindi.");
    }

    public async Task<List<ServiceItemDto>> GetServiceItemsAsync(int? clinicId = null)
    {
        var query = _context.ServiceItems
            .AsNoTracking()
            .Include(s => s.Clinic)
            .AsQueryable();

        if (clinicId.HasValue)
        {
            query = query.Where(s => s.ClinicId == clinicId.Value);
        }

        return await query
            .OrderBy(s => s.Ad)
            .Select(s => new ServiceItemDto
            {
                Id = s.Id,
                ClinicId = s.ClinicId,
                ClinicAd = s.Clinic.Ad,
                Ad = s.Ad,
                Aciklama = s.Aciklama,
                SureDakika = s.SureDakika,
                Ucret = s.Ucret
            })
            .ToListAsync();
    }

    public async Task<ServiceItemDto?> GetServiceItemByIdAsync(int id)
    {
        return await _context.ServiceItems
            .AsNoTracking()
            .Include(s => s.Clinic)
            .Where(s => s.Id == id)
            .Select(s => new ServiceItemDto
            {
                Id = s.Id,
                ClinicId = s.ClinicId,
                ClinicAd = s.Clinic.Ad,
                Ad = s.Ad,
                Aciklama = s.Aciklama,
                SureDakika = s.SureDakika,
                Ucret = s.Ucret
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ServiceResult<ServiceItemDto>> CreateServiceItemAsync(CreateServiceItemDto dto)
    {
        var clinicExists = await _context.Clinics.AnyAsync(c => c.Id == dto.ClinicId);
        if (!clinicExists)
        {
            return ServiceResult<ServiceItemDto>.Fail("Seçilen klinik bulunamadı.");
        }

        var item = new ServiceItem
        {
            ClinicId = dto.ClinicId,
            Ad = dto.Ad.Trim(),
            Aciklama = dto.Aciklama?.Trim(),
            SureDakika = dto.SureDakika,
            Ucret = dto.Ucret
        };

        _context.ServiceItems.Add(item);
        await _context.SaveChangesAsync();

        var resultDto = (await GetServiceItemByIdAsync(item.Id))!;
        return ServiceResult<ServiceItemDto>.Ok(resultDto, "Hizmet başarıyla eklendi.");
    }

    public async Task<ServiceResult<ServiceItemDto>> UpdateServiceItemAsync(UpdateServiceItemDto dto)
    {
        var item = await _context.ServiceItems.FindAsync(dto.Id);
        if (item is null)
        {
            return ServiceResult<ServiceItemDto>.Fail("Hizmet bulunamadı.");
        }

        var clinicExists = await _context.Clinics.AnyAsync(c => c.Id == dto.ClinicId);
        if (!clinicExists)
        {
            return ServiceResult<ServiceItemDto>.Fail("Seçilen klinik bulunamadı.");
        }

        item.ClinicId = dto.ClinicId;
        item.Ad = dto.Ad.Trim();
        item.Aciklama = dto.Aciklama?.Trim();
        item.SureDakika = dto.SureDakika;
        item.Ucret = dto.Ucret;

        await _context.SaveChangesAsync();
        var resultDto = (await GetServiceItemByIdAsync(item.Id))!;
        return ServiceResult<ServiceItemDto>.Ok(resultDto, "Hizmet güncellendi.");
    }

    public async Task<ServiceResult> DeleteServiceItemAsync(int id)
    {
        var item = await _context.ServiceItems
            .Include(s => s.Appointments)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (item is null)
        {
            return ServiceResult.Fail("Hizmet bulunamadı.");
        }

        if (item.Appointments.Count > 0)
        {
            return ServiceResult.Fail("Bu hizmete bağlı randevular bulunduğu için silinemez.");
        }

        _context.ServiceItems.Remove(item);
        await _context.SaveChangesAsync();
        return ServiceResult.Ok("Hizmet silindi.");
    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetCareSystem.Data;
using VetCareSystem.DTOs;
using VetCareSystem.Models.Entities;
using VetCareSystem.Services.Interfaces;

namespace VetCareSystem.Services.Implementations;

public class VetService : IVetService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public VetService(ApplicationDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<List<VetDto>> GetAllVetsAsync(int? clinicId = null, int? serviceItemId = null, string? uzmanlik = null)
    {
        var query = _context.Veterinarians
            .AsNoTracking()
            .Include(v => v.AppUser)
            .Include(v => v.Clinic)
            .Include(v => v.VetServices).ThenInclude(vs => vs.ServiceItem)
            .Include(v => v.Availabilities)
            .AsQueryable();

        if (clinicId.HasValue)
        {
            query = query.Where(v => v.ClinicId == clinicId.Value);
        }

        if (serviceItemId.HasValue)
        {
            query = query.Where(v => v.VetServices.Any(vs => vs.ServiceItemId == serviceItemId.Value));
        }

        if (!string.IsNullOrWhiteSpace(uzmanlik))
        {
            var term = uzmanlik.Trim().ToLower();
            query = query.Where(v => v.UzmanlikAlani.ToLower().Contains(term));
        }

        var vets = await query.OrderBy(v => v.AppUser.Ad).ThenBy(v => v.AppUser.Soyad).ToListAsync();
        return vets.Select(MapToDto).ToList();
    }

    public async Task<VetDto?> GetVetByIdAsync(int id)
    {
        var vet = await _context.Veterinarians
            .AsNoTracking()
            .Include(v => v.AppUser)
            .Include(v => v.Clinic)
            .Include(v => v.VetServices).ThenInclude(vs => vs.ServiceItem)
            .Include(v => v.Availabilities)
            .FirstOrDefaultAsync(v => v.Id == id);

        return vet is null ? null : MapToDto(vet);
    }

    public async Task<VetDto?> GetVetByUserIdAsync(string appUserId)
    {
        var vet = await _context.Veterinarians
            .AsNoTracking()
            .Include(v => v.AppUser)
            .Include(v => v.Clinic)
            .Include(v => v.VetServices).ThenInclude(vs => vs.ServiceItem)
            .Include(v => v.Availabilities)
            .FirstOrDefaultAsync(v => v.AppUserId == appUserId);

        return vet is null ? null : MapToDto(vet);
    }

    public async Task<ServiceResult<VetDto>> CreateVetAsync(CreateVetDto dto)
    {
        var clinicExists = await _context.Clinics.AnyAsync(c => c.Id == dto.ClinicId);
        if (!clinicExists)
        {
            return ServiceResult<VetDto>.Fail("Seçilen klinik bulunamadı.");
        }

        if (await _userManager.FindByEmailAsync(dto.Email) is not null)
        {
            return ServiceResult<VetDto>.Fail("Bu e-posta adresi zaten kayıtlı.");
        }

        var user = new AppUser
        {
            UserName = dto.Email.Trim(),
            Email = dto.Email.Trim(),
            EmailConfirmed = true,
            Ad = dto.Ad.Trim(),
            Soyad = dto.Soyad.Trim(),
            Telefon = dto.Telefon?.Trim()
        };

        var createResult = await _userManager.CreateAsync(user, dto.Sifre);
        if (!createResult.Succeeded)
        {
            return ServiceResult<VetDto>.Fail(createResult.Errors.Select(e => e.Description));
        }

        await _userManager.AddToRoleAsync(user, "Veteriner");

        var vet = new Veterinarian
        {
            AppUserId = user.Id,
            ClinicId = dto.ClinicId,
            UzmanlikAlani = dto.UzmanlikAlani.Trim(),
            Biyografi = dto.Biyografi?.Trim()
        };

        _context.Veterinarians.Add(vet);
        await _context.SaveChangesAsync();

        if (dto.ServiceItemIds.Count > 0)
        {
            var validServiceIds = await _context.ServiceItems
                .Where(s => dto.ServiceItemIds.Contains(s.Id))
                .Select(s => s.Id)
                .ToListAsync();

            foreach (var sid in validServiceIds.Distinct())
            {
                _context.VetServices.Add(new Models.Entities.VetService
                {
                    VeterinarianId = vet.Id,
                    ServiceItemId = sid
                });
            }
            await _context.SaveChangesAsync();
        }

        var resultDto = (await GetVetByIdAsync(vet.Id))!;
        return ServiceResult<VetDto>.Ok(resultDto, "Veteriner hekim başarıyla oluşturuldu.");
    }

    public async Task<ServiceResult<VetDto>> UpdateVetAsync(UpdateVetDto dto)
    {
        var vet = await _context.Veterinarians
            .Include(v => v.AppUser)
            .Include(v => v.VetServices)
            .FirstOrDefaultAsync(v => v.Id == dto.Id);

        if (vet is null)
        {
            return ServiceResult<VetDto>.Fail("Veteriner hekim bulunamadı.");
        }

        var clinicExists = await _context.Clinics.AnyAsync(c => c.Id == dto.ClinicId);
        if (!clinicExists)
        {
            return ServiceResult<VetDto>.Fail("Seçilen klinik bulunamadı.");
        }

        vet.AppUser.Ad = dto.Ad.Trim();
        vet.AppUser.Soyad = dto.Soyad.Trim();
        vet.AppUser.Telefon = dto.Telefon?.Trim();
        vet.ClinicId = dto.ClinicId;
        vet.UzmanlikAlani = dto.UzmanlikAlani.Trim();
        vet.Biyografi = dto.Biyografi?.Trim();

        _context.VetServices.RemoveRange(vet.VetServices);
        if (dto.ServiceItemIds.Count > 0)
        {
            var validServiceIds = await _context.ServiceItems
                .Where(s => dto.ServiceItemIds.Contains(s.Id))
                .Select(s => s.Id)
                .ToListAsync();

            foreach (var sid in validServiceIds.Distinct())
            {
                _context.VetServices.Add(new Models.Entities.VetService
                {
                    VeterinarianId = vet.Id,
                    ServiceItemId = sid
                });
            }
        }

        await _context.SaveChangesAsync();
        var updated = (await GetVetByIdAsync(vet.Id))!;
        return ServiceResult<VetDto>.Ok(updated, "Veteriner hekim bilgileri güncellendi.");
    }

    public async Task<ServiceResult> DeleteVetAsync(int id)
    {
        var vet = await _context.Veterinarians
            .Include(v => v.Appointments)
            .Include(v => v.AppUser)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vet is null)
        {
            return ServiceResult.Fail("Veteriner hekim bulunamadı.");
        }

        if (vet.Appointments.Count > 0)
        {
            return ServiceResult.Fail("Randevu kaydı bulunan veteriner hekim silinemez.");
        }

        var user = vet.AppUser;
        _context.Veterinarians.Remove(vet);
        await _context.SaveChangesAsync();

        await _userManager.DeleteAsync(user);
        return ServiceResult.Ok("Veteriner hekim silindi.");
    }

    public async Task<ServiceResult> AddAvailabilityAsync(CreateVetAvailabilityDto dto)
    {
        if (dto.BitisSaati <= dto.BaslangicSaati)
        {
            return ServiceResult.Fail("Bitiş saati başlangıç saatinden sonra olmalıdır.");
        }

        var vet = await _context.Veterinarians
            .Include(v => v.Clinic)
            .Include(v => v.Availabilities)
            .FirstOrDefaultAsync(v => v.Id == dto.VeterinarianId);

        if (vet is null)
        {
            return ServiceResult.Fail("Veteriner hekim bulunamadı.");
        }

        if (dto.BaslangicSaati < vet.Clinic.AcilisSaati || dto.BitisSaati > vet.Clinic.KapanisSaati)
        {
            return ServiceResult.Fail(
                $"Müsaitlik saatleri klinik çalışma saatleri ({vet.Clinic.AcilisSaati:hh\\:mm} - {vet.Clinic.KapanisSaati:hh\\:mm}) içinde olmalıdır.");
        }

        var hasOverlap = vet.Availabilities.Any(a =>
            a.Gun == dto.Gun &&
            a.BaslangicSaati < dto.BitisSaati &&
            dto.BaslangicSaati < a.BitisSaati);

        if (hasOverlap)
        {
            return ServiceResult.Fail("Bu gün için çakışan bir müsaitlik aralığı zaten mevcut.");
        }

        _context.VetAvailabilities.Add(new VetAvailability
        {
            VeterinarianId = dto.VeterinarianId,
            Gun = dto.Gun,
            BaslangicSaati = dto.BaslangicSaati,
            BitisSaati = dto.BitisSaati
        });

        await _context.SaveChangesAsync();
        return ServiceResult.Ok("Müsaitlik saati eklendi.");
    }

    public async Task<ServiceResult> RemoveAvailabilityAsync(int availabilityId, int vetId)
    {
        var item = await _context.VetAvailabilities
            .FirstOrDefaultAsync(a => a.Id == availabilityId && a.VeterinarianId == vetId);

        if (item is null)
        {
            return ServiceResult.Fail("Müsaitlik kaydı bulunamadı.");
        }

        _context.VetAvailabilities.Remove(item);
        await _context.SaveChangesAsync();
        return ServiceResult.Ok("Müsaitlik kaydı silindi.");
    }

    public async Task<List<VetAvailabilityDto>> GetVetAvailabilitiesAsync(int vetId)
    {
        return await _context.VetAvailabilities
            .AsNoTracking()
            .Where(a => a.VeterinarianId == vetId)
            .OrderBy(a => a.Gun)
            .ThenBy(a => a.BaslangicSaati)
            .Select(a => new VetAvailabilityDto
            {
                Id = a.Id,
                VeterinarianId = a.VeterinarianId,
                Gun = a.Gun,
                BaslangicSaati = a.BaslangicSaati,
                BitisSaati = a.BitisSaati
            })
            .ToListAsync();
    }

    private static VetDto MapToDto(Veterinarian vet)
    {
        return new VetDto
        {
            Id = vet.Id,
            AppUserId = vet.AppUserId,
            TamAd = vet.AppUser.TamAd,
            Email = vet.AppUser.Email ?? string.Empty,
            Telefon = vet.AppUser.Telefon,
            ClinicId = vet.ClinicId,
            ClinicAd = vet.Clinic.Ad,
            UzmanlikAlani = vet.UzmanlikAlani,
            Biyografi = vet.Biyografi,
            Hizmetler = vet.VetServices
                .Select(vs => new ServiceItemDto
                {
                    Id = vs.ServiceItem.Id,
                    ClinicId = vs.ServiceItem.ClinicId,
                    ClinicAd = vet.Clinic.Ad,
                    Ad = vs.ServiceItem.Ad,
                    Aciklama = vs.ServiceItem.Aciklama,
                    SureDakika = vs.ServiceItem.SureDakika,
                    Ucret = vs.ServiceItem.Ucret
                })
                .OrderBy(s => s.Ad)
                .ToList(),
            Musaitlikler = vet.Availabilities
                .Select(a => new VetAvailabilityDto
                {
                    Id = a.Id,
                    VeterinarianId = a.VeterinarianId,
                    Gun = a.Gun,
                    BaslangicSaati = a.BaslangicSaati,
                    BitisSaati = a.BitisSaati
                })
                .OrderBy(a => a.Gun)
                .ThenBy(a => a.BaslangicSaati)
                .ToList()
        };
    }
}

using Microsoft.EntityFrameworkCore;
using VetCareSystem.Data;
using VetCareSystem.DTOs;
using VetCareSystem.Models.Entities;
using VetCareSystem.Services.Interfaces;

namespace VetCareSystem.Services.Implementations;

public class PetService : IPetService
{
    private readonly ApplicationDbContext _context;

    public PetService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<PetDto>> GetPetsByOwnerAsync(string ownerId)
    {
        var pets = await _context.Pets
            .AsNoTracking()
            .Include(p => p.Owner)
            .Include(p => p.VaccinationRecords)
            .Where(p => p.OwnerId == ownerId)
            .OrderBy(p => p.Ad)
            .ToListAsync();

        return pets.Select(MapToDto).ToList();
    }

    public async Task<List<PetDto>> GetAllPetsAsync()
    {
        var pets = await _context.Pets
            .AsNoTracking()
            .Include(p => p.Owner)
            .Include(p => p.VaccinationRecords)
            .OrderBy(p => p.Ad)
            .ToListAsync();

        return pets.Select(MapToDto).ToList();
    }

    public async Task<PetDto?> GetPetByIdAsync(int id)
    {
        var pet = await _context.Pets
            .AsNoTracking()
            .Include(p => p.Owner)
            .Include(p => p.VaccinationRecords)
            .FirstOrDefaultAsync(p => p.Id == id);

        return pet is null ? null : MapToDto(pet);
    }

    public async Task<ServiceResult<PetDto>> CreatePetAsync(CreatePetDto dto)
    {
        var ownerExists = await _context.Users.AnyAsync(u => u.Id == dto.OwnerId);
        if (!ownerExists)
        {
            return ServiceResult<PetDto>.Fail("Hayvan sahibi bulunamadı.");
        }

        if (dto.DogumTarihi.Date > DateTime.Today)
        {
            return ServiceResult<PetDto>.Fail("Doğum tarihi bugünden ileri olamaz.");
        }

        var pet = new Pet
        {
            OwnerId = dto.OwnerId,
            Ad = dto.Ad.Trim(),
            Tur = dto.Tur.Trim(),
            Irk = dto.Irk?.Trim(),
            DogumTarihi = dto.DogumTarihi.Date,
            Kilo = dto.Kilo,
            FotografYolu = dto.FotografYolu
        };

        _context.Pets.Add(pet);
        await _context.SaveChangesAsync();

        var created = (await GetPetByIdAsync(pet.Id))!;
        return ServiceResult<PetDto>.Ok(created, "Evcil hayvan kaydı oluşturuldu.");
    }

    public async Task<ServiceResult<PetDto>> UpdatePetAsync(UpdatePetDto dto, string actorUserId, bool isAdmin)
    {
        var pet = await _context.Pets.FindAsync(dto.Id);
        if (pet is null)
        {
            return ServiceResult<PetDto>.Fail("Evcil hayvan bulunamadı.");
        }

        if (!isAdmin && pet.OwnerId != actorUserId)
        {
            return ServiceResult<PetDto>.Fail("Bu evcil hayvan kaydını düzenleme yetkiniz yok.");
        }

        if (dto.DogumTarihi.Date > DateTime.Today)
        {
            return ServiceResult<PetDto>.Fail("Doğum tarihi bugünden ileri olamaz.");
        }

        pet.Ad = dto.Ad.Trim();
        pet.Tur = dto.Tur.Trim();
        pet.Irk = dto.Irk?.Trim();
        pet.DogumTarihi = dto.DogumTarihi.Date;
        pet.Kilo = dto.Kilo;
        if (!string.IsNullOrWhiteSpace(dto.FotografYolu))
        {
            pet.FotografYolu = dto.FotografYolu;
        }

        await _context.SaveChangesAsync();
        var updated = (await GetPetByIdAsync(pet.Id))!;
        return ServiceResult<PetDto>.Ok(updated, "Evcil hayvan bilgileri güncellendi.");
    }

    public async Task<ServiceResult> DeletePetAsync(int id, string actorUserId, bool isAdmin)
    {
        var pet = await _context.Pets
            .Include(p => p.Appointments)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pet is null)
        {
            return ServiceResult.Fail("Evcil hayvan bulunamadı.");
        }

        if (!isAdmin && pet.OwnerId != actorUserId)
        {
            return ServiceResult.Fail("Bu evcil hayvan kaydını silme yetkiniz yok.");
        }

        if (pet.Appointments.Count > 0)
        {
            return ServiceResult.Fail("Geçmiş veya aktif randevusu bulunan hayvan kaydı silinemez.");
        }

        _context.Pets.Remove(pet);
        await _context.SaveChangesAsync();
        return ServiceResult.Ok("Evcil hayvan kaydı silindi.");
    }

    public async Task<ServiceResult<VaccinationRecordDto>> AddVaccinationRecordAsync(
        CreateVaccinationRecordDto dto,
        string actorUserId,
        bool isAdminOrVet)
    {
        var pet = await _context.Pets.FindAsync(dto.PetId);
        if (pet is null)
        {
            return ServiceResult<VaccinationRecordDto>.Fail("Evcil hayvan bulunamadı.");
        }

        if (!isAdminOrVet && pet.OwnerId != actorUserId)
        {
            return ServiceResult<VaccinationRecordDto>.Fail("Bu evcil hayvan için aşı kaydı ekleme yetkiniz yok.");
        }

        if (dto.SonrakiDozTarihi.HasValue && dto.SonrakiDozTarihi.Value.Date < dto.YapildigiTarih.Date)
        {
            return ServiceResult<VaccinationRecordDto>.Fail("Sonraki doz tarihi yapıldığı tarihten önce olamaz.");
        }

        var record = new VaccinationRecord
        {
            PetId = dto.PetId,
            AsiAdi = dto.AsiAdi.Trim(),
            YapildigiTarih = dto.YapildigiTarih.Date,
            SonrakiDozTarihi = dto.SonrakiDozTarihi?.Date,
            Notlar = dto.Notlar?.Trim()
        };

        _context.VaccinationRecords.Add(record);
        await _context.SaveChangesAsync();

        var resultDto = new VaccinationRecordDto
        {
            Id = record.Id,
            PetId = record.PetId,
            PetAd = pet.Ad,
            AsiAdi = record.AsiAdi,
            YapildigiTarih = record.YapildigiTarih,
            SonrakiDozTarihi = record.SonrakiDozTarihi,
            Notlar = record.Notlar
        };

        return ServiceResult<VaccinationRecordDto>.Ok(resultDto, "Aşı kaydı eklendi.");
    }

    public async Task<VaccinationRecordDto?> GetVaccinationByIdAsync(int id)
    {
        return await _context.VaccinationRecords
            .AsNoTracking()
            .Include(v => v.Pet)
            .Where(v => v.Id == id)
            .Select(v => new VaccinationRecordDto
            {
                Id = v.Id,
                PetId = v.PetId,
                PetAd = v.Pet.Ad,
                AsiAdi = v.AsiAdi,
                YapildigiTarih = v.YapildigiTarih,
                SonrakiDozTarihi = v.SonrakiDozTarihi,
                Notlar = v.Notlar
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ServiceResult<VaccinationRecordDto>> UpdateVaccinationRecordAsync(
        UpdateVaccinationRecordDto dto,
        string actorUserId,
        bool isAdminOrVet)
    {
        var record = await _context.VaccinationRecords
            .Include(v => v.Pet)
            .FirstOrDefaultAsync(v => v.Id == dto.Id);

        if (record is null)
        {
            return ServiceResult<VaccinationRecordDto>.Fail("Aşı kaydı bulunamadı.");
        }

        if (!isAdminOrVet && record.Pet.OwnerId != actorUserId)
        {
            return ServiceResult<VaccinationRecordDto>.Fail("Bu aşı kaydını düzenleme yetkiniz yok.");
        }

        if (dto.SonrakiDozTarihi.HasValue && dto.SonrakiDozTarihi.Value.Date < dto.YapildigiTarih.Date)
        {
            return ServiceResult<VaccinationRecordDto>.Fail("Sonraki doz tarihi yapıldığı tarihten önce olamaz.");
        }

        record.AsiAdi = dto.AsiAdi.Trim();
        record.YapildigiTarih = dto.YapildigiTarih.Date;
        record.SonrakiDozTarihi = dto.SonrakiDozTarihi?.Date;
        record.Notlar = dto.Notlar?.Trim();

        await _context.SaveChangesAsync();

        return ServiceResult<VaccinationRecordDto>.Ok(new VaccinationRecordDto
        {
            Id = record.Id,
            PetId = record.PetId,
            PetAd = record.Pet.Ad,
            AsiAdi = record.AsiAdi,
            YapildigiTarih = record.YapildigiTarih,
            SonrakiDozTarihi = record.SonrakiDozTarihi,
            Notlar = record.Notlar
        }, "Aşı kaydı güncellendi.");
    }

    public async Task<ServiceResult> DeleteVaccinationRecordAsync(int id, string actorUserId, bool isAdminOrVet)
    {
        var record = await _context.VaccinationRecords
            .Include(v => v.Pet)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (record is null)
        {
            return ServiceResult.Fail("Aşı kaydı bulunamadı.");
        }

        if (!isAdminOrVet && record.Pet.OwnerId != actorUserId)
        {
            return ServiceResult.Fail("Bu aşı kaydını silme yetkiniz yok.");
        }

        _context.VaccinationRecords.Remove(record);
        await _context.SaveChangesAsync();
        return ServiceResult.Ok("Aşı kaydı silindi.");
    }

    public async Task<PetVaccinationsResponseDto?> GetPetVaccinationsSplitAsync(int petId)
    {
        var pet = await _context.Pets
            .AsNoTracking()
            .Include(p => p.VaccinationRecords)
            .FirstOrDefaultAsync(p => p.Id == petId);

        if (pet is null)
        {
            return null;
        }

        var today = DateTime.Today;

        var records = pet.VaccinationRecords
            .Select(v => new VaccinationRecordDto
            {
                Id = v.Id,
                PetId = v.PetId,
                PetAd = pet.Ad,
                AsiAdi = v.AsiAdi,
                YapildigiTarih = v.YapildigiTarih,
                SonrakiDozTarihi = v.SonrakiDozTarihi,
                Notlar = v.Notlar
            })
            .ToList();

        return new PetVaccinationsResponseDto
        {
            PetId = pet.Id,
            PetAd = pet.Ad,
            GecmisAsilar = records
                .OrderByDescending(r => r.YapildigiTarih)
                .ToList(),
            YaklasanAsilar = records
                .Where(r => r.SonrakiDozTarihi.HasValue && r.SonrakiDozTarihi.Value.Date >= today)
                .OrderBy(r => r.SonrakiDozTarihi)
                .ToList()
        };
    }

    public async Task<List<VaccinationRecordDto>> GetUpcomingVaccinationsAsync(int withinDays = 30, string? ownerId = null)
    {
        var today = DateTime.Today;
        var limit = today.AddDays(withinDays);

        var query = _context.VaccinationRecords
            .AsNoTracking()
            .Include(v => v.Pet)
            .Where(v => v.SonrakiDozTarihi.HasValue &&
                        v.SonrakiDozTarihi.Value.Date >= today &&
                        v.SonrakiDozTarihi.Value.Date <= limit);

        if (!string.IsNullOrWhiteSpace(ownerId))
        {
            query = query.Where(v => v.Pet.OwnerId == ownerId);
        }

        return await query
            .OrderBy(v => v.SonrakiDozTarihi)
            .Select(v => new VaccinationRecordDto
            {
                Id = v.Id,
                PetId = v.PetId,
                PetAd = v.Pet.Ad,
                AsiAdi = v.AsiAdi,
                YapildigiTarih = v.YapildigiTarih,
                SonrakiDozTarihi = v.SonrakiDozTarihi,
                Notlar = v.Notlar
            })
            .ToListAsync();
    }

    private static PetDto MapToDto(Pet pet)
    {
        return new PetDto
        {
            Id = pet.Id,
            OwnerId = pet.OwnerId,
            OwnerAd = pet.Owner.TamAd,
            Ad = pet.Ad,
            Tur = pet.Tur,
            Irk = pet.Irk,
            DogumTarihi = pet.DogumTarihi,
            Kilo = pet.Kilo,
            FotografYolu = pet.FotografYolu,
            AsiKayitlari = pet.VaccinationRecords
                .OrderByDescending(v => v.YapildigiTarih)
                .Select(v => new VaccinationRecordDto
                {
                    Id = v.Id,
                    PetId = v.PetId,
                    PetAd = pet.Ad,
                    AsiAdi = v.AsiAdi,
                    YapildigiTarih = v.YapildigiTarih,
                    SonrakiDozTarihi = v.SonrakiDozTarihi,
                    Notlar = v.Notlar
                })
                .ToList()
        };
    }
}

using Microsoft.EntityFrameworkCore;
using VetCareSystem.Data;
using VetCareSystem.DTOs;
using VetCareSystem.Models.Entities;
using VetCareSystem.Models.Enums;
using VetCareSystem.Services.Interfaces;

namespace VetCareSystem.Services.Implementations;

public class AppointmentService : IAppointmentService
{
    private static readonly SemaphoreSlim BookingLock = new(1, 1);
    private readonly ApplicationDbContext _context;

    public AppointmentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<AppointmentDto>> GetAllAppointmentsAsync()
    {
        return await BaseAppointmentQuery()
            .OrderByDescending(a => a.RandevuBaslangic)
            .Select(a => MapProjection(a))
            .ToListAsync();
    }

    public async Task<List<AppointmentDto>> GetAppointmentsByOwnerAsync(string ownerId)
    {
        return await BaseAppointmentQuery()
            .Where(a => a.Pet.OwnerId == ownerId)
            .OrderByDescending(a => a.RandevuBaslangic)
            .Select(a => MapProjection(a))
            .ToListAsync();
    }

    public async Task<List<AppointmentDto>> GetAppointmentsByVetAsync(int vetId)
    {
        return await BaseAppointmentQuery()
            .Where(a => a.VeterinarianId == vetId)
            .OrderByDescending(a => a.RandevuBaslangic)
            .Select(a => MapProjection(a))
            .ToListAsync();
    }

    public async Task<AppointmentDto?> GetAppointmentByIdAsync(int id)
    {
        return await BaseAppointmentQuery()
            .Where(a => a.Id == id)
            .Select(a => MapProjection(a))
            .FirstOrDefaultAsync();
    }

    public async Task<List<AvailableSlotDto>> GetAvailableSlotsAsync(int vetId, int serviceItemId, DateTime date)
    {
        var schedule = await BuildScheduleSlotsAsync(vetId, serviceItemId, date);
        return schedule
            .Where(s => !s.DoluMu)
            .Select(s => new AvailableSlotDto
            {
                Baslangic = s.Baslangic,
                Bitis = s.Bitis
            })
            .ToList();
    }

    public Task<List<ScheduleSlotDto>> GetScheduleSlotsAsync(int vetId, int serviceItemId, DateTime date)
    {
        return BuildScheduleSlotsAsync(vetId, serviceItemId, date);
    }

    private async Task<List<ScheduleSlotDto>> BuildScheduleSlotsAsync(int vetId, int serviceItemId, DateTime date)
    {
        var vet = await _context.Veterinarians
            .AsNoTracking()
            .Include(v => v.Clinic)
            .Include(v => v.Availabilities)
            .Include(v => v.VetServices)
            .FirstOrDefaultAsync(v => v.Id == vetId);

        if (vet is null || !vet.Clinic.AktifMi)
        {
            return [];
        }

        if (!vet.VetServices.Any(vs => vs.ServiceItemId == serviceItemId))
        {
            return [];
        }

        var serviceItem = await _context.ServiceItems.AsNoTracking().FirstOrDefaultAsync(s => s.Id == serviceItemId);
        if (serviceItem is null)
        {
            return [];
        }

        var targetDate = date.Date;
        var dayAvailabilities = vet.Availabilities
            .Where(a => a.Gun == targetDate.DayOfWeek)
            .OrderBy(a => a.BaslangicSaati)
            .ToList();

        if (dayAvailabilities.Count == 0)
        {
            return [];
        }

        var dayStart = targetDate;
        var dayEnd = targetDate.AddDays(1);

        var existingAppointments = await _context.Appointments
            .AsNoTracking()
            .Where(a => a.VeterinarianId == vetId &&
                        a.Durum != AppointmentStatus.Reddedildi &&
                        a.Durum != AppointmentStatus.IptalEdildi &&
                        a.RandevuBaslangic < dayEnd &&
                        a.RandevuBitis > dayStart)
            .Select(a => new { a.RandevuBaslangic, a.RandevuBitis })
            .ToListAsync();

        var slots = new List<ScheduleSlotDto>();
        var duration = TimeSpan.FromMinutes(serviceItem.SureDakika);
        var step = TimeSpan.FromMinutes(30);
        var now = DateTime.Now;

        foreach (var avail in dayAvailabilities)
        {
            var effectiveStart = avail.BaslangicSaati > vet.Clinic.AcilisSaati
                ? avail.BaslangicSaati
                : vet.Clinic.AcilisSaati;

            var effectiveEnd = avail.BitisSaati < vet.Clinic.KapanisSaati
                ? avail.BitisSaati
                : vet.Clinic.KapanisSaati;

            for (var cursor = effectiveStart; cursor + duration <= effectiveEnd; cursor += step)
            {
                var slotStart = targetDate.Add(cursor);
                var slotEnd = slotStart.Add(duration);

                if (slotStart <= now)
                {
                    continue;
                }

                var hasConflict = existingAppointments.Any(a =>
                    a.RandevuBaslangic < slotEnd && slotStart < a.RandevuBitis);

                slots.Add(new ScheduleSlotDto
                {
                    Baslangic = slotStart,
                    Bitis = slotEnd,
                    DoluMu = hasConflict
                });
            }
        }

        return slots;
    }

    public async Task<List<AvailableVetWithSlotsDto>> GetAvailableVetsWithSlotsAsync(int serviceItemId, DateTime date)
    {
        var vets = await _context.Veterinarians
            .AsNoTracking()
            .Include(v => v.AppUser)
            .Include(v => v.Clinic)
            .Where(v => v.Clinic.AktifMi && v.VetServices.Any(vs => vs.ServiceItemId == serviceItemId))
            .OrderBy(v => v.AppUser.Ad)
            .ThenBy(v => v.AppUser.Soyad)
            .ToListAsync();

        var result = new List<AvailableVetWithSlotsDto>();
        foreach (var vet in vets)
        {
            var slots = await GetAvailableSlotsAsync(vet.Id, serviceItemId, date);
            if (slots.Count > 0)
            {
                result.Add(new AvailableVetWithSlotsDto
                {
                    VeterinarianId = vet.Id,
                    TamAd = vet.AppUser.TamAd,
                    UzmanlikAlani = vet.UzmanlikAlani,
                    ClinicAd = vet.Clinic.Ad,
                    MusaitSaatler = slots
                });
            }
        }

        return result;
    }

    public async Task<ServiceResult<AppointmentDto>> CreateAppointmentAsync(
        CreateAppointmentDto dto,
        string actorUserId,
        bool isAdmin)
    {
        if (dto.RandevuBaslangic <= DateTime.Now)
        {
            return ServiceResult<AppointmentDto>.Fail("Geçmiş bir tarih veya saat için randevu oluşturulamaz.");
        }

        await BookingLock.WaitAsync();
        try
        {
            var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Id == dto.PetId);
            if (pet is null)
            {
                return ServiceResult<AppointmentDto>.Fail("Evcil hayvan bulunamadı.");
            }

            if (!isAdmin && pet.OwnerId != actorUserId)
            {
                return ServiceResult<AppointmentDto>.Fail("Yalnızca kendi evcil hayvanınız için randevu alabilirsiniz.");
            }

            var vet = await _context.Veterinarians
                .Include(v => v.Clinic)
                .Include(v => v.VetServices)
                .Include(v => v.Availabilities)
                .FirstOrDefaultAsync(v => v.Id == dto.VeterinarianId);

            if (vet is null)
            {
                return ServiceResult<AppointmentDto>.Fail("Veteriner hekim bulunamadı.");
            }

            if (!vet.Clinic.AktifMi)
            {
                return ServiceResult<AppointmentDto>.Fail("Seçilen klinik şu anda aktif değildir.");
            }

            var serviceItem = await _context.ServiceItems.FirstOrDefaultAsync(s => s.Id == dto.ServiceItemId);
            if (serviceItem is null)
            {
                return ServiceResult<AppointmentDto>.Fail("Seçilen hizmet bulunamadı.");
            }

            if (!vet.VetServices.Any(vs => vs.ServiceItemId == dto.ServiceItemId))
            {
                return ServiceResult<AppointmentDto>.Fail("Seçilen veteriner hekim bu hizmeti vermemektedir.");
            }

            var randevuBaslangic = dto.RandevuBaslangic;
            var randevuBitis = randevuBaslangic.AddMinutes(serviceItem.SureDakika);

            if (randevuBaslangic.Date != randevuBitis.Date)
            {
                return ServiceResult<AppointmentDto>.Fail("Randevu süresi gün sonunu aşamaz.");
            }

            var startTime = randevuBaslangic.TimeOfDay;
            var endTime = randevuBitis.TimeOfDay;

            // Klinik çalışma saatleri kontrolü
            if (startTime < vet.Clinic.AcilisSaati || endTime > vet.Clinic.KapanisSaati)
            {
                return ServiceResult<AppointmentDto>.Fail(
                    $"Randevu saatleri klinik çalışma saatleri ({vet.Clinic.AcilisSaati:hh\\:mm} - {vet.Clinic.KapanisSaati:hh\\:mm}) içinde olmalıdır.");
            }

            // Hekim müsaitlik kontrolü
            var isWithinAvailability = vet.Availabilities.Any(a =>
                a.Gun == randevuBaslangic.DayOfWeek &&
                a.BaslangicSaati <= startTime &&
                endTime <= a.BitisSaati);

            if (!isWithinAvailability)
            {
                return ServiceResult<AppointmentDto>.Fail("Seçilen tarih ve saat veteriner hekimin çalışma saatleri dışındadır.");
            }

            // Hekim çakışma kontrolü (Bekliyor, Onaylandi ve Tamamlandi randevuların tümü saati doldurur)
            var vetConflict = await _context.Appointments.AnyAsync(a =>
                a.VeterinarianId == dto.VeterinarianId &&
                a.Durum != AppointmentStatus.Reddedildi &&
                a.Durum != AppointmentStatus.IptalEdildi &&
                a.RandevuBaslangic < randevuBitis &&
                randevuBaslangic < a.RandevuBitis);

            if (vetConflict)
            {
                return ServiceResult<AppointmentDto>.Fail("Seçilen saat aralığı doludur; aynı saate ikinci bir randevu alınamaz.");
            }

            // Evcil hayvan çakışma kontrolü
            var petConflict = await _context.Appointments.AnyAsync(a =>
                a.PetId == dto.PetId &&
                a.Durum != AppointmentStatus.Reddedildi &&
                a.Durum != AppointmentStatus.IptalEdildi &&
                a.RandevuBaslangic < randevuBitis &&
                randevuBaslangic < a.RandevuBitis);

            if (petConflict)
            {
                return ServiceResult<AppointmentDto>.Fail("Bu evcil hayvanın seçilen saat aralığında başka bir randevusu bulunmaktadır.");
            }

            var appointment = new Appointment
            {
                PetId = dto.PetId,
                VeterinarianId = dto.VeterinarianId,
                ServiceItemId = dto.ServiceItemId,
                RandevuBaslangic = randevuBaslangic,
                RandevuBitis = randevuBitis,
                ToplamUcret = serviceItem.Ucret,
                Durum = AppointmentStatus.Bekliyor,
                OlusturulmaTarihi = DateTime.UtcNow
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            var created = (await GetAppointmentByIdAsync(appointment.Id))!;
            return ServiceResult<AppointmentDto>.Ok(created, "Randevu talebi başarıyla oluşturuldu.");
        }
        finally
        {
            BookingLock.Release();
        }
    }

    public async Task<ServiceResult> ApproveAsync(int appointmentId, string actorUserId, bool isAdmin)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Veterinarian)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment is null)
        {
            return ServiceResult.Fail("Randevu bulunamadı.");
        }

        if (!isAdmin && appointment.Veterinarian.AppUserId != actorUserId)
        {
            return ServiceResult.Fail("Bu randevuyu onaylama yetkiniz yok.");
        }

        if (appointment.Durum != AppointmentStatus.Bekliyor)
        {
            return ServiceResult.Fail("Yalnızca bekleyen randevular onaylanabilir.");
        }

        appointment.Durum = AppointmentStatus.Onaylandi;
        await _context.SaveChangesAsync();
        return ServiceResult.Ok("Randevu onaylandı.");
    }

    public async Task<ServiceResult> RejectAsync(int appointmentId, string actorUserId, bool isAdmin)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Veterinarian)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment is null)
        {
            return ServiceResult.Fail("Randevu bulunamadı.");
        }

        if (!isAdmin && appointment.Veterinarian.AppUserId != actorUserId)
        {
            return ServiceResult.Fail("Bu randevuyu reddetme yetkiniz yok.");
        }

        if (appointment.Durum != AppointmentStatus.Bekliyor)
        {
            return ServiceResult.Fail("Yalnızca bekleyen randevular reddedilebilir.");
        }

        appointment.Durum = AppointmentStatus.Reddedildi;
        await _context.SaveChangesAsync();
        return ServiceResult.Ok("Randevu reddedildi.");
    }

    public async Task<ServiceResult> CompleteAsync(CompleteAppointmentDto dto, string actorUserId, bool isAdmin)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Veterinarian)
            .FirstOrDefaultAsync(a => a.Id == dto.AppointmentId);

        if (appointment is null)
        {
            return ServiceResult.Fail("Randevu bulunamadı.");
        }

        if (!isAdmin && appointment.Veterinarian.AppUserId != actorUserId)
        {
            return ServiceResult.Fail("Bu randevuyu tamamlama yetkiniz yok.");
        }

        if (appointment.Durum is not (AppointmentStatus.Bekliyor or AppointmentStatus.Onaylandi or AppointmentStatus.Tamamlandi))
        {
            return ServiceResult.Fail("Bu durumdaki bir randevu tamamlanamaz.");
        }

        appointment.Durum = AppointmentStatus.Tamamlandi;
        appointment.MuayeneNotu = dto.MuayeneNotu.Trim();
        await _context.SaveChangesAsync();
        return ServiceResult.Ok("Randevu tamamlandı ve muayene notu kaydedildi.");
    }

    public async Task<ServiceResult> CancelAsync(int appointmentId, string actorUserId, bool isAdmin)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Pet)
            .Include(a => a.Veterinarian)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment is null)
        {
            return ServiceResult.Fail("Randevu bulunamadı.");
        }

        var isOwner = appointment.Pet.OwnerId == actorUserId;
        var isVet = appointment.Veterinarian.AppUserId == actorUserId;

        if (!isAdmin && !isOwner && !isVet)
        {
            return ServiceResult.Fail("Bu randevuyu iptal etme yetkiniz yok.");
        }

        if (appointment.Durum is AppointmentStatus.Tamamlandi or AppointmentStatus.IptalEdildi or AppointmentStatus.Reddedildi)
        {
            return ServiceResult.Fail("Bu randevu iptal edilemez.");
        }

        appointment.Durum = AppointmentStatus.IptalEdildi;
        await _context.SaveChangesAsync();
        return ServiceResult.Ok("Randevu iptal edildi.");
    }

    public async Task<ServiceResult> DeleteAsync(int appointmentId, string actorUserId, bool isAdmin)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Pet)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment is null)
        {
            return ServiceResult.Fail("Randevu bulunamadı.");
        }

        if (!isAdmin && appointment.Pet.OwnerId != actorUserId)
        {
            return ServiceResult.Fail("Bu randevuyu silme yetkiniz yok.");
        }

        if (!isAdmin && appointment.Durum is AppointmentStatus.Bekliyor or AppointmentStatus.Onaylandi)
        {
            return ServiceResult.Fail("Aktif randevular silinmeden önce iptal edilmelidir.");
        }

        _context.Appointments.Remove(appointment);
        await _context.SaveChangesAsync();
        return ServiceResult.Ok("Randevu kaydı silindi.");
    }

    private IQueryable<Appointment> BaseAppointmentQuery()
    {
        return _context.Appointments
            .AsNoTracking()
            .Include(a => a.Pet).ThenInclude(p => p.Owner)
            .Include(a => a.Veterinarian).ThenInclude(v => v.AppUser)
            .Include(a => a.ServiceItem);
    }

    private static AppointmentDto MapProjection(Appointment a) => new()
    {
        Id = a.Id,
        PetId = a.PetId,
        PetAd = a.Pet.Ad,
        PetTur = a.Pet.Tur,
        OwnerId = a.Pet.OwnerId,
        OwnerAd = a.Pet.Owner.TamAd,
        VeterinarianId = a.VeterinarianId,
        VeterinarianAd = a.Veterinarian.AppUser.TamAd,
        ServiceItemId = a.ServiceItemId,
        ServiceItemAd = a.ServiceItem.Ad,
        SureDakika = a.ServiceItem.SureDakika,
        RandevuBaslangic = a.RandevuBaslangic,
        RandevuBitis = a.RandevuBitis,
        ToplamUcret = a.ToplamUcret,
        Durum = a.Durum,
        MuayeneNotu = a.MuayeneNotu,
        OlusturulmaTarihi = a.OlusturulmaTarihi
    };
}

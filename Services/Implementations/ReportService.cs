using Microsoft.EntityFrameworkCore;
using VetCareSystem.Data;
using VetCareSystem.DTOs;
using VetCareSystem.Models.Enums;
using VetCareSystem.Services.Interfaces;

namespace VetCareSystem.Services.Implementations;

public class ReportService : IReportService
{
    private readonly ApplicationDbContext _context;

    public ReportService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardReportDto> GetDashboardReportAsync()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var next30Days = today.AddDays(30);

        var appointments = await _context.Appointments
            .AsNoTracking()
            .Include(a => a.Veterinarian).ThenInclude(v => v.AppUser)
            .Include(a => a.ServiceItem)
            .ToListAsync();

        var serviceDistributions = await GetServiceRevenueReportAsync();

        return new DashboardReportDto
        {
            ToplamKlinikSayisi = await _context.Clinics.CountAsync(c => c.AktifMi),
            ToplamVeterinerSayisi = await _context.Veterinarians.CountAsync(),
            ToplamHastaSayisi = await _context.Pets.CountAsync(),
            ToplamRandevuSayisi = appointments.Count,
            BekleyenRandevuSayisi = appointments.Count(a => a.Durum == AppointmentStatus.Bekliyor),
            BugunkuRandevuSayisi = appointments.Count(a =>
                a.RandevuBaslangic >= today &&
                a.RandevuBaslangic < tomorrow &&
                a.Durum != AppointmentStatus.IptalEdildi &&
                a.Durum != AppointmentStatus.Reddedildi),
            YaklasanAsiSayisi = await _context.VaccinationRecords.CountAsync(v =>
                v.SonrakiDozTarihi.HasValue &&
                v.SonrakiDozTarihi.Value.Date >= today &&
                v.SonrakiDozTarihi.Value.Date <= next30Days),
            ToplamTamamlananGelir = appointments
                .Where(a => a.Durum == AppointmentStatus.Tamamlandi)
                .Sum(a => a.ToplamUcret),
            HekimYogunluklari = appointments
                .GroupBy(a => new { a.VeterinarianId, HekimAd = a.Veterinarian.AppUser.TamAd })
                .Select(g => new VetWorkloadDto
                {
                    VeterinarianId = g.Key.VeterinarianId,
                    HekimAd = g.Key.HekimAd,
                    ToplamRandevu = g.Count(),
                    TamamlananRandevu = g.Count(x => x.Durum == AppointmentStatus.Tamamlandi)
                })
                .OrderByDescending(x => x.ToplamRandevu)
                .ToList(),
            HizmetDagilimlari = serviceDistributions
        };
    }

    public async Task<List<ServiceRevenueDto>> GetServiceRevenueReportAsync()
    {
        var appointments = await _context.Appointments
            .AsNoTracking()
            .Include(a => a.ServiceItem)
            .Where(a => a.Durum != AppointmentStatus.IptalEdildi && a.Durum != AppointmentStatus.Reddedildi)
            .ToListAsync();

        return appointments
            .GroupBy(a => new { a.ServiceItemId, HizmetAd = a.ServiceItem.Ad })
            .Select(g => new ServiceRevenueDto
            {
                ServiceItemId = g.Key.ServiceItemId,
                HizmetAd = g.Key.HizmetAd,
                Adet = g.Count(),
                TamamlananAdet = g.Count(x => x.Durum == AppointmentStatus.Tamamlandi),
                ToplamGelir = g.Where(x => x.Durum == AppointmentStatus.Tamamlandi).Sum(x => x.ToplamUcret)
            })
            .OrderByDescending(x => x.Adet)
            .ToList();
    }
}

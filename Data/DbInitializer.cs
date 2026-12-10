using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetCareSystem.Models.Entities;
using VetCareSystem.Models.Enums;

namespace VetCareSystem.Data;

/// <summary>
/// Uygulama başlangıcında veritabanı şemasını, rolleri ve başlangıç verilerini (Seed Data) oluşturur.
/// </summary>
public static class DbInitializer
{
    public static readonly string[] Roles = ["Admin", "Veteriner", "Uye"];

    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var services = scope.ServiceProvider;

        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var configuration = services.GetRequiredService<IConfiguration>();

        await context.Database.MigrateAsync();

        // 1. Roller
        foreach (var roleName in Roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        var adminEmail = configuration["SeedSettings:AdminEmail"] ?? "b231200009@sakarya.edu.tr";
        var adminPassword = configuration["SeedSettings:AdminPassword"];
        var defaultUserPassword = configuration["SeedSettings:DefaultUserPassword"];

        if (string.IsNullOrWhiteSpace(adminPassword) || string.IsNullOrWhiteSpace(defaultUserPassword))
        {
            throw new InvalidOperationException(
                "SeedSettings:AdminPassword ve SeedSettings:DefaultUserPassword yapılandırmada tanımlanmalıdır.");
        }

        // 2. Admin Kullanıcısı
        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var legacyAdmin = await userManager.FindByEmailAsync("ogrencinumarasi@sakarya.edu.tr");
            if (legacyAdmin is not null)
            {
                await userManager.SetUserNameAsync(legacyAdmin, adminEmail);
                await userManager.SetEmailAsync(legacyAdmin, adminEmail);
                legacyAdmin.EmailConfirmed = true;
                legacyAdmin.Ad = "Vahap";
                legacyAdmin.Soyad = "Polat";
                await userManager.UpdateAsync(legacyAdmin);
            }
            else
            {
                var adminUser = new AppUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    Ad = "Vahap",
                    Soyad = "Polat",
                    Telefon = "0264 000 0000"
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }

        // 3. Klinik ve Hizmetler
        if (!await context.Clinics.AnyAsync())
        {
            var clinic = new Clinic
            {
                Ad = "Sakarya Pati Veteriner Kliniği",
                Adres = "Kemalpaşa Mah. Üniversite Cad. No:42 Serdivan / Sakarya",
                Telefon = "0264 555 0101",
                AcilisSaati = new TimeSpan(9, 0, 0),
                KapanisSaati = new TimeSpan(19, 0, 0),
                AktifMi = true
            };
            context.Clinics.Add(clinic);
            await context.SaveChangesAsync();

            var serviceItems = new List<ServiceItem>
            {
                new()
                {
                    ClinicId = clinic.Id,
                    Ad = "Genel Muayene",
                    Aciklama = "Kapsamlı fiziksel muayene, ateş ve genel sağlık kontrolü.",
                    SureDakika = 30,
                    Ucret = 500m
                },
                new()
                {
                    ClinicId = clinic.Id,
                    Ad = "Karma Aşı Uygulaması",
                    Aciklama = "Kedi ve köpekler için yıllık koruyucu karma aşı.",
                    SureDakika = 20,
                    Ucret = 650m
                },
                new()
                {
                    ClinicId = clinic.Id,
                    Ad = "Kuduz Aşısı",
                    Aciklama = "Yasal zorunlu yıllık kuduz aşısı ve karne işleme.",
                    SureDakika = 15,
                    Ucret = 450m
                },
                new()
                {
                    ClinicId = clinic.Id,
                    Ad = "Kısırlaştırma Operasyonu",
                    Aciklama = "Anestezi altında steril kısırlaştırma cerrahisi ve post-op kontrol.",
                    SureDakika = 90,
                    Ucret = 3500m
                },
                new()
                {
                    ClinicId = clinic.Id,
                    Ad = "Diş Taşı Temizliği",
                    Aciklama = "Ultrasonik cihaz ile diş taşı temizliği ve ağız bakımı.",
                    SureDakika = 45,
                    Ucret = 1800m
                },
                new()
                {
                    ClinicId = clinic.Id,
                    Ad = "Tıraş ve Tırnak Bakımı",
                    Aciklama = "Hijyenik tüy kesimi, kulak temizliği ve tırnak bakımı.",
                    SureDakika = 40,
                    Ucret = 700m
                }
            };
            context.ServiceItems.AddRange(serviceItems);
            await context.SaveChangesAsync();

            // 4. Örnek Veteriner Hekimler
            var vet1User = new AppUser
            {
                UserName = "ayse.yilmaz@vetcare.local",
                Email = "ayse.yilmaz@vetcare.local",
                EmailConfirmed = true,
                Ad = "Ayşe",
                Soyad = "Yılmaz",
                Telefon = "0532 111 2233"
            };
            if (await userManager.CreateAsync(vet1User, defaultUserPassword) is { Succeeded: true })
            {
                await userManager.AddToRoleAsync(vet1User, "Veteriner");

                var vet1 = new Veterinarian
                {
                    AppUserId = vet1User.Id,
                    ClinicId = clinic.Id,
                    UzmanlikAlani = "Küçük Hayvan & Dahiliye",
                    Biyografi = "Ankara Üniversitesi Veteriner Fakültesi mezunu, 8 yıllık kedi ve köpek dahiliye deneyimi."
                };
                context.Veterinarians.Add(vet1);
                await context.SaveChangesAsync();

                // Vet1 hizmetleri: Muayene, Karma Aşı, Kuduz Aşısı, Diş Temizliği, Tıraş
                foreach (var s in serviceItems.Where(x => x.Ad != "Kısırlaştırma Operasyonu"))
                {
                    context.VetServices.Add(new VetService { VeterinarianId = vet1.Id, ServiceItemId = s.Id });
                }

                // Vet1 müsaitlik: Pazartesi - Cuma 09:00 - 17:00
                DayOfWeek[] vet1Days =
                [
                    DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday
                ];
                foreach (var day in vet1Days)
                {
                    context.VetAvailabilities.Add(new VetAvailability
                    {
                        VeterinarianId = vet1.Id,
                        Gun = day,
                        BaslangicSaati = new TimeSpan(9, 0, 0),
                        BitisSaati = new TimeSpan(17, 0, 0)
                    });
                }
            }

            var vet2User = new AppUser
            {
                UserName = "mehmet.kaya@vetcare.local",
                Email = "mehmet.kaya@vetcare.local",
                EmailConfirmed = true,
                Ad = "Mehmet",
                Soyad = "Kaya",
                Telefon = "0533 444 5566"
            };
            if (await userManager.CreateAsync(vet2User, defaultUserPassword) is { Succeeded: true })
            {
                await userManager.AddToRoleAsync(vet2User, "Veteriner");

                var vet2 = new Veterinarian
                {
                    AppUserId = vet2User.Id,
                    ClinicId = clinic.Id,
                    UzmanlikAlani = "Cerrahi & Egzotik Hayvanlar",
                    Biyografi = "Yumuşak doku cerrahisi ve egzotik hayvan sağlığı konusunda uzman veteriner hekim."
                };
                context.Veterinarians.Add(vet2);
                await context.SaveChangesAsync();

                // Vet2 hizmetleri: Muayene, Kısırlaştırma, Diş Temizliği, Karma Aşı
                foreach (var s in serviceItems.Where(x =>
                    x.Ad is "Genel Muayene" or "Kısırlaştırma Operasyonu" or "Diş Taşı Temizliği" or "Karma Aşı Uygulaması"))
                {
                    context.VetServices.Add(new VetService { VeterinarianId = vet2.Id, ServiceItemId = s.Id });
                }

                // Vet2 müsaitlik: Pazartesi - Cumartesi 10:00 - 18:00
                DayOfWeek[] vet2Days =
                [
                    DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                    DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday
                ];
                foreach (var day in vet2Days)
                {
                    context.VetAvailabilities.Add(new VetAvailability
                    {
                        VeterinarianId = vet2.Id,
                        Gun = day,
                        BaslangicSaati = new TimeSpan(10, 0, 0),
                        BitisSaati = new TimeSpan(18, 0, 0)
                    });
                }
            }

            await context.SaveChangesAsync();

            // 5. Örnek Hayvan Sahibi (Üye), Evcil Hayvanlar ve Aşı Kayıtları
            var ownerUser = new AppUser
            {
                UserName = "ahmet.demir@vetcare.local",
                Email = "ahmet.demir@vetcare.local",
                EmailConfirmed = true,
                Ad = "Ahmet",
                Soyad = "Demir",
                Telefon = "0542 777 8899"
            };
            if (await userManager.CreateAsync(ownerUser, defaultUserPassword) is { Succeeded: true })
            {
                await userManager.AddToRoleAsync(ownerUser, "Uye");

                var pet1 = new Pet
                {
                    OwnerId = ownerUser.Id,
                    Ad = "Pamuk",
                    Tur = "Kedi",
                    Irk = "British Shorthair",
                    DogumTarihi = new DateTime(2023, 5, 10),
                    Kilo = 4.2m
                };
                var pet2 = new Pet
                {
                    OwnerId = ownerUser.Id,
                    Ad = "Karabaş",
                    Tur = "Köpek",
                    Irk = "Golden Retriever",
                    DogumTarihi = new DateTime(2022, 3, 15),
                    Kilo = 28.5m
                };
                context.Pets.AddRange(pet1, pet2);
                await context.SaveChangesAsync();

                context.VaccinationRecords.AddRange(
                    new VaccinationRecord
                    {
                        PetId = pet1.Id,
                        AsiAdi = "Karma Aşı (FVRCP)",
                        YapildigiTarih = DateTime.Today.AddMonths(-6),
                        SonrakiDozTarihi = DateTime.Today.AddMonths(6),
                        Notlar = "Yan etki gözlenmedi."
                    },
                    new VaccinationRecord
                    {
                        PetId = pet1.Id,
                        AsiAdi = "Kuduz Aşısı",
                        YapildigiTarih = DateTime.Today.AddYears(-1).AddDays(10),
                        SonrakiDozTarihi = DateTime.Today.AddDays(10),
                        Notlar = "Yaklaşan yıllık hatırlatma dozu."
                    },
                    new VaccinationRecord
                    {
                        PetId = pet2.Id,
                        AsiAdi = "Köpek Karma Aşı (DHPPi-L)",
                        YapildigiTarih = DateTime.Today.AddMonths(-4),
                        SonrakiDozTarihi = DateTime.Today.AddMonths(8),
                        Notlar = "Yıllık rutin aşı."
                    }
                );
                await context.SaveChangesAsync();

                // Örnek tamamlanmış ve yaklaşan randevu
                var firstVet = await context.Veterinarians.FirstOrDefaultAsync();
                var examService = serviceItems.First(s => s.Ad == "Genel Muayene");
                if (firstVet is not null)
                {
                    var pastStart = DateTime.Today.AddDays(-14).AddHours(10);
                    var futureDate = DateTime.Today.AddDays(2);
                    // Hafta sonuna denk gelirse Pazartesiye kaydır
                    while (futureDate.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
                    {
                        futureDate = futureDate.AddDays(1);
                    }
                    var futureStart = futureDate.AddHours(11);

                    context.Appointments.AddRange(
                        new Appointment
                        {
                            PetId = pet1.Id,
                            VeterinarianId = firstVet.Id,
                            ServiceItemId = examService.Id,
                            RandevuBaslangic = pastStart,
                            RandevuBitis = pastStart.AddMinutes(examService.SureDakika),
                            ToplamUcret = examService.Ucret,
                            Durum = AppointmentStatus.Tamamlandi,
                            MuayeneNotu = "Genel durumu gayet iyi, iştah ve ateş normal."
                        },
                        new Appointment
                        {
                            PetId = pet2.Id,
                            VeterinarianId = firstVet.Id,
                            ServiceItemId = examService.Id,
                            RandevuBaslangic = futureStart,
                            RandevuBitis = futureStart.AddMinutes(examService.SureDakika),
                            ToplamUcret = examService.Ucret,
                            Durum = AppointmentStatus.Onaylandi
                        }
                    );
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}

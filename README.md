# VetCare — Veteriner Kliniği Randevu ve Hasta Takip Sistemi

| Bilgi | Detay |
| :--- | :--- |
| **Öğrenci Numarası** | `b231200009` |
| **Adı Soyadı** | `Vahap Polat` |
| **Ders Grubu** | `A` |
| **GitHub Bağlantısı** | `[https://github.com/KULLANICI_ADI/REPO_ADI]` |

---

## 1. Proje Tanıtımı ve Kullanılan Teknolojiler

**VetCare**, veteriner kliniklerinin randevu planlama, evcil hayvan hasta kartı, aşı takvimi, hekim müsaitlik ve raporlama süreçlerini tek bir merkezî iş kuralları (Service) katmanı üzerinde yöneten modern bir web uygulamasıdır. Aynı servis katmanı **MVC arayüzü**, **REST API** ve **MCP (Model Context Protocol) sunucusu** tarafından ortak kullanılır; iş kuralları hiçbir katmanda tekrar edilmez.

### Kullanılan Teknolojiler ve Paketler
- **Platform:** ASP.NET Core MVC (**.NET 10 LTS**), C#
- **ORM & Veri Erişimi:** Entity Framework Core (Code First, Migration), LINQ
- **Veritabanı:** SQLite (`appsettings.json` üzerinden yönetilen bağlantı dizesi)
- **Kimlik Doğrulama & Yetkilendirme:** ASP.NET Core Identity (Rol tabanlı + özel MCP Bearer/API Key şeması)
- **Ön Yüz (UI/UX):** Bootstrap 5.3, Bootstrap Icons, HTML5, CSS3, JavaScript, jQuery, jQuery Validation Unobtrusive
- **API Katmanı:** ASP.NET Core REST API (yalnızca DTO döner, standart HTTP durum kodları)
- **Yapay Zekâ Entegrasyonu:** Resmi C# MCP SDK — `ModelContextProtocol.AspNetCore` (`2.4.1`)

### Katmanlı Klasör Yapısı (Tek Proje İçinde Modüler Yapı)
```text
VetCareSystem/
├── Controllers/
│   ├── AdminController.cs           # Admin CRUD & Raporlar
│   ├── AppointmentsController.cs    # Randevu sihirbazı & durum yönetimi
│   ├── AccountController.cs         # Identity Giriş / Kayıt / Çıkış
│   ├── HomeController.cs            # Landing Page & Role-Based Dashboard
│   ├── McpController.cs             # Arayüz içi MCP Test Konsolu (/McpPanel)
│   ├── PetsController.cs            # Evcil hayvan, fotoğraf yükleme & aşı CRUD
│   ├── VetController.cs             # Veteriner hekim paneli & müsaitlikler
│   └── Api/                         # REST API Controller'ları (yalnızca DTO)
├── Data/
│   ├── ApplicationDbContext.cs
│   ├── DbInitializer.cs             # Roller ve Seed Data
│   └── Migrations/
├── DTOs/                            # API, MCP ve Service veri transfer nesneleri
├── McpTools/
│   └── VetCareMcpTools.cs           # [McpServerToolType] araçları
├── Models/
│   ├── Entities/                    # Veritabanı varlık sınıfları
│   └── Enums/                       # AppointmentStatus
├── Security/
│   └── McpApiKeyAuthenticationHandler.cs
├── Services/
│   ├── Interfaces/                  # IClinicService, IVetService, IPetService, IAppointmentService, IReportService
│   └── Implementations/             # Tüm iş kuralları ve LINQ sorguları
├── ViewModels/                      # MVC form & dashboard modelleri
├── Views/                           # Razor görünümleri (Bootstrap 5 + Toast + Modal)
└── wwwroot/                         # CSS, JS ve güvenli yükleme klasörü (/uploads/pets)
```

### Kurulum ve Çalıştırma
```bash
dotnet restore
dotnet ef database update
dotnet run
```
> **Not:** Uygulama başlangıcında `DbInitializer` otomatik olarak migration'ları uygular, rolleri ve başlangıç verilerini oluşturur. Seed şifreleri C# koduna sabitlenmemiş olup `appsettings.json` (`SeedSettings`) üzerinden okunur.

### Başlangıç (Seed) Kullanıcıları
| Rol | E-posta | Açıklama |
| :--- | :--- | :--- |
| **Admin** | `b231200009@sakarya.edu.tr` | Tüm klinik, hizmet, hekim, randevu ve raporlara tam erişim |
| **Veteriner** | `ayse.yilmaz@vetcare.local` | Küçük Hayvan & Dahiliye — Pzt–Cum `09:00–17:00` |
| **Veteriner** | `mehmet.kaya@vetcare.local` | Cerrahi & Egzotik Hayvanlar — Pzt–Cmt `10:00–18:00` |
| **Uye** | `ahmet.demir@vetcare.local` | Hayvan sahibi — `Pamuk` (Kedi) ve `Karabaş` (Köpek) |

*(Geliştirme ortamı seed şifreleri `appsettings.json` → `SeedSettings` bölümünde yapılandırılmıştır; `Admin` için `"sau"` kabul edilecek şekilde `PasswordOptions` gevşetilmiştir.)*

---

## 2. Veritabanı Modeli ve ER Diyagramı

Aşağıdaki diyagram `ApplicationDbContext` içindeki tüm varlıkları, birincil/yabancı anahtarları ve kardinalite ilişkilerini göstermektedir:

```mermaid
erDiagram
    AspNetUsers {
        string Id PK
        string UserName
        string Email
        string Ad
        string Soyad
        string Telefon
    }

    Clinics {
        int Id PK
        string Ad
        string Adres
        string Telefon
        timespan AcilisSaati
        timespan KapanisSaati
        bool AktifMi
    }

    ServiceItems {
        int Id PK
        int ClinicId FK
        string Ad
        string Aciklama
        int SureDakika
        decimal Ucret
    }

    Veterinarians {
        int Id PK
        string AppUserId FK
        int ClinicId FK
        string UzmanlikAlani
        string Biyografi
    }

    VetServices {
        int VeterinarianId PK, FK
        int ServiceItemId PK, FK
    }

    VetAvailabilities {
        int Id PK
        int VeterinarianId FK
        int Gun
        timespan BaslangicSaati
        timespan BitisSaati
    }

    Pets {
        int Id PK
        string OwnerId FK
        string Ad
        string Tur
        string Irk
        datetime DogumTarihi
        decimal Kilo
        string FotografYolu
    }

    VaccinationRecords {
        int Id PK
        int PetId FK
        string AsiAdi
        datetime YapildigiTarih
        datetime SonrakiDozTarihi
        string Notlar
    }

    Appointments {
        int Id PK
        int PetId FK
        int VeterinarianId FK
        int ServiceItemId FK
        datetime RandevuBaslangic
        datetime RandevuBitis
        decimal ToplamUcret
        int Durum
        string MuayeneNotu
        datetime OlusturulmaTarihi
    }

    AspNetUsers ||--o| Veterinarians : "AppUserId (1:0..1)"
    AspNetUsers ||--o{ Pets : "OwnerId (1:N)"
    Clinics ||--o{ ServiceItems : "ClinicId (1:N)"
    Clinics ||--o{ Veterinarians : "ClinicId (1:N)"
    Veterinarians ||--o{ VetServices : "VeterinarianId (1:N)"
    ServiceItems ||--o{ VetServices : "ServiceItemId (1:N)"
    Veterinarians ||--o{ VetAvailabilities : "VeterinarianId (1:N)"
    Pets ||--o{ VaccinationRecords : "PetId (1:N)"
    Pets ||--o{ Appointments : "PetId (1:N)"
    Veterinarians ||--o{ Appointments : "VeterinarianId (1:N)"
    ServiceItems ||--o{ Appointments : "ServiceItemId (1:N)"
```

### Veri Modeli Özeti
- **`AppUser` (`AspNetUsers`):** `IdentityUser` sınıfından türeyen temel kullanıcı varlığı (`Ad`, `Soyad`, `Telefon`).
- **`Clinic` & `ServiceItem`:** Kliniklerin çalışma saatlerini (`AcilisSaati`, `KapanisSaati`) ve sundukları hizmetlerin süre/ücretlerini (`SureDakika`, `Ucret`) tutar (`1:N`).
- **`Veterinarian`, `VetService` & `VetAvailability`:** Identity kullanıcısına `1:1` bağlı hekim profillerini, çoktan-çoka verebildikleri hizmetleri (`VetService`) ve haftalık müsaitlik aralıklarını (`DayOfWeek`, `BaslangicSaati`, `BitisSaati`) yönetir.
- **`Pet` & `VaccinationRecord`:** Hayvan sahibine (`OwnerId`) bağlı evcil hayvan profillerini (isteğe bağlı `FotografYolu`) ve geçmiş/gelecek aşı dozlarını tutar (`1:N`).
- **`Appointment`:** Hasta, hekim ve hizmet ilişkilerini; otomatik hesaplanan bitiş zamanını (`RandevuBitis`), ücreti (`ToplamUcret`), durum yaşam döngüsünü (`Bekliyor`, `Onaylandi`, `Reddedildi`, `Tamamlandi`, `IptalEdildi`) ve hekimin girdiği `MuayeneNotu` alanını saklar.

### Temel İş Kuralları (Service Katmanı)
- **Otomatik Süre & Ücret:** `RandevuBitis = RandevuBaslangic.AddMinutes(ServiceItem.SureDakika)` ve `ToplamUcret = ServiceItem.Ucret`.
- **Çalışma Saati Kontrolü:** Randevu hem kliniğin (`AcilisSaati`–`KapanisSaati`) hem de hekimin ilgili gündeki `VetAvailability` aralığının içinde kalmalıdır.
- **Çakışma (Overlap) Kontrolü:** `Reddedildi` ve `IptalEdildi` dışındaki mevcut randevularla `YeniBaslangic < MevcutBitis && YeniBitis > MevcutBaslangic` koşulu hem hekim hem de evcil hayvan için kontrol edilir.
- **Güvenli Fotoğraf Yükleme:** `wwwroot/uploads/pets/` altına yalnızca `.jpg`, `.jpeg`, `.png`, `.webp` uzantıları ve en fazla `5 MB` boyut kabul edilir; dosya adları `GUID` ile yeniden oluşturulur.

---

## 3. Kullanıcı Rolleri ve Yetkilendirme Yapısı

Sistemde ASP.NET Core Identity tabanlı 3 rol bulunur:

| Rol | Erişim ve Yetki Kapsamı |
| :--- | :--- |
| **Admin** | Klinik, hizmet ve veteriner hekim CRUD işlemleri; hekim hizmet/müsaitlik atama; tüm randevuları görüntüleme/onaylama/reddetme/tamamlama; tüm hasta ve aşı kayıtları; `Dashboard` ve AJAX REST API raporları. |
| **Veteriner** | Kendi müsaitlik saatlerini görüntüleme/ekleme/silme; yalnızca kendisine atanmış randevuları onaylama, reddetme, tamamlama ve `MuayeneNotu` girme/güncelleme; muayene sırasında ilgili hastaya aşı kaydı ekleme. |
| **Uye** | Yalnızca kendi evcil hayvanlarını ve aşı kayıtlarını görüntüleme, ekleme, güncelleme, silme (IDOR korumalı); dinamik randevu sihirbazıyla randevu oluşturma; kendi randevularını ve muayene notlarını görüntüleme, iptal etme. |

### Güvenlik Önlemleri
- **IDOR Koruması:** `Uye` rolündeki kullanıcılar URL üzerinden ID değiştirse dahi başka bir üyenin evcil hayvanına, aşı kaydına veya randevusuna erişemez (`403 Forbidden` / `AccessDenied`).
- **REST API Durum Kodları:** `/api/*` yollarında çerez yönlendirmesi (`302`) kapatılarak doğrudan `401 Unauthorized` ve `403 Forbidden` döndürülür.
- **MCP Yetkilendirmesi:** `/mcp` uç noktası `McpPolicy` ile korunur; `Authorization: Bearer <token>` veya `X-Api-Key: <token>` başlığı `McpAuth:Tokens` (`appsettings.Development.json`, ortam değişkenleri veya `dotnet user-secrets`) üzerinden Identity kullanıcısına ve rollerine eşlenir. Üretim ortamı parolaları ve token'ları `.gitignore` ve `appsettings.json` dışı yapılandırma ile depodan hariç tutulur.
- **Çift Taraflı Doğrulama:** Tüm MVC formlarında hem istemci tarafı (`_ValidationScriptsPartial` / jQuery Validation Unobtrusive) hem sunucu tarafı (`ModelState.IsValid`) doğrulaması zorunludur.

---

## 4. REST API Uçları ve Örnek JSON Çıktıları

Tüm uçlar doğrudan Entity yerine **DTO** sınıfları döner ve iş mantığını `Services/` katmanındaki LINQ sorguları üzerinden çalıştırır.

| Metot | Uç Nokta | Yetki | Açıklama | Durum Kodları |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/clinics` | Anonim | Aktif klinikleri listeler | `200` |
| `GET` | `/api/clinics/{id}/services` | Anonim | Kliniğe ait hizmetleri listeler | `200` |
| `GET` | `/api/veterinarians?uzmanlik=&serviceId=&clinicId=` | Anonim | Hekimleri uzmanlık/hizmet/klinik filtreli listeler | `200` |
| `GET` | `/api/veterinarians/available?serviceId={id}&date={yyyy-MM-dd}` | Anonim | Tarih ve hizmete göre uygun hekimleri ve boş saatleri döner | `200`, `400`, `404` |
| `GET` | `/api/vets/{id}/available-slots?serviceItemId={id}&date={yyyy-MM-dd}` | Anonim | Belirli hekim için boş saat dilimlerini döner | `200` |
| `GET` | `/api/vets/{id}/schedule-slots?serviceItemId={id}&date={yyyy-MM-dd}` | Anonim | Dolu ve boş tüm saat dilimlerini (`DoluMu`) döner | `200` |
| `GET` | `/api/pets` | Authenticated | Kullanıcının (veya Admin/Veteriner için tüm) evcil hayvanlarını listeler | `200`, `401` |
| `GET` | `/api/pets/{petId}/vaccinations` | Authenticated | Geçmiş ve yaklaşan aşıları tarih sıralı döner | `200`, `401`, `403`, `404` |
| `POST` | `/api/pets` | Authenticated | Yeni evcil hayvan oluşturur | `201`, `400`, `401` |
| `GET` | `/api/appointments` / `/api/appointments/{id}` | Authenticated | Role göre randevuları listeler / detay döner | `200`, `401`, `403`, `404` |
| `POST` | `/api/appointments` | Authenticated | Yeni randevu oluşturur (çakışma kontrollü) | `201`, `400`, `401` |
| `POST` | `/api/appointments/{id}/cancel` | Authenticated | Randevuyu iptal eder | `200`, `400`, `401` |
| `GET` | `/api/reports/dashboard` | Admin | Özet dashboard istatistiklerini döner | `200`, `401`, `403` |
| `GET` | `/api/reports/services` | Admin | Hizmet bazlı randevu ve ciro raporunu (`GroupBy`/`Sum`) döner | `200`, `401`, `403` |

### Örnek 1 — `GET /api/veterinarians/available?serviceId=1&date=2026-12-21` (`200 OK`)
```json
[
  {
    "veterinarianId": 1,
    "tamAd": "Ayşe Yılmaz",
    "uzmanlikAlani": "Küçük Hayvan & Dahiliye",
    "clinicAd": "Sakarya Pati Veteriner Kliniği",
    "musaitSaatler": [
      {
        "baslangic": "2026-12-21T09:00:00",
        "bitis": "2026-12-21T09:30:00",
        "saatEtiketi": "09:00 - 09:30"
      },
      {
        "baslangic": "2026-12-21T09:30:00",
        "bitis": "2026-12-21T10:00:00",
        "saatEtiketi": "09:30 - 10:00"
      }
    ]
  }
]
```

### Örnek 2 — `GET /api/pets/1/vaccinations` (`200 OK`)
```json
{
  "petId": 1,
  "petAd": "Pamuk",
  "gecmisAsilar": [
    {
      "id": 1,
      "petId": 1,
      "petAd": "Pamuk",
      "asiAdi": "Karma Aşı (FVRCP)",
      "yapildigiTarih": "2026-06-16T00:00:00",
      "sonrakiDozTarihi": "2027-06-16T00:00:00",
      "notlar": "Yan etki gözlenmedi."
    }
  ],
  "yaklasanAsilar": [
    {
      "id": 2,
      "petId": 1,
      "petAd": "Pamuk",
      "asiAdi": "Kuduz Aşısı",
      "yapildigiTarih": "2025-12-26T00:00:00",
      "sonrakiDozTarihi": "2026-12-26T00:00:00",
      "notlar": "Yaklaşan yıllık hatırlatma dozu."
    }
  ]
}
```

### Örnek 3 — `GET /api/reports/services` (`200 OK`)
```json
[
  {
    "serviceItemId": 1,
    "hizmetAd": "Genel Muayene",
    "adet": 2,
    "tamamlananAdet": 1,
    "toplamGelir": 500.00,
    "toplamRandevuSayisi": 2,
    "tamamlananRandevuSayisi": 1,
    "toplamCiro": 500.00
  }
]
```

### Örnek 4 — `POST /api/appointments`
**İstek:**
```json
{
  "petId": 1,
  "veterinarianId": 1,
  "serviceItemId": 1,
  "randevuBaslangic": "2026-12-21T10:00:00"
}
```

**Başarılı Cevap (`201 Created`):**
```json
{
  "id": 3,
  "petId": 1,
  "petAd": "Pamuk",
  "petTur": "Kedi",
  "ownerId": "...",
  "ownerAd": "Ahmet Demir",
  "veterinarianId": 1,
  "veterinarianAd": "Ayşe Yılmaz",
  "serviceItemId": 1,
  "serviceItemAd": "Genel Muayene",
  "sureDakika": 30,
  "randevuBaslangic": "2026-12-21T10:00:00",
  "randevuBitis": "2026-12-21T10:30:00",
  "toplamUcret": 500.00,
  "durum": 0,
  "durumMetni": "Bekliyor",
  "muayeneNotu": null,
  "olusturulmaTarihi": "2026-12-16T14:00:00Z"
}
```

**Çakışma Cevabı (`400 Bad Request`):**
```json
{
  "success": false,
  "message": "Seçilen saat aralığı doludur; aynı saate ikinci bir randevu alınamaz.",
  "errors": [
    "Seçilen saat aralığı doludur; aynı saate ikinci bir randevu alınamaz."
  ]
}
```

---

## 5. MCP (Model Context Protocol) Araçları ve Entegrasyonu

Uygulama, resmi **`ModelContextProtocol.AspNetCore` (`2.4.1`)** SDK'sı ile Streamable HTTP üzerinden **`/mcp`** uç noktasında hizmet verir. Tüm araçlar `McpTools/VetCareMcpTools.cs` içinde tanımlıdır ve doğrudan Service katmanını çağırır. Ayrıca giriş yapmış kullanıcılar üst menüdeki **MCP Araçları** (`/McpPanel`) sayfasından `/mcp` sunucusuna canlı JSON-RPC istekleri gönderip araçları tarayıcı içinden test edebilir.

### Tanımlı MCP Araçları
| Araç Adı | Parametreler | Tür | Açıklama |
| :--- | :--- | :--- | :--- |
| `hizmetleri_listele` | — | Okuma | Klinikteki aktif hizmetleri (`Id`, `Ad`, `Aciklama`, `SureDakika`, `Ucret`, `ClinicAd`) listeler. |
| `uygun_saatler` | `hizmetId` (`int`), `tarih` (`yyyy-MM-dd`) | Okuma | Seçilen tarih ve hizmet için uygun hekimleri ve çakışmasız boş saat dilimlerini döner. |
| `asi_takvimi` | `hayvanAdi` (`string`) | Okuma | Yetkili kullanıcının evcil hayvanının geçmiş ve yaklaşan aşılarını döner (yetkisiz hayvanda yetki hatası). |
| `randevu_olustur` | `hayvanAdi` (`string`), `hizmetId` (`int`), `veterinerId` (`int`), `tarihSaat` (`yyyy-MM-dd HH:mm`) | Yazma | Yetkili kullanıcının hayvanı için `Bekliyor` durumunda randevu oluşturur; çakışma/müsaitlik nedenini açıkça döner. |

### Örnek MCP İstemci Konfigürasyonu (`mcp-client-config.example.json`)
```json
{
  "mcpServers": {
    "vetcare-system": {
      "type": "http",
      "url": "http://localhost:5000/mcp",
      "headers": {
        "Authorization": "Bearer vetcare-uye-token"
      }
    }
  }
}
```

### MCP Inspector ile Test Adımları
1. Uygulamayı başlatın (`dotnet run --urls http://localhost:5000`).
2. `npx @modelcontextprotocol/inspector` komutunu çalıştırın.
3. Transport Type: **Streamable HTTP**, URL: `http://localhost:5000/mcp`.
4. Header olarak `Authorization: Bearer vetcare-uye-token` (veya `vetcare-admin-token` / `vetcare-vet-token`) ekleyin.
5. `List Tools` ile 4 aracı doğrulayıp çağrı yapın.

### Örnek Yapay Zekâ Asistanı Çağrı Senaryoları
- **Senaryo 1 — Aşı Hatırlatma:**
  - *Kullanıcı:* `"Pamuk'un bir sonraki aşısı ne zaman?"`
  - *Araç Çağrısı:* `asi_takvimi(hayvanAdi: "Pamuk")`
  - *Beklenen Yanıt:* Pamuk'un geçmiş aşıları ile yaklaşan **Kuduz Aşısı** sonraki doz tarihi listelenir.
- **Senaryo 2 — Hizmet Keşfi ve Boş Saat Sorgulama:**
  - *Kullanıcı:* `"Pazartesi günü Genel Muayene için hangi hekimler müsait?"`
  - *Araç Çağrıları:* `hizmetleri_listele()` → `uygun_saatler(hizmetId: 1, tarih: "2026-12-21")`
  - *Beklenen Yanıt:* Ayşe Yılmaz ve Mehmet Kaya'nın çakışmasız boş saat dilimleri listelenir.
- **Senaryo 3 — Randevu Oluşturma ve Çakışma Yönetimi:**
  - *Kullanıcı:* `"Pamuk için Pazartesi saat 10:00'da Ayşe Yılmaz'dan Genel Muayene randevusu al."`
  - *Araç Çağrısı:* `randevu_olustur(hayvanAdi: "Pamuk", hizmetId: 1, veterinerId: 1, tarihSaat: "2026-12-21 10:00")`
  - *Beklenen Yanıt:* Randevu `Bekliyor` durumunda oluşturulur; aynı saat tekrar istenirse servis katmanındaki çakışma mesajı asistan tarafından kullanıcıya açıklanır.

---

## 6. Ekran Görüntüleri

Uygulamanın ana ekranları, yönetim panelleri, dinamik randevu akışı ve MCP istemci entegrasyonuna ait ekran görüntüleri aşağıdadır.

### 6.1. Ana Sayfa (Landing Page)
![Ana Sayfa](docs/screenshots/01-landing-page.png)

### 6.2. Rol Bazlı Dashboard (Admin / Veteriner / Üye)
![Dashboard](docs/screenshots/02-dashboard.png)

### 6.3. Admin Paneli — Klinik, Hizmet ve Hekim Yönetimi
![Admin Paneli](docs/screenshots/03-admin-panel.png)

### 6.4. Admin Paneli — AJAX Raporlar ve Müsaitlik Analizi
![AJAX Raporlar](docs/screenshots/04-admin-reports-ajax.png)

### 6.5. Veteriner Paneli ve Müsaitlik Saatleri
![Veteriner Paneli](docs/screenshots/05-vet-panel.png)

### 6.6. Üye Paneli — Evcil Hayvanlar, Aşı Takvimi ve Dinamik Randevu Sihirbazı
![Üye Paneli](docs/screenshots/06-member-panel.png)

### 6.7. Web Arayüzü MCP Araçları Konsolu (`/McpPanel`)
![Web MCP Konsolu](docs/screenshots/07-web-mcp-panel.png)

### 6.8. MCP Inspector Bağlantısı ve Araç Çağrıları
![MCP Inspector](docs/screenshots/08-mcp-inspector.png)

using System.ComponentModel.DataAnnotations;

namespace VetCareSystem.ViewModels;

public class ClinicFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Klinik adı zorunludur.")]
    [MaxLength(150)]
    [Display(Name = "Klinik Adı")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adres zorunludur.")]
    [MaxLength(300)]
    [Display(Name = "Adres")]
    public string Adres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon zorunludur.")]
    [MaxLength(20)]
    [Display(Name = "Telefon")]
    public string Telefon { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Açılış Saati")]
    public TimeSpan AcilisSaati { get; set; } = new(9, 0, 0);

    [Required]
    [Display(Name = "Kapanış Saati")]
    public TimeSpan KapanisSaati { get; set; } = new(19, 0, 0);

    [Display(Name = "Aktif Mi?")]
    public bool AktifMi { get; set; } = true;
}

public class ServiceItemFormViewModel
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Klinik")]
    public int ClinicId { get; set; }

    [Required(ErrorMessage = "Hizmet adı zorunludur.")]
    [MaxLength(150)]
    [Display(Name = "Hizmet Adı")]
    public string Ad { get; set; } = string.Empty;

    [MaxLength(500)]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    [Required]
    [Range(5, 480)]
    [Display(Name = "Süre (Dakika)")]
    public int SureDakika { get; set; } = 30;

    [Required]
    [Range(0, 100000)]
    [Display(Name = "Ücret (₺)")]
    public decimal Ucret { get; set; }
}

public class VetCreateViewModel
{
    [Required(ErrorMessage = "Ad zorunludur.")]
    [MaxLength(100)]
    [Display(Name = "Ad")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [MaxLength(100)]
    [Display(Name = "Soyad")]
    public string Soyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [MaxLength(20)]
    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [DataType(DataType.Password)]
    [Display(Name = "Geçici Şifre")]
    public string Sifre { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Klinik")]
    public int ClinicId { get; set; }

    [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
    [MaxLength(150)]
    [Display(Name = "Uzmanlık Alanı")]
    public string UzmanlikAlani { get; set; } = string.Empty;

    [MaxLength(1000)]
    [Display(Name = "Biyografi")]
    public string? Biyografi { get; set; }

    [Display(Name = "Verebildiği Hizmetler")]
    public List<int> SecilenHizmetIdleri { get; set; } = [];
}

public class VetEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad zorunludur.")]
    [MaxLength(100)]
    [Display(Name = "Ad")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [MaxLength(100)]
    [Display(Name = "Soyad")]
    public string Soyad { get; set; } = string.Empty;

    [MaxLength(20)]
    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    [Required]
    [Display(Name = "Klinik")]
    public int ClinicId { get; set; }

    [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
    [MaxLength(150)]
    [Display(Name = "Uzmanlık Alanı")]
    public string UzmanlikAlani { get; set; } = string.Empty;

    [MaxLength(1000)]
    [Display(Name = "Biyografi")]
    public string? Biyografi { get; set; }

    [Display(Name = "Verebildiği Hizmetler")]
    public List<int> SecilenHizmetIdleri { get; set; } = [];
}

public class VetAvailabilityFormViewModel
{
    public int VeterinarianId { get; set; }

    [Display(Name = "Gün")]
    public DayOfWeek Gun { get; set; }

    [Display(Name = "Başlangıç Saati")]
    public TimeSpan BaslangicSaati { get; set; } = new(9, 0, 0);

    [Display(Name = "Bitiş Saati")]
    public TimeSpan BitisSaati { get; set; } = new(17, 0, 0);
}

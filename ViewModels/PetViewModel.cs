using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace VetCareSystem.ViewModels;

public class PetFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Evcil hayvan adı zorunludur.")]
    [MaxLength(100)]
    [Display(Name = "Adı")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tür zorunludur.")]
    [MaxLength(50)]
    [Display(Name = "Tür (Kedi, Köpek, Kuş vb.)")]
    public string Tur { get; set; } = string.Empty;

    [MaxLength(100)]
    [Display(Name = "Irk")]
    public string? Irk { get; set; }

    [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Doğum Tarihi")]
    public DateTime DogumTarihi { get; set; } = DateTime.Today.AddYears(-1);

    [Required(ErrorMessage = "Kilo zorunludur.")]
    [Range(0.05, 500, ErrorMessage = "Kilo 0.05 ile 500 kg arasında olmalıdır.")]
    [Display(Name = "Kilo (kg)")]
    public decimal Kilo { get; set; } = 1.0m;

    [Display(Name = "Mevcut Fotoğraf")]
    public string? MevcutFotografYolu { get; set; }

    [Display(Name = "Fotoğraf Yükle")]
    public IFormFile? FotografDosyasi { get; set; }
}

public class VaccinationFormViewModel
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public string PetAd { get; set; } = string.Empty;

    [Required(ErrorMessage = "Aşı adı zorunludur.")]
    [MaxLength(150)]
    [Display(Name = "Aşı Adı")]
    public string AsiAdi { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Yapıldığı Tarih")]
    public DateTime YapildigiTarih { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Sonraki Doz Tarihi")]
    public DateTime? SonrakiDozTarihi { get; set; }

    [MaxLength(500)]
    [Display(Name = "Notlar")]
    public string? Notlar { get; set; }
}

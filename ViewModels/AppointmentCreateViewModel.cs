using System.ComponentModel.DataAnnotations;
using VetCareSystem.DTOs;

namespace VetCareSystem.ViewModels;

public class AppointmentCreateViewModel
{
    [Required(ErrorMessage = "Lütfen bir evcil hayvan seçiniz.")]
    [Display(Name = "Evcil Hayvan")]
    public int PetId { get; set; }

    [Required(ErrorMessage = "Lütfen bir hizmet seçiniz.")]
    [Display(Name = "Hizmet")]
    public int ServiceItemId { get; set; }

    [Required(ErrorMessage = "Lütfen bir veteriner hekim seçiniz.")]
    [Display(Name = "Veteriner Hekim")]
    public int VeterinarianId { get; set; }

    [Required(ErrorMessage = "Lütfen randevu tarihi seçiniz.")]
    [DataType(DataType.Date)]
    [Display(Name = "Randevu Tarihi")]
    public DateTime Tarih { get; set; } = DateTime.Today.AddDays(1);

    [Required(ErrorMessage = "Lütfen bir saat seçiniz.")]
    [Display(Name = "Randevu Saati")]
    public string SecilenSaat { get; set; } = string.Empty;

    public List<PetDto> KullaniciHayvanlari { get; set; } = [];
    public List<ServiceItemDto> Hizmetler { get; set; } = [];
    public List<VetDto> Veterinerler { get; set; } = [];
}

public class AppointmentCompleteViewModel
{
    public int AppointmentId { get; set; }
    public string PetAd { get; set; } = string.Empty;
    public string ServiceAd { get; set; } = string.Empty;
    public DateTime RandevuBaslangic { get; set; }

    [Required(ErrorMessage = "Muayene notu zorunludur.")]
    [MaxLength(2000)]
    [Display(Name = "Muayene / Tedavi Notu")]
    public string MuayeneNotu { get; set; } = string.Empty;
}

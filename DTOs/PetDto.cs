using System.ComponentModel.DataAnnotations;

namespace VetCareSystem.DTOs;

public class PetDto
{
    public int Id { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public string OwnerAd { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
    public string? Irk { get; set; }
    public DateTime DogumTarihi { get; set; }
    public decimal Kilo { get; set; }
    public string? FotografYolu { get; set; }
    public List<VaccinationRecordDto> AsiKayitlari { get; set; } = [];
}

public class CreatePetDto
{
    public string OwnerId { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Ad { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Tur { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Irk { get; set; }

    public DateTime DogumTarihi { get; set; }

    [Range(0.05, 500)]
    public decimal Kilo { get; set; }

    public string? FotografYolu { get; set; }
}

public class UpdatePetDto : CreatePetDto
{
    public int Id { get; set; }
}

public class VaccinationRecordDto
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public string PetAd { get; set; } = string.Empty;
    public string AsiAdi { get; set; } = string.Empty;
    public DateTime YapildigiTarih { get; set; }
    public DateTime? SonrakiDozTarihi { get; set; }
    public string? Notlar { get; set; }
}

public class CreateVaccinationRecordDto
{
    public int PetId { get; set; }

    [Required, MaxLength(150)]
    public string AsiAdi { get; set; } = string.Empty;

    public DateTime YapildigiTarih { get; set; }
    public DateTime? SonrakiDozTarihi { get; set; }

    [MaxLength(500)]
    public string? Notlar { get; set; }
}

public class UpdateVaccinationRecordDto : CreateVaccinationRecordDto
{
    public int Id { get; set; }
}

public class PetVaccinationsResponseDto
{
    public int PetId { get; set; }
    public string PetAd { get; set; } = string.Empty;
    public List<VaccinationRecordDto> GecmisAsilar { get; set; } = [];
    public List<VaccinationRecordDto> YaklasanAsilar { get; set; } = [];
}

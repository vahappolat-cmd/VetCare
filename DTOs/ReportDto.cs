namespace VetCareSystem.DTOs;

public class DashboardReportDto
{
    public int ToplamKlinikSayisi { get; set; }
    public int ToplamVeterinerSayisi { get; set; }
    public int ToplamHastaSayisi { get; set; }
    public int ToplamRandevuSayisi { get; set; }
    public int BekleyenRandevuSayisi { get; set; }
    public int BugunkuRandevuSayisi { get; set; }
    public int YaklasanAsiSayisi { get; set; }
    public decimal ToplamTamamlananGelir { get; set; }
    public List<VetWorkloadDto> HekimYogunluklari { get; set; } = [];
    public List<ServiceRevenueDto> HizmetDagilimlari { get; set; } = [];
}

public class VetWorkloadDto
{
    public int VeterinarianId { get; set; }
    public string HekimAd { get; set; } = string.Empty;
    public int ToplamRandevu { get; set; }
    public int TamamlananRandevu { get; set; }
}

public class ServiceRevenueDto
{
    public int ServiceItemId { get; set; }
    public string HizmetAd { get; set; } = string.Empty;
    public int Adet { get; set; }
    public int TamamlananAdet { get; set; }
    public decimal ToplamGelir { get; set; }
    public int ToplamRandevuSayisi => Adet;
    public int TamamlananRandevuSayisi => TamamlananAdet;
    public decimal ToplamCiro => ToplamGelir;
}

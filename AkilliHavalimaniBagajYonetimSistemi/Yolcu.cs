namespace AkilliHavalimaniBagajYonetimSistemi;

public class Yolcu
{
    public string? YolcuNumarasi { get; set; }
    public string? YolcuAd { get; set; }
    public string? YolcuSoyad { get; set; }
    public string? PasaportNumarası { get; set; }
    public string? UcusNumarasi { get; set; }
    public List<Bagaj>? Bagaj { get; set; }
}

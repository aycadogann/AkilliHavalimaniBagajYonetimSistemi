namespace AkilliHavalimaniBagajYonetimSistemi;

public class Yolcu
{
    public Yolcu(string? yolcuNumarasi, string? yolcuAd, string? yolcuSoyad, string? pasaportNumarasi, string? ucusNumarasi)
    {
        YolcuNumarasi = yolcuNumarasi;
        YolcuAd = yolcuAd;
        YolcuSoyad = yolcuSoyad;
        PasaportNumarasi = pasaportNumarasi;
        UcusNumarasi = ucusNumarasi;
    }

    public string? YolcuNumarasi { get; set; }
    public string? YolcuAd { get; set; }
    public string? YolcuSoyad { get; set; }
    public string? PasaportNumarasi { get; set; }
    public string? UcusNumarasi { get; set; }
    public List<Bagaj>? Bagaj { get; set; }


    public void YolcuBilgileriGoster()
    {
        Console.WriteLine(new string('=', 30));
        Console.WriteLine("Yolcu Bilgileri");
        Console.WriteLine(new string('=', 30));
        Console.WriteLine($"Yolcu Adı Soyadı: {YolcuAd} {YolcuSoyad}\nYolcu Numarası: {YolcuNumarasi}\nPasaport Numarası:{PasaportNumarasi}");
    }

}

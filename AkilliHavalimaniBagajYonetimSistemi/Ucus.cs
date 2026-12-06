namespace AkilliHavalimaniBagajYonetimSistemi;

public class Ucus
{
    public Ucus(string? ucusNo, string? kalkisNoktasi, string? varisNoktasi, int maxBagajAgirligi)
    {
        UcusNo = ucusNo;
        KalkisNoktasi = kalkisNoktasi;
        VarisNoktasi = varisNoktasi;
        MaxBagajAgirligi = maxBagajAgirligi;
    }

    public string? UcusNo { get; set; }
    public string? KalkisNoktasi { get; set; }
    public string? VarisNoktasi { get; set; }
    public int MaxBagajAgirligi { get; set; }
     public int MevcutBagajAgirligi { get; set; }
    public bool UcusDurumu { get; set; }

    //Uçağın maksimum ağırlık kapasitesi aşılırsa yeni bagaj yüklenememelidir.

    public void UcusBilgisiGoruntule()
    {
        Console.WriteLine("\n=== Uçuş Bilgileri ===");
        Console.WriteLine($"Uçuş Numarası: {UcusNo}" +
            $"\nKalkış Noktası: {KalkisNoktasi}" +
            $"\nVarış Noktası: {VarisNoktasi}" +
            $"\nMksimum Bagaj Ağırlığı: {MaxBagajAgirligi}" +
            $"\nMevcut Bagaj Ağırlığı: {MevcutBagajAgirligi}" +
            $"\nUçuş Durumu: {(UcusDurumu == true ? "Uçak pistte" : "Uçak henüz piste inmedi")}");
    }


}

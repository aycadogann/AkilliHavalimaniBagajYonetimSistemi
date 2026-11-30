namespace AkilliHavalimaniBagajYonetimSistemi;
public abstract class Bagaj
{
    private int bagajAgirligi;
    public readonly string? BagajTakipNo;
    public string? YolcuAdi { get; set; }
    public string? YolcuSoyadi { get; set; }
    public string? UcusNo { get; set; }
    public string? VarisNoktasi { get; set; }
    public bool BagajDurumu { get; set; }
    public string? Konum { get; set; }
    public int BagajAgirligi
    {
        get => bagajAgirligi;

        set
        {
            if (value <= 0)
                throw new Exception("Bagaj Ağırlığı 0 veya negatif olamaz!");

            bagajAgirligi = value;
        }
    }

    public abstract int UcretHesapla();
    public abstract bool GuvenlikKontrolü();

    public void BilgileriGoster()
    {
        Console.WriteLine("=== Bagaj Bilgileri ===");
        Console.WriteLine($"Bagaj Takip Numarası: {BagajTakipNo}" +
            $"\nYolcu Adı Soyadı: {YolcuAdi} {YolcuSoyadi}" +
            $"\nBagaj Ağırlığı: {BagajAgirligi}" +
            $"\nUçuş Numarası: {UcusNo}" +
            $"\nVarış Noktası: {VarisNoktasi}" +
            $"\nBagaj Durumu: {(BagajDurumu==true ? "Teslim Edildi" : "Teslim Edilmedi")}" +
            $"\nKonum: {Konum}");
    }

    public void DurumGuncelle()
    {

    }

    public void KonumGuncelle()
    {

    }
}

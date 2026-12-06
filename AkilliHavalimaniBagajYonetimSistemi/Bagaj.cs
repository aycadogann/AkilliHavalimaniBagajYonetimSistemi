namespace AkilliHavalimaniBagajYonetimSistemi;
public abstract class Bagaj
{
    private int bagajAgirligi;
    public readonly string? BagajTakipNo;
    public static int sayac=1000;

    //Takip numaralarının üretilmesinde static sayaç kullan.
    protected Bagaj(string? yolcuNumarasi, string? ucusNo)
    {
        sayac++;
        BagajTakipNo = "TJK-"+sayac.ToString();
        YolcuNumarasi = yolcuNumarasi;
        UcusNo = ucusNo;
    }

    public string? YolcuAdi { get; set; }
    public string? YolcuSoyadi { get; set; }
    public string? YolcuNumarasi { get; set; }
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

    public abstract int UcretHesapla(int bagajAgirligi);
    public abstract bool GuvenlikKontrolü();

    public void BagajBilgileriGoster()
    {
        Console.WriteLine("\n=== Bagaj Bilgileri ===");
        Console.WriteLine($"Bagaj Takip Numarası: {BagajTakipNo}" +
            $"\nYolcu Numarası: {YolcuNumarasi}" +
            $"\nYolcu Adı Soyadı: {YolcuAdi} {YolcuSoyadi}" +
            $"\nBagaj Ağırlığı: {BagajAgirligi}" +
            $"\nUçuş Numarası: {UcusNo}" +
            $"\nVarış Noktası: {VarisNoktasi}" +
            $"\nBagaj Durumu: {(BagajDurumu==true ? "Teslim Edildi" : "Teslim Edilmedi")}");
    }
}

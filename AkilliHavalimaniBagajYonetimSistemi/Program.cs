using AkilliHavalimaniBagajYonetimSistemi;
using System.Security.Cryptography.X509Certificates;
using System.Text;

string secim;
List<Yolcu> kayitliYolcular = new List<Yolcu>();
Dictionary<string, Ucus> ucuslar = new Dictionary<string, Ucus>();
List<Bagaj> bagajlar = new List<Bagaj>();
Dictionary<string, Bagaj> bagajSorgula = new Dictionary<string, Bagaj>();

Yolcu yolcu1 = new Yolcu("12345", "Ayça", "Doğan", "123", "B12"); ;
kayitliYolcular.Add(yolcu1);

Ucus ucus1 = new Ucus("A01", "Adana", "Erzurum", 250);
ucuslar.Add(ucus1?.UcusNo, ucus1);



Console.WriteLine(new string('=', 45));
Console.WriteLine("     HAVALİMANI BAGAJ YÖNETİM SİSTEMİ");
Console.WriteLine(new string('=', 45));
do
{
    Console.WriteLine("\n1. Yolcu kaydet");
    Console.WriteLine("2. Uçuş oluştur");
    Console.WriteLine("3. Bagaj kaydet");
    Console.WriteLine("4. Güvenlik kontrolü yap");
    Console.WriteLine("5. Güvenlik kuyruğunu görüntüle");
    Console.WriteLine("6. Uçağa bagaj yükle");
    Console.WriteLine("7. Son bagaj yüklemesini geri al");
    Console.WriteLine("8. Bagaj transfer et");
    Console.WriteLine("9. Bagaj teslim et");
    Console.WriteLine("10. Kayıp bagaj bildir");
    Console.WriteLine("11. Kayıp bagajları listele");
    Console.WriteLine("12. Bagaj sorgula");
    Console.WriteLine("13. Yolcu bilgilerini görüntüle");
    Console.WriteLine("14. Uçuş bilgilerini görüntüle");
    Console.WriteLine("15. Tüm bagajları listele");
    Console.WriteLine("16. İstatistik ve raporlar");
    Console.WriteLine("0. Çıkış");
    Console.Write("\nSeçiminiz: ");
    secim = Console.ReadLine() ?? "0";

    switch (secim)
    {
        case "1":
            {
                Console.WriteLine("Yolcu adını giriniz:");
                string ad = Console.ReadLine() ?? "";
                Console.WriteLine("Yolcu soyadını giriniz: ");
                string soyad = Console.ReadLine() ?? "";
                Console.WriteLine("Yolcu numarası giriniz: ");
                string yolcuNo = Console.ReadLine() ?? "";
                Console.WriteLine("Pasaport numarası giriniz: ");
                string pasaportNo = Console.ReadLine() ?? "";
                Console.WriteLine("Uçuş numarası giriniz: ");
                string ucusNo = Console.ReadLine() ?? "";
                Yolcu yolcu = new Yolcu(yolcuNo, ad, soyad, pasaportNo, ucusNo);
                var sonuc = YolcuEkle(yolcu);
                if (sonuc)
                {
                    Console.WriteLine("Yolcu ekleme başarılı");
                    yolcu.YolcuBilgileriGoster();
                }
            }
            break;
        case "2":
            {
                Console.Write("Uçuş numarası giriniz: ");
                string ucusNo = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Kalkış noktası giriniz: ");
                string kalkisNoktasi = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Varış noktası giriniz: ");
                string varisNoktasi = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Maksimum bagaj ağırlığı giriniz: ");
                if (!int.TryParse(Console.ReadLine(), out int maxDeger))
                {
                    Console.WriteLine("Geçersiz bagaj ağırlığı");
                    break;
                    //Devam etmek ister misiniz diye sor???
                }
                Ucus ucus = new Ucus(ucusNo, kalkisNoktasi, varisNoktasi, maxDeger)
                {
                    MevcutBagajAgirligi = 0
                };
                UcusEkle(ucus);
            }
            break;
        case "3":
            {
                Console.Write("Yolcu adını giriniz:");
                string ad = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Yolcu soyadını giriniz:");
                string soyad = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Yolcu numarasını giriniz:");
                string yolcuNo = Console.ReadLine() ?? "";
                Console.Write("Uçuş Numarasını giriniz:");
                string ucusNo = (Console.ReadLine()?.Trim()) ?? "";
                Console.Write("Varış yerini giriniz:");
                string varisNoktasi = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Bagaj Ağırlığını giriniz:");
                if(!int.TryParse(Console.ReadLine(), out int yeniAgirlik))
                {
                    Console.WriteLine("Geçersiz bagaj ağırlığı");
                    break;
                }
                Console.Write("Bagaj türünü giriniz (1-Standart Bagaj 2-Kabin Bagajı 3-Özel Bagajı): ");
                string tur = Console.ReadLine() ?? "";

                Bagaj bagaj;
                if (tur == "1")
                {
                    bagaj = new StandartBagaj(yolcuNo, ucusNo)
                    {
                        BagajAgirligi = yeniAgirlik,
                        YolcuAdi = ad,
                        YolcuSoyadi = soyad,
                        YolcuNumarasi = yolcuNo,
                        UcusNo = ucusNo,
                        VarisNoktasi = varisNoktasi
                    };
                    bagaj.UcretHesapla(bagaj.BagajAgirligi);
                }
                else if (tur == "2")
                {
                    bagaj = new KabinBagaji(yolcuNo, ucusNo)
                    {
                        BagajAgirligi = yeniAgirlik,
                        YolcuAdi = ad,
                        YolcuSoyadi = soyad,
                        YolcuNumarasi = yolcuNo,
                        UcusNo = ucusNo,
                        VarisNoktasi = varisNoktasi
                    };
                    bagaj.UcretHesapla(bagaj.BagajAgirligi);
                }
                else if (tur == "3")
                {
                    bagaj = new OzelBagaj(yolcuNo,ucusNo)
                    {
                        BagajAgirligi = yeniAgirlik,
                        YolcuAdi = ad,
                        YolcuSoyadi = soyad,
                        YolcuNumarasi = yolcuNo,
                        UcusNo = ucusNo,
                        VarisNoktasi = varisNoktasi
                    };
                    bagaj.UcretHesapla(bagaj.BagajAgirligi);
                }
                else { Console.WriteLine("Geçersiz tür!"); break; }
                BagajEkle(bagaj); // Burada yolcu olsa da ekliyor kontrol et
                bagaj.BagajBilgileriGoster();
            }
            break;
        case "4":
            break;
        case "5":
            break;
        case "6":
            break;
        case "7":
            break;
        case "8":
            break;
        case "9":
            break;
        case "10":
            break;
        case "11":
            break;
        case "12":
            {
                Console.Write("Sorgulamak istediğiniz bagajın takip numarasını giriniz: ");
                string bagajTakipNo = Console.ReadLine().Trim().ToUpper() ?? "";
                Bagaj? bagaj=null;
                foreach (var item in bagajlar)
                {
                    if (item.BagajTakipNo == bagajTakipNo)
                        bagaj = item;
                }
                var sonuc = BagajSorgula(bagaj);
                if (sonuc)
                {
                    bagaj.BagajBilgileriGoster();
                    break;
                }
            }
            break;
        case "13":
            break;
        case "14":
            break;
        case "15":
            break;
        case "16":
            Console.WriteLine(Rapor());
            break;
        default:
            Console.WriteLine("Geçersiz seçim!");
            break;
    }
}
while (secim != "0");

bool BagajSorgula(Bagaj bagaj)
{
    if (!bagajSorgula.ContainsKey(bagaj.BagajTakipNo))
    {
        Console.WriteLine($"{bagaj.BagajTakipNo} numaralı bagaj bulunamadı!");
        return false;
    }
    return true;
}
bool BagajEkle(Bagaj bagaj)  //Bagajı güvenlik kontrolü kuyruğuna ekle
{
    if (bagaj == null)
    {
        Console.WriteLine("Lütfen bagaj bilgilerini giriniz!");
        return false;
    }
    if (!ucuslar.ContainsKey(bagaj.UcusNo))
    {
        Console.WriteLine("Uçus bilgilerini kontrol ediniz");
        return false;
    }
    if (!YolcuKontrol(bagaj.YolcuNumarasi))
    {
        Console.WriteLine("Yolcu numarası daha önce eklenmiş!");
        return false;
    }
    bagaj.BagajDurumu = false;
    bagajlar.Add(bagaj);
    Console.WriteLine("Bagaj eklendi");
    return true;
}

void UcusEkle(Ucus ucus)
{
    if (!ucuslar.ContainsKey(ucus.UcusNo))
    {
        ucuslar.Add(ucus.UcusNo, ucus);
        Console.WriteLine($"Uçuş başarıyla eklendi");
    }
    else
    {
        Console.WriteLine($"{ucus.UcusNo} numaralı uçuş zaten ekli!");
    }
}

string Rapor()
{
    StringBuilder sb = new StringBuilder();
    sb.AppendLine("Toplam kayıtlı yolcu sayısı: ");
    sb.AppendLine("Toplam kayıtlı bagaj sayısı: ");
    sb.AppendLine("Toplam bagaj ağırlığı: ");
    sb.AppendLine("Toplam bagaj geliri: ");
    sb.AppendLine("En ağır bagaj: ");
    sb.AppendLine("Ortalama bagaj ağırlığı: ");
    sb.AppendLine("Uçuş bazında kapasite kullanımı: ");
    sb.AppendLine("Kayıp bagaj sayısı: ");
    sb.AppendLine("Teslim edilen bagaj sayısı: ");
    sb.AppendLine("Güvenlik kontrolü bekleyen bagaj sayısı: ");
    sb.AppendLine("Bagaj türlerine gör dağılım: ");
    sb.AppendLine("En fazla bagaj sayısı: ");

    string rapor = sb.ToString();
    return rapor;
}
bool YolcuEkle(Yolcu yolcu)
{
    if (yolcu == null)
    {
        Console.WriteLine("Lütfen yolcu bilgilerini giriniz!");
        return false;
    }
    if (!YolcuKontrol(yolcu.YolcuNumarasi))
    {
        Console.WriteLine("Bu yolcu daha önce eklenmiş");
        return false;
    }
    return true;
}
bool YolcuKontrol(string yolcuNo)
{
    if (yolcuNo != null)
    {
        foreach (var item in kayitliYolcular)
        {
            if (item.YolcuNumarasi == yolcuNo)
                return false; //listede yolcu no var
        }
    }
    return true; // listede yolcu no yok
}
using System.Text;

string secim;

Console.WriteLine(new string('=',45));
Console.WriteLine("     HAVALİMANI BAGAJ YÖNETİM SİSTEMİ");
Console.WriteLine(new string('=',45));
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
    secim= Console.ReadLine() ?? "0";

    switch (secim)
    {
        case "1":
            break;
        case "2":
            break;
        case "3":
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
while (secim!="0");

string Rapor()
{
    StringBuilder sb=new StringBuilder();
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
    
    string rapor=sb.ToString();
    return rapor;
}

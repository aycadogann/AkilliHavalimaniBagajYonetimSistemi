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


}
while (secim!="0");

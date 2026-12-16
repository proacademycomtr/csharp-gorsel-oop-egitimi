using Egitim.Ortak;

namespace Bolum05.Ornekler;

/// <summary>
/// FOR DÖNGÜSÜ
/// ===========
/// for (başlangıç; koşul; artış)
///   başlangıç : sayaç ilk değeri (bir kez çalışır)
///   koşul     : her turdan ÖNCE kontrol edilir; false ise döngü biter
///   artış      : her turdan SONRA çalışır
///
/// Kaç kez döneceğini biliyorsanız for kullanın.
/// </summary>
internal static class Ornek01_ForDongusu
{
    public static void Calistir()
    {
        Konsol.Baslik("for döngüsü");

        // 1) 1'den 5'e say
        Console.Write("Sayma: ");
        for (int i = 1; i <= 5; i++)
        {
            Console.Write(i + " ");
        }
        Console.WriteLine();

        // 2) 1'den n'e kadar toplam
        int n = Konsol.SayiOku("n", 10, 1, 10000);
        int toplam = 0;
        for (int i = 1; i <= n; i++)
        {
            toplam += i;            // toplam = toplam + i
        }
        Console.WriteLine($"1..{n} toplamı = {toplam}");

        // 3) Geri sayım
        Console.Write("Geri sayım: ");
        for (int i = 5; i >= 1; i--)
        {
            Console.Write(i + " ");
        }
        Console.WriteLine("Başla!");

        // 4) Adım kullanımı (2'şer)
        Console.Write("Çift sayılar: ");
        for (int i = 0; i <= 10; i += 2)
        {
            Console.Write(i + " ");
        }
        Console.WriteLine();

        // 5) 1'den n'e kadar ortalama (adet sıfır olabilir! kontrol edin)
        if (n > 0)
            Console.WriteLine($"{(double)toplam / n:0.0} ortalama");

        Console.WriteLine();
        Konsol.Uyari("Sık hata: i <= n yerine i < n yazmak → bir eksik döner. Sınırları kağıda yazın.");
        Konsol.Bilgi("Kısayol: 1..n toplamı için formül n*(n+1)/2. Döngü sonucuyla karşılaştırın!");
    }
}

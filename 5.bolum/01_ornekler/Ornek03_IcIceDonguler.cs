using Egitim.Ortak;

namespace Bolum05.Ornekler;

/// <summary>
/// İÇ İÇE DÖNGÜLER
/// ===============
/// Dış döngü satırları, iç döngü sütunları gezer.
/// Tablo, çarpım tablosu, desen çizimi, matris işlemleri bu mantıkla yapılır.
/// Karmaşıklık: n × m tur → dikkatli kullanın.
/// </summary>
internal static class Ornek03_IcIceDonguler
{
    public static void Calistir()
    {
        Konsol.Baslik("İç içe döngüler");

        // 1) Çarpım tablosu (1-5)
        Console.WriteLine("  Çarpım tablosu (1-5):");
        Console.Write("     ");
        for (int j = 1; j <= 5; j++) Console.Write($"{j,4}");
        Console.WriteLine();

        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"{i,3}: ");
            for (int j = 1; j <= 5; j++)
            {
                Console.Write($"{i * j,4}");
            }
            Console.WriteLine();   // satır sonu dış döngüde
        }

        // 2) Yıldız üçgeni (dış döngü satır, iç döngü yıldız sayısı)
        int satir = Konsol.SayiOku("Üçgen kaç satır olsun", 5, 1, 20);
        Console.WriteLine();
        for (int i = 1; i <= satir; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }

        // 3) Ters piramit (boşluk + yıldız)
        Console.WriteLine();
        for (int i = satir; i >= 1; i--)
        {
            for (int bosluk = 1; bosluk <= satir - i; bosluk++) Console.Write(" ");
            for (int yildiz = 1; yildiz <= 2 * i - 1; yildiz++) Console.Write("*");
            Console.WriteLine();
        }

        Console.WriteLine();
        Konsol.Bilgi("Kural: satır = dış döngü, sütun = iç döngü. Satır sonu (WriteLine) dış döngüde olmalı.");
        Konsol.Uyari("Sık hata: iç döngüde WriteLine kullanmak → her yıldız alt satıra iner.");
    }
}

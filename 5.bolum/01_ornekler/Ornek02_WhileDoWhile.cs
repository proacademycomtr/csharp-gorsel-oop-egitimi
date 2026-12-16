using Egitim.Ortak;

namespace Bolum05.Ornekler;

/// <summary>
/// WHILE ve DO-WHILE
/// =================
/// while   : koşul ÖNCE kontrol edilir. Koşul baştan false ise hiç çalışmaz.
/// do-while: gövde ÖNCE çalışır, koşul SONRA kontrol edilir. En az BİR kez çalışır.
///           Menü / "tekrar oyna?" gibi durumlar için idealdir.
///
/// EN ÖNEMLİ KURAL: döngü içinde koşulu değiştiren bir şey olmalı, yoksa sonsuz döngü.
/// </summary>
internal static class Ornek02_WhileDoWhile
{
    public static void Calistir()
    {
        Konsol.Baslik("while ve do-while");

        // while: 100'den 1'e inene kadar 2'ye böl
        int sayi = 100;
        int adim = 0;
        while (sayi > 1)
        {
            sayi = sayi / 2;      // ← koşulu değiştiren satır (yoksa sonsuz döngü!)
            adim++;
            Console.WriteLine($"  adım {adim}: {sayi}");
        }
        Console.WriteLine($"1'e inmek için {adim} adım gerekti.");

        // while ile 0 girene kadar sayı topla
        int toplam = 0;
        int girilen;
        Console.WriteLine();
        Console.WriteLine("Sayı girin (0 = bitir):");
        while (true)
        {
            girilen = Konsol.SayiOku("Sayı", 5);
            if (girilen == 0) break;    // break: döngüden çık
            toplam += girilen;
        }
        Console.WriteLine($"Toplam: {toplam}");

        // do-while: en az bir kez çalışır → "tekrar oyna?" için ideal
        Console.WriteLine();
        int tur = 0;
        bool tekrar;
        do
        {
            tur++;
            Console.WriteLine($"  {tur}. tur oynandı.");
            tekrar = Konsol.EvetMi("Tekrar oynansın mı?");
        } while (tekrar);

        Console.WriteLine($"Toplam {tur} tur oynandı.");

        Console.WriteLine();
        Konsol.Uyari("Sık hata: while içinde sayacı artırmayı unutmak → program donar.");
        Konsol.Bilgi("Fark: while koşulu baştan false ise 0 kez, do-while her zaman en az 1 kez çalışır.");
    }
}

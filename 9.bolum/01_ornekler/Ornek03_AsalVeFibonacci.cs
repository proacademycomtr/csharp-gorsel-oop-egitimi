using Egitim.Ortak;

namespace Bolum09.Ornekler;

/// <summary>
/// ASAL SAYILAR VE FIBONACCI
/// =========================
/// Eratosthenes kalburu: 2'den başla, her asalın katlarını "asal değil" işaretle.
/// Fibonacci: her terim önceki iki terimin toplamı. Dizi ile üretmek özyinelemeden çok hızlıdır.
/// </summary>
internal static class Ornek03_AsalVeFibonacci
{
    public static void Calistir()
    {
        Konsol.Baslik("Asal sayılar ve fibonacci");

        // 1) Kalbur ile 2..n asalları
        int n = Konsol.SayiOku("2'den kaça kadar asal sayılar", 50, 2, 10000);
        bool[] asalMi = new bool[n + 1];
        for (int i = 2; i <= n; i++) asalMi[i] = true;

        for (int i = 2; i * i <= n; i++)
        {
            if (!asalMi[i]) continue;
            for (int kat = i * i; kat <= n; kat += i)
                asalMi[kat] = false;
        }

        int adet = 0;
        Console.Write("Asallar: ");
        for (int i = 2; i <= n; i++)
        {
            if (asalMi[i]) { Console.Write(i + " "); adet++; }
        }
        Console.WriteLine();
        Console.WriteLine($"2..{n} arasında {adet} asal var.");

        // 2) Fibonacci dizisi (dizi ile)
        int terim = Konsol.SayiOku("Fibonacci terim sayısı", 15, 1, 90);
        long[] fib = new long[terim];

        if (terim > 0) fib[0] = 0;
        if (terim > 1) fib[1] = 1;

        for (int i = 2; i < terim; i++)
            fib[i] = fib[i - 1] + fib[i - 2];

        Console.WriteLine($"Fibonacci: {string.Join(", ", fib)}");

        Console.WriteLine();
        Konsol.Bilgi("Dizi ile fibonacci O(n); özyinelemeli sürüm O(2^n) — 40. terimde bile fark hissedilir.");
        Konsol.Uyari("Sık hata: kalburda katlara i*i'den başlamamak → gereksiz işlem (doğru sonuç, fazla tur).");
    }
}

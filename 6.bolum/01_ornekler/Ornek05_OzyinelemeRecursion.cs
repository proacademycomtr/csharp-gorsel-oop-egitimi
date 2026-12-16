using Egitim.Ortak;

namespace Bolum06.Ornekler;

/// <summary>
/// ÖZYİNELEME (RECURSION)
/// ======================
/// Bir metodun kendini çağırması. İki şart vardır:
///   1) DURMA KOŞULU (base case) → yoksa sonsuz döngü / StackOverflow
///   2) Her çağrıda problemi KÜÇÜLTMEK (n → n-1)
///
/// Özyineleme her zaman en kısa çözüm değildir; okunurluk sağlıyorsa kullanın.
/// Fibonacci örneğinde aynı değer defalarca hesaplanır → çok yavaş.
/// </summary>
internal static class Ornek05_OzyinelemeRecursion
{
    public static void Calistir()
    {
        Konsol.Baslik("Özyineleme");

        int n = Konsol.SayiOku("Faktöriyel için n (0-20)", 5, 0, 20);

        long dongulu = FaktoriyelDongu(n);
        long ozyinelemeli = Faktoriyel(n);

        Console.WriteLine($"döngü ile     : {n}! = {dongulu}");
        Console.WriteLine($"özyineleme ile: {n}! = {ozyinelemeli}");

        int terim = Konsol.SayiOku("Fibonacci terim sayısı (0-35)", 10, 0, 35);
        Console.Write("fibonacci: ");
        for (int i = 0; i < terim; i++)
            Console.Write(Fibonacci(i) + " ");
        Console.WriteLine();

        Console.WriteLine();
        Konsol.Bilgi("Durma koşulu: Faktoriyel(0) = 1. Bu satır olmasa metot sonsuza kadar kendini çağırır.");
        Konsol.Uyari("Fibonacci'de n=35 bile milyonlarca çağrı yapar; verimli sürüm Bölüm 9'da (dizi/iterasyon).");
    }

    private static long Faktoriyel(int n)
    {
        if (n <= 1) return 1;          // DURMA KOŞULU
        return n * Faktoriyel(n - 1);  // problemi küçült
    }

    private static long FaktoriyelDongu(int n)
    {
        long sonuc = 1;
        for (int i = 2; i <= n; i++) sonuc *= i;
        return sonuc;
    }

    private static int Fibonacci(int n)
    {
        if (n <= 1) return n;          // 0, 1
        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }
}

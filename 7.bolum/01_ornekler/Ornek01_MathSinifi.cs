using Egitim.Ortak;

namespace Bolum07.Ornekler;

/// <summary>
/// MATH SINIFI
/// ===========
/// System.Math: statik metotlar topluluğu. Nesne üretmeden Math.X() diye çağırırız.
/// En çok karıştırılan konu YUVARLAMA'dır: Round, Floor ve (int) farklı iş yapar.
/// </summary>
internal static class Ornek01_MathSinifi
{
    public static void Calistir()
    {
        Konsol.Baslik("Math sınıfı");

        Console.WriteLine($"Abs(-5)      = {Math.Abs(-5)}");
        Console.WriteLine($"Sqrt(81)     = {Math.Sqrt(81)}");
        Console.WriteLine($"Pow(2, 10)   = {Math.Pow(2, 10)}");
        Console.WriteLine($"Min(3,7)     = {Math.Min(3, 7)}, Max(3,7) = {Math.Max(3, 7)}");
        Console.WriteLine($"PI           = {Math.PI:0.0000}");

        double sayi = Konsol.OndalikOku("Bir ondalıklı sayı", 2.5);

        // ÜÇ FARKLI DAVRANIŞ — aynı sayı üzerinde:
        Console.WriteLine();
        Console.WriteLine($"(int){sayi}      = {(int)sayi}      ← ondalık kısmı ATAR");
        Console.WriteLine($"Floor({sayi})    = {Math.Floor(sayi)}    ← aşağı yuvarlar");
        Console.WriteLine($"Ceiling({sayi})  = {Math.Ceiling(sayi)}  ← yukarı yuvarlar");
        Console.WriteLine($"Round({sayi})    = {Math.Round(sayi)}    ← en yakına");

        // Banker's rounding: .5 tam ortadaysa ÇİFT sayıya yuvarlanır.
        Console.WriteLine();
        Console.WriteLine($"Math.Round(2.5) = {Math.Round(2.5)}  ← 3 değil 2!");
        Console.WriteLine($"Math.Round(3.5) = {Math.Round(3.5)}");
        Console.WriteLine($"AwayFromZero   = {Math.Round(2.5, MidpointRounding.AwayFromZero)}");

        // Basamak sınırlama
        Console.WriteLine($"2 basamak: {Math.Round(sayi, 2)}");

        Console.WriteLine();
        Konsol.Bilgi("Para/not hesabında: Math.Round(x, 2, MidpointRounding.AwayFromZero).");
        Konsol.Uyari("Sık hata: (int) dönüşümünü yuvarlama sanmak. (int)2.9 → 2, Math.Round(2.9) → 3.");
    }
}

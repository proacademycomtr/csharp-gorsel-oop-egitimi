using Egitim.Ortak;

namespace Bolum13.Ornekler;

/// <summary>
/// TRY / CATCH
/// ===========
/// try    : riskli kod
/// catch  : hatayı yakala ve anlamlı şekilde ele al
/// finally: (bir sonraki örnekte) her durumda çalışacak temizlik
///
/// Kural: catch bloğunda kullanıcıya NE olduğunu ve NE yapabileceğini söyleyin.
/// </summary>
internal static class Ornek01_TryCatch
{
    public static void Calistir()
    {
        Konsol.Baslik("try / catch");

        // 1) Sayı çevirme: en sık karşılaşılan hata
        Console.WriteLine("Sayı çevirme denemeleri:");
        Deneme("42");
        Deneme("3,14");
        Deneme("abc");
        Deneme("");
        Deneme("99999999999999999999");   // int sınırını aşar

        // 2) Bölme
        Console.WriteLine();
        BolmeDene(10, 2);
        BolmeDene(10, 0);

        // 3) Hata olmadan önce/sonra kod çalışır mı?
        Console.WriteLine();
        try
        {
            Console.WriteLine("try başladı");
            int x = int.Parse("abc");
            Console.WriteLine("bu satır çalışmaz");
        }
        catch (FormatException)
        {
            Console.WriteLine("catch çalıştı → akış buradan devam eder");
        }
        Console.WriteLine("try/catch bitti, program devam ediyor.");

        Console.WriteLine();
        Konsol.Bilgi("Hata olunca try içindeki KALAN satırlar atlanır; akış catch'ten devam eder.");
        Konsol.Uyari("Sık hata: catch içinde hiçbir şey yapmamak (boş catch) → hata sessizce kaybolur.");
        Konsol.Bilgi("Kullanıcı girdisi için istisna yerine int.TryParse daha uygundur (bkz. Örnek 05).");
    }

    private static void Deneme(string metin)
    {
        try
        {
            int sayi = int.Parse(metin);
            Console.WriteLine($"  \"{metin}\" → {sayi}");
        }
        catch (FormatException)
        {
            Console.WriteLine($"  \"{metin}\" → sayı değil (FormatException)");
        }
        catch (OverflowException)
        {
            Console.WriteLine($"  \"{metin}\" → int sınırını aşıyor (OverflowException)");
        }
    }

    private static void BolmeDene(int a, int b)
    {
        try
        {
            Console.WriteLine($"  {a} / {b} = {a / b}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"  {a} / {b} → {ex.Message}");
        }
    }
}

using Egitim.Ortak;

namespace Bolum13.Ornekler;

/// <summary>
/// ÇOKLU CATCH, FİLTRE ve RETHROW
/// ==============================
/// catch blokları YUKARIDAN AŞAĞIYA denenir → özel tür önce, genel tür sonra.
/// when (...): sadece koşul sağlanırsa yakala (tür aynı olsa bile ayırt eder).
/// throw;     : hatayı olduğu gibi yukarıya iletir, stack trace korunur.
/// throw ex;  : stack trace'i SIFIRLAR → hata ayıklamayı zorlaştırır.
/// </summary>
internal static class Ornek02_CokluCatchVeFiltre
{
    public static void Calistir()
    {
        Konsol.Baslik("Çoklu catch ve filtre");

        // 1) Sıra önemli: özel tür önce yazılmalı
        Console.WriteLine("1) Sıra denemesi:");
        SiraliDene("abc");
        SiraliDene(null);

        // 2) when filtresi: aynı tür, farklı durum
        Console.WriteLine();
        Console.WriteLine("2) when filtresi:");
        FiltreDene(500);
        FiltreDene(-10);

        // 3) İç içe çağrıda rethrow: hata nerede oluştu?
        Console.WriteLine();
        Console.WriteLine("3) Rethrow:");
        try
        {
            UstKatman();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  yakalandı: {ex.Message}");
            Console.WriteLine($"  stack'in ilk satırı: {ex.StackTrace?.Split('\n')[0].Trim()}");
        }

        Console.WriteLine();
        Konsol.Bilgi("catch sırası: en özel türden en genele. Yanlış sırada derleyici hata verir (CS0160).");
        Konsol.Uyari("Sık hata: 'catch (Exception)' bloğunu en üste koymak → diğer catch'ler ölü kod olur.");
        Konsol.Bilgi("throw; yazınca hata 'ben burada ele alamıyorum' der gibi yukarı çıkar; iz kaybolmaz.");
    }

    private static void SiraliDene(string metin)
    {
        try
        {
            int sayi = int.Parse(metin);
            Console.WriteLine($"  \"{metin}\" → {sayi}");
        }
        catch (ArgumentNullException)
        {
            Console.WriteLine($"  null giriş (ArgumentNullException)");
        }
        catch (FormatException)
        {
            Console.WriteLine($"  \"{metin}\" sayı değil (FormatException)");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  beklenmeyen: {ex.GetType().Name}");
        }
    }

    private static void FiltreDene(int tutar)
    {
        try
        {
            if (tutar < 0) throw new ArgumentException("Tutar negatif olamaz.");
            if (tutar > 1000) throw new InvalidOperationException("Günlük limit aşıldı.");
            Console.WriteLine($"  {tutar} TL kabul edildi.");
        }
        catch (ArgumentException ex) when (tutar < 0)
        {
            Console.WriteLine($"  iş kuralı: {ex.Message}");
        }
        catch (Exception ex) when (ex is InvalidOperationException)
        {
            Console.WriteLine($"  limit: {ex.Message}");
        }
    }

    private static void UstKatman()
    {
        try
        {
            AltKatman();
        }
        catch (Exception ex)
        {
            // Burada loglarız, sonra kararı üst katmana bırakırız.
            Console.WriteLine($"  [log] AltKatman hata verdi: {ex.Message}");
            throw;   // ← iz korunur
        }
    }

    private static void AltKatman()
    {
        throw new InvalidOperationException("Veritabanı bağlantısı koptu.");
    }
}

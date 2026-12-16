using Egitim.Ortak;

namespace Bolum12.Ornekler;

/// <summary>
/// ENUM (NUMARALANDIRMA)
/// =====================
/// Sadece izin verilen değerlerden birini seçmenizi sağlar.
/// `string gun = "Pazartesi"` yazarsanız "pazartesi", "Pazartesı" gibi hatalar olur.
/// `Gun gun = Gun.Pazartesi` yazarsanız derleyici korur.
///
/// Enum'ların arkasında int vardır; isterseniz başka sayı atayabilirsiniz.
/// </summary>
internal static class Ornek03_EnumTemelleri
{
    public static void Calistir()
    {
        Konsol.Baslik("enum temelleri");

        Gun bugun = Gun.Carsamba;
        Console.WriteLine($"bugun = {bugun}");
        Console.WriteLine($"sayısal değeri: {(int)bugun}");       // Pazartesi=1 olduğu için 3
        Console.WriteLine($"adı: {bugun}");

        // Tüm değerler üzerinde dolaşmak
        Console.WriteLine();
        Console.WriteLine("Haftanın günleri:");
        foreach (Gun g in Enum.GetValues<Gun>())
            Console.WriteLine($"  {(int)g,2} → {g}");

        // Metinden enum'a: güvenli yol TryParse
        Console.WriteLine();
        if (Enum.TryParse("Cuma", ignoreCase: true, out Gun cuma))
            Console.WriteLine($"TryParse('Cuma') → {cuma} ({(int)cuma})");

        if (!Enum.TryParse("Cumartesi", out Gun _))
            Console.WriteLine("TryParse('Cumartesi') → başarısız (enum'da yok)");

        // Sayıdan enum'a: geçersiz sayı hata vermez! (dikkat)
        Gun gecersiz = (Gun)99;
        Console.WriteLine($"(Gun)99 = {gecersiz} → IsDefined: {Enum.IsDefined(gecersiz)}");

        // Tanımlı olup olmadığını kontrol etmek
        Console.WriteLine($"Enum.IsDefined(Gun.Carsamba): {Enum.IsDefined(Gun.Carsamba)}");

        // Hafta sonu kontrolü
        Console.WriteLine($"Carsamba hafta sonu mu? {HaftaSonuMu(bugun)}");
        Console.WriteLine($"Cumartesi hafta sonu mu? {HaftaSonuMu(Gun.Cumartesi)}");

        Console.WriteLine();
        Konsol.Bilgi("enum, 'sihirli sayı/string' yerine okunur ve güvenli kod sağlar.");
        Konsol.Uyari("Sık hata: (Gun)99 gibi cast hata vermez; dışarıdan gelen değeri Enum.IsDefined ile doğrulayın.");
    }

    private static bool HaftaSonuMu(Gun g) => g is Gun.Cumartesi or Gun.Pazar;
}

// 0'dan başlamak isterseniz Pazar = 0 yapılabilir; burada okunurluk için 1'den başladık.
internal enum Gun
{
    Pazartesi = 1,
    Sali,
    Carsamba,
    Persembe,
    Cuma,
    Cumartesi,
    Pazar
}

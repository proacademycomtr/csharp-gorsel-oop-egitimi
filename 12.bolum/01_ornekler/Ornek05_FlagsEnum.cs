using Egitim.Ortak;

namespace Bolum12.Ornekler;

/// <summary>
/// [Flags] ENUM — BİRDEN ÇOK SEÇENEK
/// =================================
/// Normal enum'da tek değer seçilir. [Flags] ile değerler "bit" olarak birleştirilir:
///   Ekstra.Sut | Ekstra.Seker  → tek bir değerde iki bilgi
///
/// Değerler 1, 2, 4, 8, 16... (2'nin kuvvetleri) olmalı; aksi hâlde çakışır.
/// 0 = "hiçbiri" anlamında kullanılır.
/// </summary>
internal static class Ornek05_FlagsEnum
{
    public static void Calistir()
    {
        Konsol.Baslik("[Flags] enum");

        Ekstra istek = Ekstra.Sut | Ekstra.Seker | Ekstra.Karamel;
        Console.WriteLine($"istek = {istek}");
        Console.WriteLine($"sayısal = {(int)istek}  (1 + 2 + 8 = 11)");

        Console.WriteLine($"Süt var mı?     {istek.HasFlag(Ekstra.Sut)}");
        Console.WriteLine($"Buz var mı?     {istek.HasFlag(Ekstra.Buz)}");

        // Ekleme / çıkarma
        istek |= Ekstra.Buz;          // ekle
        Console.WriteLine($"buz eklendi: {istek}");
        istek &= ~Ekstra.Seker;       // çıkar
        Console.WriteLine($"şeker çıkarıldı: {istek}");

        // Tüm seçenekleri listele (bit bit)
        Console.WriteLine();
        Console.WriteLine("Seçilen ekstralar:");
        foreach (Ekstra e in Enum.GetValues<Ekstra>())
            if (e != Ekstra.Yok && istek.HasFlag(e))
                Console.WriteLine($"  • {e}");

        // Metinden birleşik değer okumak
        if (Enum.TryParse("Sut, Buz", out Ekstra okunan))
            Console.WriteLine($"TryParse('Sut, Buz') → {okunan} ({(int)okunan})");

        Console.WriteLine();
        Konsol.Bilgi("Flags, 'izin listesi', 'özellik listesi', 'haftanın günleri seçimi' gibi çoklu seçimlerde idealdir.");
        Konsol.Uyari("Sık hata: 1,2,3,4 değerleri vermek. 3 = 1|2 olduğu için 'Süt+Seker' ile '3' çakışır.");
    }
}

[Flags]
internal enum Ekstra
{
    Yok = 0,
    Sut = 1,
    Seker = 2,
    Buz = 4,
    Karamel = 8
}

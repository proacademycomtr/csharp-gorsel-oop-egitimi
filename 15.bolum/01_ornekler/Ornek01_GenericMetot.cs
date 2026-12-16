using Egitim.Ortak;

namespace Bolum15.Ornekler;

/// <summary>
/// GENERIC METOT
/// =============
/// Aynı algoritmayı her tip için yeniden yazmak yerine tip parametresi kullanırız.
/// T, metot çağrılırken belirlenir; derleyici tip güvenliğini korur.
///
/// Kısıt (constraint): T'nin neler yapabileceğini söyler.
///   where T : IComparable<T>  → CompareTo kullanılabilir
///   where T : class           → referans tipi (null kontrolü)
///   where T : struct          → değer tipi
///   where T : new()           → parametresiz yapıcı var
/// </summary>
internal static class Ornek01_GenericMetot
{
    public static void Calistir()
    {
        Konsol.Baslik("Generic metot");

        // 1) Tip çıkarımı: <int> yazmaya gerek yok
        int a = 3, b = 7;
        Console.WriteLine($"önce: a={a}, b={b}");
        Degistir(ref a, ref b);
        Console.WriteLine($"sonra: a={a}, b={b}");

        string x = "elma", y = "armut";
        Degistir(ref x, ref y);
        Console.WriteLine($"metin: x={x}, y={y}");

        // 2) Kısıtlı generic: karşılaştırma
        Console.WriteLine($"\nEn büyük int    : {EnBuyuk(new[] { 3, 9, 2, 7 })}");
        Console.WriteLine($"En büyük double : {EnBuyuk(new[] { 2.5, 9.1, 3.3 })}");
        Console.WriteLine($"En büyük string : {EnBuyuk(new[] { "Ayşe", "Zeynep", "Mehmet" })}");

        // 3) Generic + LINQ: tip bağımsız özet
        Console.WriteLine($"\nOrtalama: {Ortalama(new[] { 10, 20, 30 }):N2}");
        Console.WriteLine($"Ortalama: {Ortalama(new[] { 1.5, 2.5 }):N2}");
        // Ortalama(new[] { "a", "b" });  // ← derleme hatası: string sayı değil

        // 4) Birden çok tip parametresi
        var cift = Cift("Ayşe", 85);
        Console.WriteLine($"\nCift: {cift.Birinci} → {cift.Ikinci}");

        Console.WriteLine();
        Konsol.Bilgi("Generic metot: tek kod, tüm tipler, derleme zamanında tip güvenliği.");
        Konsol.Uyari("Sık hata: kısıt koymadan T üzerinde CompareTo/Add çağırmak → derleyici izin vermez.");
        Konsol.Bilgi("Kısıtlar gereksiz yere daraltılmamalı: en az yetki, en geniş kullanım.");
    }

    /// <summary>İki değeri yerinde değiştirir.</summary>
    private static void Degistir<T>(ref T birinci, ref T ikinci) => (birinci, ikinci) = (ikinci, birinci);

    /// <summary>Karşılaştırılabilir her koleksiyonun en büyüğü.</summary>
    private static T EnBuyuk<T>(IEnumerable<T> liste) where T : IComparable<T>
    {
        using var it = liste.GetEnumerator();
        if (!it.MoveNext()) throw new ArgumentException("Liste boş olamaz.", nameof(liste));

        T en = it.Current;
        while (it.MoveNext())
            if (it.Current.CompareTo(en) > 0) en = it.Current;
        return en;
    }

    private static double Ortalama<T>(IEnumerable<T> liste) where T : IConvertible
        => liste.Select(x => x.ToDouble(null)).Average();

    /// <summary>İki farklı türü tek kayıtta taşır (küçük yardımcı).</summary>
    private static (T1 Birinci, T2 Ikinci) Cift<T1, T2>(T1 birinci, T2 ikinci) => (birinci, ikinci);
}

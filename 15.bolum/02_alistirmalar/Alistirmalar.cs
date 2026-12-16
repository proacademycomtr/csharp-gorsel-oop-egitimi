using Egitim.Ortak;

namespace Bolum15.Alistirmalar;

internal static class Alistirmalar
{
    /// <summary>GÖREV 1 — Generic metot.
    /// • `Degistir<T>(ref T a, ref T b)` yazın (iki değeri takas).
    /// • `EnBuyuk<T>(IEnumerable<T>) where T : IComparable<T>` yazın.
    /// • int, string ve double ile test edin.</summary>
    public static void Gorev1()
    {
        Konsol.Baslik("Görev 1 - Generic metot");
        Console.WriteLine("[Görev 1 henüz tamamlanmadı]");
    }

    /// <summary>GÖREV 2 — Generic depo.
    /// • `Depo<T>`: Ekle, Cikar, Adet, this[int], Tumu.
    /// • `Depo<string>` ve `Depo<int>` ile test edin.
    /// • Aynı sınıfın iki farklı tipte çalıştığını gösterin.</summary>
    public static void Gorev2()
    {
        Konsol.Baslik("Görev 2 - Generic depo");
        Console.WriteLine("[Görev 2 henüz tamamlanmadı]");
    }

    /// <summary>GÖREV 3 — List<T> raporu.
    /// • 10 rastgele not (0-100) üretin.
    /// • Geçenleri (>=50) ayrı listeye alın, sıralayın.
    /// • Ortalama, en yüksek, en düşük ve geçme oranını yazdırın.</summary>
    public static void Gorev3()
    {
        Konsol.Baslik("Görev 3 - List raporu");
        Console.WriteLine("[Görev 3 henüz tamamlanmadı]");
    }

    /// <summary>GÖREV 4 — Dictionary sayım.
    /// • Bir cümledeki kelimeleri sayın (büyük/küçük harf duyarsız).
    /// • Sonucu çoktan aza sıralayıp yazdırın.
    /// • TryGetValue kullanın; olmayan anahtarı köşeli parantezle okumayın.</summary>
    public static void Gorev4()
    {
        Konsol.Baslik("Görev 4 - Kelime sayımı");
        Console.WriteLine("[Görev 4 henüz tamamlanmadı]");
    }
}

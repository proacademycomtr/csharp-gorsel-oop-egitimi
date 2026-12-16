using Egitim.Ortak;

namespace Bolum05.Alistirmalar;

internal static class Alistirmalar
{
    /// <summary>
    /// GÖREV 1 — 1'den 100'e kadar olan ÇİFT sayıların toplamını bulun.
    /// Beklenen: 2550
    /// İki yol deneyin: (a) if ile çift kontrolü, (b) i += 2 adımı.
    /// </summary>
    public static void Gorev1()
    {
        Konsol.Baslik("Görev 1 - Çift sayıların toplamı");
        // TODO 1: for döngüsü + biriktirici.

        Console.WriteLine("[Görev 1 henüz tamamlanmadı]");
    }

    /// <summary>
    /// GÖREV 2 — Kullanıcıdan n alın, n! hesaplayın.
    /// long kullanın (int 13'te taşar). 0! = 1 olduğunu unutmayın.
    /// Beklenen: 5 → 120, 10 → 3628800
    /// </summary>
    public static void Gorev2()
    {
        Konsol.Baslik("Görev 2 - Faktöriyel");
        // TODO 2: biriktirici = 1; döngü 2..n.

        Console.WriteLine("[Görev 2 henüz tamamlanmadı]");
    }

    /// <summary>
    /// GÖREV 3 — n satırlık piramit çizin:
    ///        *
    ///       ***
    ///      *****
    ///     *******
    /// Her satırda (n - i) boşluk ve (2*i - 1) yıldız var.
    /// </summary>
    public static void Gorev3()
    {
        Konsol.Baslik("Görev 3 - Yıldız piramidi");
        // TODO 3: dış döngü satır, iki iç döngü (boşluk + yıldız).

        Console.WriteLine("[Görev 3 henüz tamamlanmadı]");
    }

    /// <summary>
    /// GÖREV 4 — 1-100 arası rastgele bir sayı tutun. Kullanıcı tahmin etsin.
    /// Her tahminde "daha büyük" / "daha küçük" ipucu verin, deneme sayısını tutun.
    /// Doğru bilince kaç denemede bulduğunu yazdırın.
    /// İpucu: Random rnd = new Random(); int hedef = rnd.Next(1, 101);
    /// </summary>
    public static void Gorev4()
    {
        Konsol.Baslik("Görev 4 - Tahmin oyunu");
        // TODO 4: while döngüsü + karşılaştırma + sayaç.

        Console.WriteLine("[Görev 4 henüz tamamlanmadı]");
    }
}

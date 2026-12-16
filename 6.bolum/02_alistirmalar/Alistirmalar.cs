using Egitim.Ortak;

namespace Bolum06.Alistirmalar;

internal static class Alistirmalar
{
    /// <summary>
    /// GÖREV 1 — Dikdörtgenin alanını döndüren bir metot yazın:
    ///     double Alan(double en, double boy)
    /// Negatif değer gelirse 0 döndürsün.
    /// Beklenen: Alan(4, 5) = 20, Alan(-2, 3) = 0
    /// </summary>
    public static void Gorev1()
    {
        Konsol.Baslik("Görev 1 - Alan metodu");
        // TODO 1: Metodu sınıfın içine (Calistir dışına) yazın, burada çağırın.

        Console.WriteLine("[Görev 1 henüz tamamlanmadı]");
    }

    /// <summary>
    /// GÖREV 2 — Bir sayının çift olup olmadığını döndüren metot:
    ///     bool CiftMi(int sayi)
    /// Beklenen: CiftMi(10) = True, CiftMi(7) = False
    /// </summary>
    public static void Gorev2()
    {
        Konsol.Baslik("Görev 2 - Çift mi?");
        // TODO 2: Metodu yazın, kullanıcıdan sayı alıp sonucu yazdırın.

        Console.WriteLine("[Görev 2 henüz tamamlanmadı]");
    }

    /// <summary>
    /// GÖREV 3 — Üç sayının en büyüğünü döndüren metot:
    ///     int EnBuyuk(int a, int b, int c)
    /// Math.Max kullanmadan yazın (karşılaştırma ile).
    /// Beklenen: EnBuyuk(3, 9, 5) = 9
    /// </summary>
    public static void Gorev3()
    {
        Konsol.Baslik("Görev 3 - En büyük sayı");
        // TODO 3: if veya ternary ile üç karşılaştırma yazın.

        Console.WriteLine("[Görev 3 henüz tamamlanmadı]");
    }

    /// <summary>
    /// GÖREV 4 — Değişken sayıda notun ortalamasını döndüren metot:
    ///     double Ortalama(params int[] notlar)
    /// Hiç not verilmezse 0 döndürsün. 0-100 dışı notları yok sayın.
    /// Beklenen: Ortalama(70, 80, 90) = 80
    /// </summary>
    public static void Gorev4()
    {
        Konsol.Baslik("Görev 4 - Ortalama metodu");
        // TODO 4: params + foreach + geçerlilik kontrolü.

        Console.WriteLine("[Görev 4 henüz tamamlanmadı]");
    }
}

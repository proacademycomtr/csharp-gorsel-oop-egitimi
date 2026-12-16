using Egitim.Ortak;

namespace Bolum06.Ornekler;

/// <summary>
/// PARAMETRELER
/// ============
/// 1) Değer parametresi: metot, değişkenin KOPYASINI alır. Metot içinde değiştirmek
///    çağıran tarafı ETKİLEMEZ (int, double, bool gibi değer tiplerinde).
/// 2) Varsayılan değer: parametre verilmezse kullanılır.
/// 3) İsimli argüman: parametre sırasını karıştırmadan, adıyla değer vermek.
/// </summary>
internal static class Ornek02_ParametrelerVeVarsayilanDegerler
{
    public static void Calistir()
    {
        Konsol.Baslik("Parametreler");

        // 1) Değer tipi kopyalanır
        int sayi = 10;
        Artir(sayi);
        Console.WriteLine($"Metot sonrası sayi = {sayi}  ← değişmedi (kopya gitti)");

        // 2) Varsayılan değerler
        Console.WriteLine($"Alan(5)      = {Alan(5):0.00}   (boy varsayılan 1)");
        Console.WriteLine($"Alan(5, 3)   = {Alan(5, 3):0.00}");

        // 3) İsimli argümanlar: okunabilirliği artırır
        Console.WriteLine($"Alan(boy:3, en:4) = {Alan(boy: 3, en: 4):0.00}");

        // 4) Selamlama metodu: iki varsayılan parametre
        Selamla("Mehmet");
        Selamla("Mehmet", "Hocam");

        Console.WriteLine();
        Konsol.Bilgi("Varsayılan değerler her zaman sağdaki parametrelerde olmalı: Alan(int a = 1, int b) OLMAZ.");
        Konsol.Uyari("Sık hata: metot içinde parametreyi değiştirip çağıranda da değiştiğini sanmak (ref gerekir).");
    }

    private static void Artir(int deger)
    {
        deger = deger + 1;
        Console.WriteLine($"  metot içinde: {deger} (sadece kopya değişti)");
    }

    /// <summary>Dikdörtgen alanı. boy verilmezse kare kabul edilir.</summary>
    private static double Alan(double en, double boy = 1)
    {
        return en * boy;
    }

    private static void Selamla(string ad, string hitap = "")
    {
        // string.IsNullOrWhiteSpace: null, "" veya sadece boşluk mu?
        string ek = string.IsNullOrWhiteSpace(hitap) ? "" : " " + hitap;
        Console.WriteLine($"Merhaba {ad}{ek}!");
    }
}

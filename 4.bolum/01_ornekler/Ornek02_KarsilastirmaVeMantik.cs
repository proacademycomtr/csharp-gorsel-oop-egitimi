using Egitim.Ortak;

namespace Bolum04.Ornekler;

/// <summary>
/// KARŞILAŞTIRMA VE MANTIK
/// =======================
/// Karşılaştırma operatörleri her zaman bool döner: == != > < >= <=
/// Mantık: && (ve), || (veya), ! (değil)
///
/// KISA DEVRE: "&&" soldaki false ise sağı hiç çalıştırmaz.
///             "||" soldaki true ise sağı hiç çalıştırmaz.
/// Bu, hem hız hem güvenlik sağlar (aşağıdaki örnek).
/// </summary>
internal static class Ornek02_KarsilastirmaVeMantik
{
    public static void Calistir()
    {
        Konsol.Baslik("Karşılaştırma ve mantık");

        int yas = Konsol.SayiOku("Yaş", 15, 0, 120);

        Console.WriteLine($"yas >= 13          → {yas >= 13}");
        Console.WriteLine($"yas >= 13 && yas <= 19 → {yas >= 13 && yas <= 19}   (ergen mi?)");
        Console.WriteLine($"yas < 13 || yas > 19   → {yas < 13 || yas > 19}   (ergen değil mi?)");
        Console.WriteLine($"!(yas >= 18)       → {!(yas >= 18)}   (çocuk mu?)");

        // Kısa devre: metin boşsa Length'e bakmaya gerek yok.
        string ad = Konsol.MetinOku("Ad (boş bırakabilirsiniz)", "");
        bool adGecerli = ad.Length > 0 && char.IsUpper(ad[0]);
        Console.WriteLine($"Ad geçerli mi (boş değil ve büyük harfle başlıyor)? {adGecerli}");

        // String karşılaştırma: == büyük/küçük harfe duyarlıdır.
        string cevap = Konsol.MetinOku("Evet/Hayır", "Evet");
        bool ayni = cevap == "evet";                                  // false olabilir
        bool harfDuyarsiz = cevap.Equals("evet", StringComparison.OrdinalIgnoreCase);
        Console.WriteLine($"\"{cevap}\" == \"evet\" → {ayni}");
        Console.WriteLine($"Equals(..., OrdinalIgnoreCase) → {harfDuyarsiz}");

        Console.WriteLine();
        Konsol.Uyari("Sık hata: if (yas = 18) → atama yapar ve her zaman true döner. == kullanın.");
        Konsol.Bilgi("Sık hata düzeltmesi: metin karşılaştırmada Equals + StringComparison kullanın.");
    }
}

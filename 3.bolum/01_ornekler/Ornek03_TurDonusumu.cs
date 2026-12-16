using System.Globalization;
using Egitim.Ortak;

namespace Bolum03.Ornekler;

/// <summary>
/// TÜR DÖNÜŞÜMLERİ
/// ===============
/// 1) Bilinçli (implicit)   : küçük kutu → büyük kutu, veri kaybı yok.  int → double
/// 2) Zorunlu (explicit)    : büyük kutu → küçük kutu, veri kaybı olabilir. (int)3.9
/// 3) Convert sınıfı        : "12" → 12, null → 0 gibi pratik dönüşümler
/// 4) Parse / TryParse      : metinden sayıya; TryParse hata fırlatmaz
/// </summary>
internal static class Ornek03_TurDonusumu
{
    public static void Calistir()
    {
        Konsol.Baslik("Dönüşüm türleri");

        // 1) Bilinçli dönüşüm: int kutusundaki değer double kutusuna sığar.
        int tam = 7;
        double ondalik = tam;                  // otomatik
        Console.WriteLine($"implicit: int {tam} → double {ondalik}");

        // 2) Zorunlu dönüşüm: ondalık kısım ATILIR (yuvarlama değil!).
        double pi = 3.99;
        int kirpilmis = (int)pi;
        Console.WriteLine($"explicit: (int)3.99 → {kirpilmis}  ← yuvarlanmadı, kırpıldı");

        // 3) Convert: null → 0, "12" → 12. Ama geçersiz metinde istisna fırlatır.
        int a = Convert.ToInt32("12");
        Console.WriteLine($"Convert.ToInt32(\"12\") → {a}");

        // 4) Parse ve TryParse
        string metin = "25";
        int parseSonuc = int.Parse(metin);
        Console.WriteLine($"int.Parse(\"25\") → {parseSonuc}");

        // TryParse: başarılıysa true döner ve sonucu out parametresine yazar.
        bool basarili = int.TryParse("abc", out int guvenli);
        Console.WriteLine($"int.TryParse(\"abc\") → başarılı={basarili}, değer={guvenli} (0 kaldı)");

        // Kullanıcıdan alırken her zaman TryParse:
        int yas = Konsol.SayiOku("Yaşınız", 12, 1, 120);
        Console.WriteLine($"Yaşınız: {yas}");

        // Kültür: "3.5" bazı ülkelerde binlik ayraç sayılır → InvariantCulture ile sabitleyin.
        Console.WriteLine();
        double noktali = double.Parse("3.5", CultureInfo.InvariantCulture);
        Console.WriteLine($"InvariantCulture ile \"3.5\" → {noktali}");

        Console.WriteLine();
        Konsol.Uyari("Sık hata: (int) dönüşümü yuvarlamaz, ondalık kısmı atar. Yuvarlamak için Math.Round (Bölüm 7).");
        Konsol.Uyari("Sık hata: Convert.ToInt32(\"abc\") programı çökertir. Kullanıcı girişinde TryParse.");
    }
}

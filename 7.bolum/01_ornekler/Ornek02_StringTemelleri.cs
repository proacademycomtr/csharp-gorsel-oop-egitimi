using Egitim.Ortak;

namespace Bolum07.Ornekler;

/// <summary>
/// STRING TEMELLERİ
/// ================
/// string bir REFERANS tipidir ama DEĞİŞTİRİLEMEZ (immutable).
/// Yani "metni değiştiren" her metot YENİ bir string döndürür; eskisi yerinde kalır.
/// </summary>
internal static class Ornek02_StringTemelleri
{
    public static void Calistir()
    {
        Konsol.Baslik("String temelleri");

        string ad = "Ayşe";
        Console.WriteLine($"ad = {ad}");
        Console.WriteLine($"Length = {ad.Length} (karakter sayısı)");
        Console.WriteLine($"ad[0] = {ad[0]}, ad[3] = {ad[3]}  ← indeks 0'dan başlar");

        // Immutable kanıtı:
        string buyuk = ad.ToUpper();
        Console.WriteLine($"ad.ToUpper() = {buyuk}, ad hâlâ = {ad}");

        ad.Trim();                 // ← sonucu atamadık: hiçbir şey olmadı
        Console.WriteLine($"ad.Trim() çağrıldı ama ad = '{ad}'");

        // Karşılaştırma: == değer karşılaştırır (C#'ta string için özel), ama büyük/küçük harf duyarlı
        string a = "Ali", b = "ali";
        Console.WriteLine($"\"Ali\" == \"ali\" → {a == b}");
        Console.WriteLine($"Equals(..., OrdinalIgnoreCase) → {a.Equals(b, StringComparison.OrdinalIgnoreCase)}");

        // Boş / null kontrolü
        string bos = "";
        string hic = null;
        Console.WriteLine($"IsNullOrEmpty(\"\") = {string.IsNullOrEmpty(bos)}");
        Console.WriteLine($"IsNullOrEmpty(null) = {string.IsNullOrEmpty(hic)}");
        Console.WriteLine($"IsNullOrWhiteSpace(\"  \") = {string.IsNullOrWhiteSpace("  ")}");

        // Null string'de Length çağırmak programı çökertir!
        if (!string.IsNullOrEmpty(hic))
            Console.WriteLine(hic.Length);

        // Uzun metin: verbatim + interpolation
        string rapor = $@"
Ad    : {ad}
Uzunluk: {ad.Length}
";
        Console.WriteLine(rapor);

        Konsol.Uyari("Sık hata: metni değiştiren metodun sonucunu atamamak (s = s.Trim()).");
        Konsol.Uyari("Sık hata: null string üzerinde .Length veya .ToUpper() çağırmak → NullReferenceException.");
    }
}

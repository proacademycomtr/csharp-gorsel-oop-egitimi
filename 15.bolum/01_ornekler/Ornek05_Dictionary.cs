using Egitim.Ortak;

namespace Bolum15.Ornekler;

/// <summary>
/// DICTIONARY&lt;TKey, TValue&gt;
/// ===========================
/// Anahtar → değer eşlemesi. Arama O(1)'e yakındır (hash tablosu).
/// Öğrenci no → öğrenci, ürün kodu → ürün, kelime → sayı...
///
/// dict[anahtar] okumak, anahtar yoksa KeyNotFoundException fırlatır.
/// Güvenli yol: TryGetValue veya ContainsKey.
/// </summary>
internal static class Ornek05_Dictionary
{
    public static void Calistir()
    {
        Konsol.Baslik("Dictionary");

        var notlar = new Dictionary<string, int>
        {
            ["Ayşe"] = 85,
            ["Mehmet"] = 72,
            ["Zeynep"] = 91
        };

        // 1) Erişim
        Console.WriteLine($"Ayşe: {notlar["Ayşe"]}");
        Console.WriteLine($"Kayıt sayısı: {notlar.Count}");

        // 2) Güvenli okuma
        if (notlar.TryGetValue("Ali", out int aliNotu))
            Console.WriteLine($"Ali: {aliNotu}");
        else
            Console.WriteLine("Ali kayıtlı değil (TryGetValue → false, varsayılan 0)");

        // 3) Ekleme / güncelleme
        notlar["Ali"] = 64;               // yoksa ekler, varsa günceller
        notlar["Ayşe"] = 88;              // güncelleme
        Console.WriteLine($"Ali eklendi, Ayşe güncellendi. Count={notlar.Count}");

        // 4) Add ile ekleme: anahtar varsa hata verir
        try
        {
            notlar.Add("Ayşe", 100);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Add hatası: {ex.Message}");
        }

        // 5) Dolaşma
        Console.WriteLine("\nTüm notlar:");
        foreach (KeyValuePair<string, int> kayit in notlar)
            Console.WriteLine($"  {kayit.Key,-8} {kayit.Value}");

        // 6) Silme
        notlar.Remove("Mehmet");
        Console.WriteLine($"\nMehmet silindi. Kalan: {notlar.Count}");

        // 7) Özet: ortalama + en yüksek
        Console.WriteLine($"Ortalama: {notlar.Values.Average():N1}");
        var enIyi = notlar.OrderByDescending(k => k.Value).First();
        Console.WriteLine($"En yüksek: {enIyi.Key} ({enIyi.Value})");

        // 8) Kelime sayımı: klasik Dictionary kullanımı
        Console.WriteLine();
        string cumle = "c# öğrenmek güzel c# pratik ister c# kolay";
        var sayac = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (string kelime in cumle.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            sayac[kelime] = sayac.TryGetValue(kelime, out int s) ? s + 1 : 1;

        foreach (var k in sayac.OrderByDescending(x => x.Value))
            Console.WriteLine($"  '{k.Key}' → {k.Value} kez");

        Console.WriteLine();
        Konsol.Bilgi("Dictionary anahtar bazlı arama için idealdir; sıralı gezinmek isterseniz ayrıca sıralayın.");
        Konsol.Uyari("Sık hata: var olan anahtara Add → ArgumentException. Güncellemek için dict[k] = v kullanın.");
        Konsol.Bilgi("StringComparer.OrdinalIgnoreCase: 'C#' ile 'c#' aynı anahtar sayılır.");
    }
}

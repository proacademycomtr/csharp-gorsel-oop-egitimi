using Egitim.Ortak;

namespace Bolum08.Ornekler;

/// <summary>
/// KARAKTER VE METİN DİZİLERİ
/// ==========================
/// string aslında bir char dizisidir: "abc"[1] → 'b'.
/// Split → string[], ToCharArray → char[], Join → string.
/// </summary>
internal static class Ornek04_KarakterVeMetinDizileri
{
    public static void Calistir()
    {
        Konsol.Baslik("Karakter ve metin dizileri");

        // 1) string → char[]
        string kelime = "programlama";
        char[] harfler = kelime.ToCharArray();
        Console.WriteLine($"Harf sayısı: {harfler.Length}");
        Console.Write("Harfler: ");
        foreach (char h in harfler) Console.Write(h + " ");
        Console.WriteLine();

        // 2) char[] → string (yeni string üretir)
        char[] buyukHarfler = new char[harfler.Length];
        for (int i = 0; i < harfler.Length; i++)
            buyukHarfler[i] = char.ToUpper(harfler[i]);
        string buyuk = new string(buyukHarfler);
        Console.WriteLine($"Büyük: {buyuk}");

        // 3) Split → string[]
        string cumle = "elma, armut, kiraz, muz";
        string[] meyveler = cumle.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine($"Meyve sayısı: {meyveler.Length}");
        for (int i = 0; i < meyveler.Length; i++)
            Console.WriteLine($"  {i}: {meyveler[i]}");

        // 4) string[] → string
        string geri = string.Join(" | ", meyveler);
        Console.WriteLine($"Join: {geri}");

        // 5) Dizide arama
        int bulunan = Array.IndexOf(meyveler, "kiraz");
        Console.WriteLine($"kiraz indeksi: {bulunan}");

        // 6) En uzun kelime
        string enUzun = meyveler[0];
        foreach (string m in meyveler)
            if (m.Length > enUzun.Length) enUzun = m;
        Console.WriteLine($"En uzun: {enUzun}");

        Console.WriteLine();
        Konsol.Bilgi("Split + TrimEntries: \" armut\" gibi baştaki boşlukları otomatik temizler (C# 8+).");
        Konsol.Uyari("Sık hata: char için tek tırnak ('a'), string için çift tırnak (\"a\") kullanmak.");
    }
}

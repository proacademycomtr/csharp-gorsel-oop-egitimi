using Egitim.Ortak;

namespace Bolum07.Ornekler;

/// <summary>
/// KELİME ANALİZİ
/// ==============
/// Metin işleme alıştırmalarının klasiği: kelime sayısı, en uzun kelime, tersten yazma.
/// Hepsi Split + döngü + string birleştirme ile yapılır.
/// </summary>
internal static class Ornek05_KelimeAnalizi
{
    public static void Calistir()
    {
        Konsol.Baslik("Kelime analizi");

        string metin = Konsol.MetinOku("Bir cümle yazın", "C# öğrenmek çok eğlenceli ve faydalı");

        // 1) Kelimelere ayır (boşlukları temizle)
        string[] kelimeler = metin.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine($"Kelime sayısı : {kelimeler.Length}");

        // 2) En uzun kelime
        string enUzun = kelimeler[0];
        foreach (string k in kelimeler)
        {
            if (k.Length > enUzun.Length) enUzun = k;
        }
        Console.WriteLine($"En uzun kelime: {enUzun} ({enUzun.Length} harf)");

        // 3) Tersten yazdırma
        string ters = "";
        for (int i = metin.Length - 1; i >= 0; i--)
        {
            ters += metin[i];
        }
        Console.WriteLine($"Tersten       : {ters}");

        // 4) Sesli harf sayısı
        int sesli = 0;
        foreach (char h in metin.ToLower())
        {
            if ("aeıioöuü".Contains(h)) sesli++;
        }
        Console.WriteLine($"Sesli harf    : {sesli}");

        // 5) Her kelimenin ilk harfini büyüt (basit başlık biçimi)
        string baslik = "";
        foreach (string k in kelimeler)
        {
            baslik += char.ToUpper(k[0]) + k.Substring(1) + " ";
        }
        Console.WriteLine($"Başlık biçimi : {baslik.Trim()}");

        Console.WriteLine();
        Konsol.Bilgi("Tersten yazmada string birleştirme her adımda yeni string üretir; uzun metinde StringBuilder daha hızlıdır.");
        Konsol.Uyari("Sık hata: kelimeler[0] demeden önce kelime var mı kontrol etmemek (boş metin → IndexOutOfRange).");
    }
}

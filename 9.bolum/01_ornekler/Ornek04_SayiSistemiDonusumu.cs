using Egitim.Ortak;

namespace Bolum09.Ornekler;

/// <summary>
/// SAYI SİSTEMİ DÖNÜŞÜMÜ
/// =====================
/// 10'luk → 2'lik: sayıyı 2'ye böl, kalanları tersten yaz.
/// 2'lik → 10'luk: her basamağı 2^konum ile çarp, topla.
/// Hazır metotlar: Convert.ToString(sayi, 2) ve Convert.ToInt32(metin, 2).
/// </summary>
internal static class Ornek04_SayiSistemiDonusumu
{
    public static void Calistir()
    {
        Konsol.Baslik("Sayı sistemi dönüşümü");

        int sayi = Konsol.SayiOku("10'luk sistemde bir sayı", 45, 0, 100000);

        // 1) Elle: bölme + kalan
        string ikilik = "";
        int gecici = sayi;
        if (gecici == 0) ikilik = "0";
        while (gecici > 0)
        {
            ikilik = (gecici % 2) + ikilik;   // kalanı BAŞA ekle
            gecici /= 2;
        }
        Console.WriteLine($"{sayi} → 2'lik (elle)   : {ikilik}");

        // 2) Hazır metot
        string hazir = Convert.ToString(sayi, 2);
        Console.WriteLine($"{sayi} → 2'lik (hazır)  : {hazir}");
        Console.WriteLine($"Aynı mı? {ikilik == hazir}");

        // 3) 2'lik → 10'luk (elle)
        int toplam = 0;
        int basamakDegeri = 1;
        for (int i = ikilik.Length - 1; i >= 0; i--)
        {
            if (ikilik[i] == '1') toplam += basamakDegeri;
            basamakDegeri *= 2;
        }
        Console.WriteLine($"2'lik {ikilik} → 10'luk: {toplam}");

        // 4) 16'lık
        Console.WriteLine($"{sayi} → 16'lık         : {sayi:X}");
        Console.WriteLine($"16'lık girdi okuma : {Convert.ToInt32("FF", 16)} = 255");

        Console.WriteLine();
        Konsol.Bilgi("Bilgisayar neden 2'lik? Elektrik ya var ya yok. 16'lık ise 4 biti tek karakterde gösterir.");
        Konsol.Uyari("Sık hata: kalanları tersten yazmayı unutmak → sayı ters çıkar.");
    }
}

using Egitim.Ortak;

namespace Bolum09.Ornekler;

/// <summary>
/// SIRALAMA: BUBBLE SORT
/// =====================
/// Fikir: komşu iki elemanı karşılaştır, yanlış sıradaysa yer değiştir.
/// Her turda en büyük eleman dizinin sonuna "kabarcık" gibi çıkar.
/// Eğitimdeki değeri: döngü + swap + karmaşıklık fikrini aynı anda öğretir.
/// Gerçek projede Array.Sort kullanın (çok daha hızlı).
/// </summary>
internal static class Ornek02_SiralamaAlgoritmalari
{
    public static void Calistir()
    {
        Konsol.Baslik("Bubble sort");

        int[] dizi = { 42, 7, 19, 3, 88, 7, 55 };
        Console.WriteLine($"Başlangıç: {string.Join(", ", dizi)}");

        int swapSayisi = 0;
        int turSayisi = 0;

        for (int i = 0; i < dizi.Length - 1; i++)
        {
            bool degisti = false;
            turSayisi++;

            // Son i eleman zaten yerinde → n - 1 - i
            for (int j = 0; j < dizi.Length - 1 - i; j++)
            {
                if (dizi[j] > dizi[j + 1])
                {
                    (dizi[j], dizi[j + 1]) = (dizi[j + 1], dizi[j]);  // tuple ile swap
                    swapSayisi++;
                    degisti = true;
                }
            }

            // Hiç değişiklik yoksa dizi sıralı → erken çık
            if (!degisti) break;
        }

        Console.WriteLine($"Sonuç    : {string.Join(", ", dizi)}");
        Console.WriteLine($"Tur: {turSayisi}, swap: {swapSayisi}");

        // Doğrulama: hazır metotla karşılaştır
        int[] kontrol = (int[])dizi.Clone();
        Array.Sort(kontrol);
        bool dogru = dizi.SequenceEqual(kontrol);
        Console.WriteLine($"Array.Sort ile aynı mı? {dogru}");

        Console.WriteLine();
        Konsol.Bilgi("Erken çıkış (degisti=false) sıralı dizide tek turda bitirir — küçük ama gerçek bir optimizasyon.");
        Konsol.Uyari("Sık hata: swap için geçici değişkeni unutmak → iki değer de aynı olur.");
    }
}

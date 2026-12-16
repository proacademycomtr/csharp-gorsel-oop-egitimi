using Egitim.Ortak;

namespace Bolum09.Ornekler;

/// <summary>
/// ARAMA ALGORİTMALARI
/// ===================
/// Doğrusal arama: her elemana sırayla bakar. Basit, her dizide çalışır, O(n).
/// İkili arama   : ortadaki elemanla karşılaştırıp yarısını eler. Hızlı, O(log n),
///                 AMA dizi sıralı olmalı.
/// </summary>
internal static class Ornek01_AramaAlgoritmalari
{
    public static void Calistir()
    {
        Konsol.Baslik("Arama algoritmaları");

        int[] dizi = { 5, 12, 19, 27, 33, 41, 58, 64, 79, 88, 95 };
        int hedef = Konsol.SayiOku("Aranacak sayı", 41, 0, 100);

        // 1) Doğrusal arama
        int adimDogrusal = 0;
        int bulunan1 = -1;
        for (int i = 0; i < dizi.Length; i++)
        {
            adimDogrusal++;
            if (dizi[i] == hedef) { bulunan1 = i; break; }
        }

        // 2) İkili arama (dizi sıralı!)
        int adimIkili = 0;
        int bulunan2 = -1;
        int alt = 0, ust = dizi.Length - 1;

        while (alt <= ust)
        {
            adimIkili++;
            int orta = alt + (ust - alt) / 2;   // taşma güvenli orta
            if (dizi[orta] == hedef) { bulunan2 = orta; break; }
            if (dizi[orta] < hedef) alt = orta + 1;
            else ust = orta - 1;
        }

        Console.WriteLine($"Dizi: {string.Join(", ", dizi)}");
        Console.WriteLine();
        Console.WriteLine($"Doğrusal: indeks {bulunan1}, {adimDogrusal} adım");
        Console.WriteLine($"İkili   : indeks {bulunan2}, {adimIkili} adım");

        // 3) Hazır metotlar
        Console.WriteLine($"Array.IndexOf      : {Array.IndexOf(dizi, hedef)}");
        Console.WriteLine($"Array.BinarySearch : {Array.BinarySearch(dizi, hedef)}");

        Console.WriteLine();
        Konsol.Bilgi("Dizi 1 milyon eleman olsa: doğrusal en kötü 1.000.000 adım, ikili ~20 adım.");
        Konsol.Uyari("Sık hata: sıralı olmayan dizide ikili arama → sonuç yanlış, hata mesajı YOK.");
    }
}

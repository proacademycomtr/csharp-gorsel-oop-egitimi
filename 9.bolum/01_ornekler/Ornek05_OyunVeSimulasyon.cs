using Egitim.Ortak;

namespace Bolum09.Ornekler;

/// <summary>
/// SİMÜLASYON: ZAR ATMA
/// ====================
/// Dizi, sayma (frequency) işlemlerinin doğal aracıdır:
///   sayac[zar - 1]++  → 1'in indeksi 0, 6'nın indeksi 5.
/// Bu kalıp; anket, oyun skoru, harf frekansı gibi birçok problemde aynıdır.
/// </summary>
internal static class Ornek05_OyunVeSimulasyon
{
    public static void Calistir()
    {
        Konsol.Baslik("Zar atma simülasyonu");

        int atisSayisi = Konsol.SayiOku("Kaç kez zar atılsın", 600, 1, 1000000);
        int[] sayac = new int[6];           // 0..5 → 1..6
        Random rnd = new Random(42);        // sabit tohum: sonuç tekrarlanabilir

        for (int i = 0; i < atisSayisi; i++)
        {
            int zar = rnd.Next(1, 7);       // 1-6 (7 hariç)
            sayac[zar - 1]++;
        }

        // Frekans tablosu
        Console.WriteLine();
        Console.WriteLine("Yüz   Adet    Yüzde   Grafik");
        for (int i = 0; i < sayac.Length; i++)
        {
            double yuzde = (double)sayac[i] / atisSayisi * 100;
            string bar = new string('#', (int)(yuzde / 2));   // 1 karakter ≈ %2
            Console.WriteLine($"{i + 1,-5} {sayac[i],-7} {yuzde,6:0.0}  {bar}");
        }

        // En çok gelen yüz
        int enCok = 0;
        for (int i = 1; i < sayac.Length; i++)
            if (sayac[i] > sayac[enCok]) enCok = i;
        Console.WriteLine($"En çok gelen: {enCok + 1} ({sayac[enCok]} kez)");

        Console.WriteLine();
        Konsol.Bilgi("Adil zarda her yüz ~%16,7 beklenir. Atış sayısı arttıkça değerler buna yaklaşır.");
        Konsol.Uyari("Sık hata: rnd.Next(1, 6) yazmak → 6 hiç gelmez (üst sınır hariç).");
    }
}

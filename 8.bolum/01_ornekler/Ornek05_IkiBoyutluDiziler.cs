using Egitim.Ortak;

namespace Bolum08.Ornekler;

/// <summary>
/// İKİ BOYUTLU DİZİLER (MATRİS)
/// ============================
/// int[,] matris = new int[satir, sutun];
/// Erişim: matris[satir, sutun]
/// Gezinme: iki iç içe döngü. GetLength(0) = satır, GetLength(1) = sütun sayısı.
/// </summary>
internal static class Ornek05_IkiBoyutluDiziler
{
    public static void Calistir()
    {
        Konsol.Baslik("İki boyutlu diziler");

        int[,] notlar =
        {
            { 70, 80, 90 },   // 0. öğrenci: 3 sınav
            { 60, 65, 75 },   // 1. öğrenci
            { 90, 95, 100 }   // 2. öğrenci
        };

        Console.WriteLine($"Satır: {notlar.GetLength(0)}, Sütun: {notlar.GetLength(1)}");
        Console.WriteLine($"Toplam eleman: {notlar.Length}");

        // 1) Tablo olarak yazdır
        Console.WriteLine();
        for (int i = 0; i < notlar.GetLength(0); i++)
        {
            double satirToplam = 0;
            for (int j = 0; j < notlar.GetLength(1); j++)
            {
                Console.Write($"{notlar[i, j],6}");
                satirToplam += notlar[i, j];
            }
            Console.WriteLine($"   → ortalama {satirToplam / notlar.GetLength(1):0.0}");
        }

        // 2) Sütun ortalamaları (sınav bazlı)
        Console.WriteLine();
        for (int j = 0; j < notlar.GetLength(1); j++)
        {
            int sutunToplam = 0;
            for (int i = 0; i < notlar.GetLength(0); i++) sutunToplam += notlar[i, j];
            Console.WriteLine($"{j + 1}. sınav ortalaması: {(double)sutunToplam / notlar.GetLength(0):0.0}");
        }

        // 3) Tüm dizinin en büyüğü
        int enBuyuk = notlar[0, 0];
        foreach (int n in notlar) if (n > enBuyuk) enBuyuk = n;
        Console.WriteLine($"En yüksek not: {enBuyuk}");

        Console.WriteLine();
        Konsol.Bilgi("foreach iki boyutlu diziyi satır satır gezer; indeks gerekmiyorsa en kısa yol.");
        Konsol.Uyari("Sık hata: matris[i][j] yazmak. C#'ta iki boyutlu dizi matris[i, j] ile erişilir.");
    }
}

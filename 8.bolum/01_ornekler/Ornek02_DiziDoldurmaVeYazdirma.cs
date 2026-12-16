using Egitim.Ortak;

namespace Bolum08.Ornekler;

/// <summary>
/// DİZİ DOLDURMA VE İSTATİSTİK
/// ===========================
/// Klasik desen:
///   1) Dizi oluştur (boyutu belli)
///   2) Döngüyle doldur
///   3) Döngüyle gez, biriktir (toplam, en büyük, sayı)
///   4) Sonucu yazdır
/// </summary>
internal static class Ornek02_DiziDoldurmaVeYazdirma
{
    public static void Calistir()
    {
        Konsol.Baslik("Dizi doldurma ve istatistik");

        int adet = Konsol.SayiOku("Kaç not gireceksiniz", 5, 1, 30);
        int[] notlar = new int[adet];

        // 1) Doldur
        for (int i = 0; i < notlar.Length; i++)
        {
            notlar[i] = Konsol.SayiOku($"{i + 1}. not", 60 + i, 0, 100);
        }

        // 2) Yazdır
        Console.WriteLine();
        Console.Write("Notlar: ");
        for (int i = 0; i < notlar.Length; i++)
        {
            Console.Write(notlar[i] + (i < notlar.Length - 1 ? ", " : ""));
        }
        Console.WriteLine();

        // 3) İstatistikler — tek döngüde hepsi
        int toplam = 0;
        int enBuyuk = notlar[0];
        int enKucuk = notlar[0];
        int gecen = 0;

        foreach (int not in notlar)
        {
            toplam += not;
            if (not > enBuyuk) enBuyuk = not;
            if (not < enKucuk) enKucuk = not;
            if (not >= 50) gecen++;
        }

        double ortalama = (double)toplam / notlar.Length;

        Console.WriteLine($"Ortalama : {ortalama:0.00}");
        Console.WriteLine($"En yüksek: {enBuyuk}");
        Console.WriteLine($"En düşük : {enKucuk}");
        Console.WriteLine($"Geçen    : {gecen} / {notlar.Length}");

        Console.WriteLine();
        Konsol.Bilgi("İlk değer olarak notlar[0] kullanmak: en büyük/en küçük aramaya doğru başlangıç.");
        Konsol.Uyari("Sık hata: enBuyuk = 0 ile başlamak. Tüm notlar negatifse sonuç yanlış olur (notlarda olmaz ama genel kural).");
    }
}

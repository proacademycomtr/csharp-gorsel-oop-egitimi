using Egitim.Ortak;

namespace Bolum08.Cozumler;

internal static class Cozumler
{
    public static void Cozum1()
    {
        Konsol.Baslik("Çözüm 1");

        int[] dizi = new int[5];
        for (int i = 0; i < dizi.Length; i++)
            dizi[i] = Konsol.SayiOku($"{i + 1}. sayı", i * 3 + 1);

        int enBuyuk = dizi[0], enKucuk = dizi[0];
        foreach (int s in dizi)
        {
            if (s > enBuyuk) enBuyuk = s;
            if (s < enKucuk) enKucuk = s;
        }

        Console.WriteLine($"Dizi: {string.Join(", ", dizi)}");
        Console.WriteLine($"En büyük: {enBuyuk}, en küçük: {enKucuk}");
        // NEDEN dizi[0]? Sıfırdan başlasaydık tüm elemanlar negatifse sonuç 0 çıkardı.
    }

    public static void Cozum2()
    {
        Konsol.Baslik("Çözüm 2");

        int[] notlar = { 70, 40, 90, 55, 30 };
        int toplam = 0, gecen = 0;

        foreach (int n in notlar)
        {
            toplam += n;
            if (n >= 50) gecen++;
        }

        Console.WriteLine($"Notlar: {string.Join(", ", notlar)}");
        Console.WriteLine($"Ortalama: {(double)toplam / notlar.Length:0.0}");
        Console.WriteLine($"Geçen: {gecen}/{notlar.Length}");
    }

    public static void Cozum3()
    {
        Konsol.Baslik("Çözüm 3");

        int[] dizi = { 1, 2, 3, 4, 5 };
        Console.WriteLine($"Önce : {string.Join(", ", dizi)}");

        // İki uçtan ortaya doğru yer değiştirme
        for (int i = 0; i < dizi.Length / 2; i++)
        {
            int gecici = dizi[i];
            dizi[i] = dizi[dizi.Length - 1 - i];
            dizi[dizi.Length - 1 - i] = gecici;
        }

        Console.WriteLine($"Sonra: {string.Join(", ", dizi)}");
        // NEDEN Length/2? Ortanın ötesine geçersek zaten çevrilmiş elemanları geri çeviririz.
    }

    public static void Cozum4()
    {
        Konsol.Baslik("Çözüm 4");

        int[,] matris = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };

        for (int i = 0; i < matris.GetLength(0); i++)
        {
            int satirToplam = 0;
            for (int j = 0; j < matris.GetLength(1); j++) satirToplam += matris[i, j];
            Console.WriteLine($"{i + 1}. satır toplamı: {satirToplam}");
        }
        // NEDEN iç döngü satır içinde? Her satır için toplamı sıfırlamak gerekiyor.
    }
}

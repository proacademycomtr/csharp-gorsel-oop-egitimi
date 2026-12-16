using Egitim.Ortak;

namespace Bolum09.Cozumler;

internal static class Cozumler
{
    public static void Cozum1()
    {
        Konsol.Baslik("Çözüm 1");
        Random rnd = new Random(7);
        int[] dizi = new int[20];
        for (int i = 0; i < dizi.Length; i++) dizi[i] = rnd.Next(1, 101);

        int hedef = Konsol.SayiOku("Aranacak sayı", 50, 1, 100);
        int adim = 0, bulunan = -1;

        for (int i = 0; i < dizi.Length; i++)
        {
            adim++;
            if (dizi[i] == hedef) { bulunan = i; break; }
        }

        Console.WriteLine($"Dizi: {string.Join(", ", dizi)}");
        Console.WriteLine(bulunan >= 0
            ? $"Bulundu: indeks {bulunan}, {adim} adım"
            : $"Bulunamadı ({adim} adımda tüm dizi tarandı)");
        // NEDEN bulunca break? Bulduktan sonra aramaya devam etmek gereksiz iştir.
    }

    public static void Cozum2()
    {
        Konsol.Baslik("Çözüm 2");
        int[] dizi = { 42, 7, 19, 3, 88, 55 };

        for (int i = 0; i < dizi.Length - 1; i++)
            for (int j = 0; j < dizi.Length - 1 - i; j++)
                if (dizi[j] < dizi[j + 1])                      // ← tek fark: <
                    (dizi[j], dizi[j + 1]) = (dizi[j + 1], dizi[j]);

        Console.WriteLine(string.Join(", ", dizi));
        // NEDEN aynı algoritma? Sıralama "karşılaştırma yönü" ile belirlenir; mantık değişmez.
    }

    public static void Cozum3()
    {
        Konsol.Baslik("Çözüm 3");
        int sayi = Konsol.SayiOku("Sayı", 29, 0, 1000000);

        bool asal;
        if (sayi < 2) asal = false;                 // 0 ve 1 asal değil
        else
        {
            asal = true;
            for (int i = 2; i <= Math.Sqrt(sayi); i++)
                if (sayi % i == 0) { asal = false; break; }
        }

        Console.WriteLine($"{sayi} asal mı? {asal}");
        // NEDEN Math.Sqrt? Bir sayının böleni varsa, küçük böleni sqrt'tan küçük veya eşittir.
    }

    public static void Cozum4()
    {
        Konsol.Baslik("Çözüm 4");
        Random rnd = new Random();
        int buyuk = 0;
        const int adet = 100;

        for (int i = 0; i < adet; i++)
        {
            int s = rnd.Next(1, 101);
            if (s > 50) buyuk++;
        }

        Console.WriteLine($"100 sayıdan {buyuk} tanesi 50'den büyük (~%{buyuk}).");
        // NEDEN her çalıştırmada farklı? Rastgelelik; 100 örnekte %40-60 arası normaldir.
    }
}

using Egitim.Ortak;

namespace Bolum06.Cozumler;

internal static class Cozumler
{
    public static void Cozum1()
    {
        Konsol.Baslik("Çözüm 1");

        Console.WriteLine($"Alan(4, 5)   = {Alan(4, 5)}");
        Console.WriteLine($"Alan(-2, 3)  = {Alan(-2, 3)}");
        Console.WriteLine($"Alan(2.5, 4) = {Alan(2.5, 4)}");

        // NEDEN negatifte 0? Bu bir "alan" fonksiyonu; istisna fırlatmak Bölüm 13'ün konusu.
        // Şimdilik "geçersiz girdi → geçersiz sonuç" yerine güvenli 0 döndürüyoruz.
    }

    /// <summary>Negatif kenarda 0 döndürür (savunmacı programlama).</summary>
    private static double Alan(double en, double boy)
    {
        if (en < 0 || boy < 0) return 0;
        return en * boy;
    }

    public static void Cozum2()
    {
        Konsol.Baslik("Çözüm 2");

        int sayi = Konsol.SayiOku("Bir sayı", 10);
        Console.WriteLine($"{sayi} çift mi? {CiftMi(sayi)}");

        // NEDEN bool döndürüyor? Çağıran taraf kararı kendisi versin.
        // Metot içinde Console.WriteLine yazsaydık, metodu başka yerde kullanamazdık.
    }

    private static bool CiftMi(int sayi) => sayi % 2 == 0;

    public static void Cozum3()
    {
        Konsol.Baslik("Çözüm 3");

        Console.WriteLine($"EnBuyuk(3, 9, 5)  = {EnBuyuk(3, 9, 5)}");
        Console.WriteLine($"EnBuyuk(9, 3, 5)  = {EnBuyuk(9, 3, 5)}");
        Console.WriteLine($"EnBuyuk(-1, -9, -5) = {EnBuyuk(-1, -9, -5)}");

        // NEDEN Math.Max değil? Alıştırma karşılaştırma mantığını pekiştirmek için.
        // Gerçek projede Math.Max(a, Math.Max(b, c)) daha kısa ve hatasızdır.
    }

    private static int EnBuyuk(int a, int b, int c)
    {
        int enBuyuk = a;                 // varsayım: ilk sayı en büyük
        if (b > enBuyuk) enBuyuk = b;    // daha büyüğü varsa güncelle
        if (c > enBuyuk) enBuyuk = c;
        return enBuyuk;
    }

    public static void Cozum4()
    {
        Konsol.Baslik("Çözüm 4");

        Console.WriteLine($"Ortalama(70, 80, 90) = {Ortalama(70, 80, 90):0.0}");
        Console.WriteLine($"Ortalama()           = {Ortalama()}");
        Console.WriteLine($"Ortalama(70, 999)    = {Ortalama(70, 999):0.0}  ← 999 yok sayıldı");

        // NEDEN 999'u yok sayıyoruz? Not 0-100 aralığında olmalı; geçersiz veri ortalamayı bozmasın.
        // Gerçek uygulamada geçersiz not için kullanıcı uyarılır (Bölüm 13).
    }

    private static double Ortalama(params int[] notlar)
    {
        if (notlar.Length == 0) return 0;

        double toplam = 0;
        int adet = 0;

        foreach (int not in notlar)
        {
            if (not < 0 || not > 100) continue;   // geçersiz notu atla
            toplam += not;
            adet++;
        }

        return adet == 0 ? 0 : toplam / adet;     // sıfıra bölme koruması
    }
}

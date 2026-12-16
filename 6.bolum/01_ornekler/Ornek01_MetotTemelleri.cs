using Egitim.Ortak;

namespace Bolum06.Ornekler;

/// <summary>
/// METOT TEMELLERİ
/// ===============
/// Metot = isim + parametreler + gövde + (varsa) dönüş değeri
///
///   erişim  dönüşTipi  Isim(parametreler)
///   static  int        Kare(int sayi) { return sayi * sayi; }
///
/// "static" şimdilik "bu metot sınıfın kendisine aittir" demek.
/// Bölüm 10'da nesneye ait (static olmayan) metotları göreceğiz.
/// </summary>
internal static class Ornek01_MetotTemelleri
{
    public static void Calistir()
    {
        Konsol.Baslik("Metot temelleri");

        // 1) Parametresiz, değer döndürmeyen metot
        Merhaba();

        // 2) Parametre alan metot
        Selamla("Ayşe");

        // 3) Değer döndüren metot
        int kare = Kare(7);
        Console.WriteLine($"7'nin karesi: {kare}");

        // 4) Metodu ifade içinde kullanmak
        Console.WriteLine($"5 + 3'ün karesi = {5 + Kare(3)}");

        // 5) Erken çıkış (guard clause): hatalı durumda hemen dön
        Console.WriteLine($"Karekök al: {Karekok(-4)}");

        Console.WriteLine();
        Konsol.Bilgi("Kural: Bir metot tek bir iş yapmalı ve adı o işi anlatmalı.");
        Konsol.Uyari("Sık hata: metodu tanımlayıp çağırmayı unutmak. Tanımlamak yetmez, () ile çağırın.");
    }

    /// <summary>Ekrana sabit bir mesaj yazar. Parametre yok, dönüş yok.</summary>
    private static void Merhaba()
    {
        Console.WriteLine("Merhaba! Bu bir metot.");
    }

    /// <summary>Verilen isme selam verir.</summary>
    private static void Selamla(string ad)
    {
        Console.WriteLine($"Merhaba {ad}!");
    }

    /// <summary>Bir sayının karesini döndürür.</summary>
    private static int Kare(int sayi)
    {
        return sayi * sayi;
    }

    /// <summary>Negatif sayıda erken çıkış örneği.</summary>
    private static double Karekok(double sayi)
    {
        if (sayi < 0)
        {
            Console.WriteLine("  (negatif sayının karekökü alınamaz)");
            return 0;                  // erken çıkış: metot burada biter
        }
        return Math.Sqrt(sayi);
    }
}

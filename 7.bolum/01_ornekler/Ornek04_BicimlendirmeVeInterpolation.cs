using Egitim.Ortak;

namespace Bolum07.Ornekler;

/// <summary>
/// BİÇİMLENDİRME
/// =============
/// {değer,genişlik:biçim}
///   genişlik : pozitif → sağa, negatif → sola hizalar
///   biçim    : N (binlik), C (para), P (yüzde), D (tam sayı), 0.00 (sabit ondalık)
/// Tarih biçimleri: dd.MM.yyyy, HH:mm, MMMM
/// </summary>
internal static class Ornek04_BicimlendirmeVeInterpolation
{
    public static void Calistir()
    {
        Konsol.Baslik("Biçimlendirme");

        double fiyat = 1234.5;
        double oran = 0.856;
        int adet = 7;
        DateTime tarih = new DateTime(2026, 12, 6, 14, 30, 0);

        Console.WriteLine($"N2 (binlik)   : {fiyat:N2}");
        Console.WriteLine($"C2 (para)     : {fiyat:C2}");
        Console.WriteLine($"P0 (yüzde)    : {oran:P0}");
        Console.WriteLine($"P1            : {oran:P1}");
        Console.WriteLine($"D3 (sıfır dol): {adet:D3}");
        Console.WriteLine($"0.00          : {fiyat:0.00}");
        Console.WriteLine($"#.##          : {fiyat:#.##}");

        // Hizalama: 10 karakterlik alan
        Console.WriteLine();
        Console.WriteLine($"|{"Ürün",-12}|{"Fiyat",10}|");
        Console.WriteLine($"|{"Kalem",-12}|{15.5,10:0.00}|");
        Console.WriteLine($"|{"Defter",-12}|{42,10:0.00}|");

        // Tarih
        Console.WriteLine();
        Console.WriteLine($"dd.MM.yyyy    : {tarih:dd.MM.yyyy}");
        Console.WriteLine($"dd MMMM yyyy  : {tarih:dd MMMM yyyy}");
        Console.WriteLine($"HH:mm         : {tarih:HH:mm}");
        Console.WriteLine($"ToShortDate   : {tarih:ToShortDateString()}".Replace(":ToShortDateString()", ""));

        // Kültürden bağımsız biçim (dosya/CSV için önemli)
        Console.WriteLine($"Invariant     : {fiyat.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}");

        Console.WriteLine();
        Konsol.Bilgi("CSV/dosya yazarken InvariantCulture kullanın; yoksa 1.234,50 ile 1,234.50 karışır.");
        Konsol.Uyari("Sık hata: para birimini elle \"TL\" yazmak yerine kültür ayarını kullanmak daha esnektir.");
    }
}

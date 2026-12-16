using Egitim.Ortak;

namespace Bolum03.Ornekler;

/// <summary>
/// SABİTLER VE METİN BİÇİMLERİ
/// ===========================
/// const  : derleme anında sabitlenir, asla değişmez (matematiksel sabitler, limitler).
/// readonly: yalnızca tanımlandığı yerde veya yapıcı metotta atanır (Bölüm 10'da göreceğiz).
///
/// $@""  : hem @ (verbatim) hem $ (interpolation) → yolları okunur yazmanın en iyi yolu.
/// </summary>
internal static class Ornek05_Sabitler
{
    private const double PI = 3.14159;
    private const int MAKS_OGRENCI = 30;

    public static void Calistir()
    {
        Konsol.Baslik("Sabitler");

        // PI = 3.14;   // ← HATA (CS0131): sabit değiştirilemez. Amacı da bu.

        double yariCap = Konsol.OndalikOku("Dairenin yarıçapı", 2);
        double alan = PI * yariCap * yariCap;
        Console.WriteLine($"Alan = {alan:0.00} (PI sabiti {PI} kullanıldı)");
        Console.WriteLine($"Bir sınıfta en fazla {MAKS_OGRENCI} öğrenci olabilir.");

        // Metin biçimleri
        string klasor = "C:\\dersler\\csharp";      // kaçış karakterli
        string klasor2 = @"C:\dersler\csharp";      // verbatim
        string mesaj = $@"Dosya: {klasor2}\notlar.txt";
        Console.WriteLine(mesaj);

        // Biçimlendirme: {değer,genişlik:biçim}
        Console.WriteLine($"|{"Ad",-10}|{"Puan",6}|");
        Console.WriteLine($"|{"Ayşe",-10}|{95,6}|");
        Console.WriteLine($"|{"Mehmet",-10}|{78.5,6:0.0}|");

        Console.WriteLine();
        Konsol.Bilgi("const mu, değişken mi? Değer hiç değişmeyecekse const kullanın: niyetinizi kod okur.");
        Konsol.Uyari("Sık hata: döngü içinde değişecek bir değeri const yapmak → derleme hatası.");
    }
}

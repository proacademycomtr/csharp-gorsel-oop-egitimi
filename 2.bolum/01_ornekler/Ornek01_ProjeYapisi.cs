using Egitim.Ortak;

namespace Bolum02.Ornekler;

/// <summary>
/// SOLUTION → PROJE → NAMESPACE → SINIF
/// ====================================
/// Bir çantanın içinde defterler, defterin içinde bölümler, bölümün içinde sayfalar vardır:
///   Çanta     = Solution (.sln)      → bütün projeleri birlikte derler
///   Defter    = Proje (.csproj)      → tek bir çalıştırılabilir program veya kütüphane
///   Bölüm     = Namespace            → isim çakışmalarını önleyen adres
///   Sayfa     = Class                → kodun gerçekten yazıldığı yer
/// </summary>
internal static class Ornek01_ProjeYapisi
{
    public static void Calistir()
    {
        Konsol.Baslik("Proje yapısı");

        Console.WriteLine("Egitim.sln");
        Console.WriteLine(" └── 2.bolum/01_ornekler/Bolum02.Ornekler.csproj");
        Console.WriteLine("      ├── Program.cs            (giriş noktası)");
        Console.WriteLine("      ├── Ornek01_ProjeYapisi.cs");
        Console.WriteLine("      └── KontrolModeli.cs");

        // Aynı isimli iki sınıf farklı namespace'lerde çakışmadan yaşayabilir.
        // Bu iki sınıf NamespaceOrnegi.cs dosyasında tanımlıdır.
        var satis = new Okul.Satis.Sifre();
        var idari = new Okul.Idari.Sifre();

        Console.WriteLine();
        Console.WriteLine("Aynı isim, farklı namespace:");
        satis.Yaz();
        idari.Yaz();

        Konsol.Bilgi("Bu yüzden dosyanın en üstünde 'namespace ...' görürüz: aynı isimleri ayırır.");
        Konsol.Uyari("Sık hata: yeni dosyaya namespace yazmayı unutmak → sınıfı bulamazsınız (CS0246).");
    }
}

using Egitim.Ortak;

namespace Bolum10.Ornekler;

/// <summary>
/// STATİK ÜYELER VE THIS
/// =====================
/// static alan/metot: NESNEYE değil SINIFA aittir. Tek bir kopya vardır.
///   Personel.Sayac        → sınıf adıyla çağrılır
///   nesne.Selamla()       → nesneye ait metot
///
/// this: "bu nesne". İki işe yarar:
///   1) Parametre ile alanı ayırt etmek: this.ad = ad;
///   2) Metottan nesnenin kendisini döndürüp zincirleme yapmak.
/// </summary>
internal static class Ornek04_StatikUyelerVeThis
{
    public static void Calistir()
    {
        Konsol.Baslik("static ve this");

        var s1 = new Sayac("Birinci");
        var s2 = new Sayac("İkinci");

        Console.WriteLine($"{s1.Ad} → kendi sayacı: {s1.KendiSayaci}");
        Console.WriteLine($"{s2.Ad} → kendi sayacı: {s2.KendiSayaci}");

        s1.Artir(); s1.Artir();
        s2.Artir();

        Console.WriteLine($"s1 kendi: {s1.KendiSayaci}, s2 kendi: {s2.KendiSayaci}");
        Console.WriteLine($"ORTAK (static) sayaç: {Sayac.OrtakSayac}  ← tüm nesneler aynı sayacı paylaşır");

        // Zincirleme (fluent): this döndürmek
        Console.WriteLine();
        var yapici = new MetinYapici();
        string sonuc = yapici.Ekle("Merhaba").Ekle(" dünya").Ekle("!").Metin;
        Console.WriteLine(sonuc);

        // const vs static readonly
        Console.WriteLine($"Sabit PI (const): {Matematik.PI}");
        Console.WriteLine($"Başlangıç değeri (static readonly): {Matematik.BaslangicZamani:HH:mm:ss}");

        Console.WriteLine();
        Konsol.Bilgi("static üye: tüm nesneler için TEK kopya. Nesne sayacı için static, kişisel veri için normal alan.");
        Konsol.Uyari("Sık hata: static metottan normal alana erişmek → CS0120 (hangi nesne?).");
    }
}

internal class Sayac
{
    public static int OrtakSayac { get; private set; }   // tüm nesneler paylaşır

    public string Ad { get; }                             // nesneye özel
    public int KendiSayaci { get; private set; }          // nesneye özel

    public Sayac(string ad) => Ad = ad;

    public void Artir()
    {
        KendiSayaci++;
        OrtakSayac++;      // static alana nesne üzerinden değil, sınıf üzerinden erişmek daha okunur
    }
}

/// <summary>this döndürerek zincirleme (fluent API) örneği.</summary>
internal class MetinYapici
{
    private string _metin = "";

    public string Metin => _metin;

    public MetinYapici Ekle(string parca)
    {
        _metin += parca;
        return this;        // ← zincirlemenin sırrı
    }
}

internal static class Matematik
{
    public const double PI = 3.14159;                              // derleme anında sabit
    public static readonly DateTime BaslangicZamani = DateTime.Now; // sadece bir kez atanır
}

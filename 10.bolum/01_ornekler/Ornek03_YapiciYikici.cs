using Egitim.Ortak;

namespace Bolum10.Ornekler;

/// <summary>
/// YAPICI VE YIKICI METOTLAR
/// =========================
/// Yapıcı (constructor): adı sınıf adıyla aynı, dönüş tipi yok. `new` anında çalışır.
/// Yapıcı zincirleme: this(...) ile başka yapıcıyı çağırmak (tekrarı önler).
/// Yıkıcı/finalizer: nadiren gerekir; dosya/bağlantı gibi kaynaklar için `using` + Dispose tercih edilir.
/// </summary>
internal static class Ornek03_YapiciVeYikiciMetotlar
{
    public static void Calistir()
    {
        Konsol.Baslik("Yapıcı metotlar");

        var a = new Ogrenci("Ayşe");
        var b = new Ogrenci("Mehmet", 9);
        var c = new Ogrenci();

        Console.WriteLine($"a: {a.Ad}, sınıf {a.Sinif}");
        Console.WriteLine($"b: {b.Ad}, sınıf {b.Sinif}");
        Console.WriteLine($"c: {c.Ad}, sınıf {c.Sinif}  ← varsayılan yapıcı");

        // static sayaç: kaç nesne üretildi?
        Console.WriteLine($"Toplam üretilen öğrenci: {Ogrenci.UretilenSayisi}");

        // using: Dispose otomatik çağrılır (dosya, bağlantı gibi kaynaklar)
        Console.WriteLine();
        using (var kaynak = new GeciciKaynak("rapor.txt"))
        {
            kaynak.Kullan();
        }
        Console.WriteLine("using bloğu bitti → Dispose otomatik çağrıldı.");

        Console.WriteLine();
        Konsol.Bilgi("this(...) ile yapıcı zincirleme: varsayılan değerleri tek yerde tutar.");
        Konsol.Uyari("Sık hata: yapıcıya dönüş tipi yazmak (public void Ogrenci(...)) → artık yapıcı değil, metottur!");
    }
}

internal class Ogrenci
{
    public static int UretilenSayisi { get; private set; }

    public string Ad { get; set; }
    public int Sinif { get; set; }

    // 1) Varsayılan yapıcı → 3) parametreli yapıcıyı çağırır (zincirleme)
    public Ogrenci() : this("İsimsiz", 5) { }

    // 2) Sadece ad
    public Ogrenci(string ad) : this(ad, 5) { }

    // 3) Asıl yapıcı: tüm işi yapan yer
    public Ogrenci(string ad, int sinif)
    {
        Ad = ad;
        Sinif = sinif;
        UretilenSayisi++;
    }
}

/// <summary>Dispose deseni: kaynağı serbest bırakır.</summary>
internal class GeciciKaynak : IDisposable
{
    private readonly string _ad;

    public GeciciKaynak(string ad)
    {
        _ad = ad;
        Console.WriteLine($"  kaynak açıldı: {_ad}");
    }

    public void Kullan() => Console.WriteLine($"  kaynak kullanılıyor: {_ad}");

    public void Dispose() => Console.WriteLine($"  kaynak kapatıldı: {_ad}");
}

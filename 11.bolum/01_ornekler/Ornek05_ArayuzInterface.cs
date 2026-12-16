using Egitim.Ortak;

namespace Bolum11.Ornekler;

/// <summary>
/// ARAYÜZ (INTERFACE)
/// ==================
/// Arayüz bir SÖZLEŞMEDİR: "bu metotları sağlayacağım" der, kod içermez (klasik kullanım).
/// Bir sınıf birden çok arayüz uygulayabilir: class KrediKarti : IOdenebilir, IYazdirilabilir
///
/// Kalıtım "BİR ... dır" (Daire bir Şekil'dir),
/// Arayüz  " ... YAPABİLİR" (Kredi kartı ödenebilir, yazdırılabilir).
/// </summary>
internal static class Ornek05_ArayuzInterface
{
    public static void Calistir()
    {
        Konsol.Baslik("Arayüz");

        // Arayüz referansı: sadece sözleşmedeki üyeler görünür
        IOdenebilir[] odemeYollari =
        {
            new Nakit(),
            new KrediKarti("1234", 5000m),
            new Havale("TR12 0000")
        };

        decimal tutar = 750m;
        foreach (IOdenebilir yol in odemeYollari)
        {
            bool basarili = yol.Ode(tutar);
            Console.WriteLine($"{yol.Aciklama,-28} → {(basarili ? "onaylandı" : "reddedildi")} (kalan limit {yol.KalanLimit:N2})");
        }

        // Aynı nesne, iki farklı arayüzle iki farklı yetenek
        Console.WriteLine();
        var kart = new KrediKarti("9876", 1000m);
        IYazdirilabilir yazdirilabilir = kart;
        yazdirilabilir.Yazdir();

        // Arayüzler arasında geçiş: nesne destekliyor mu?
        foreach (IOdenebilir yol in odemeYollari)
            if (yol is IYazdirilabilir y)
                y.Yazdir();

        Console.WriteLine();
        Konsol.Bilgi("KrediKarti hem ödenebilir hem yazdırılabilir; Nakit sadece ödenebilir. Arayüz yetenek ekler.");
        Konsol.Uyari("Sık hata: arayüz üyesine gövde yazmaya çalışmak (klasik arayüzde olmaz) → CS0535/CS1061.");
        Konsol.Bilgi("Arayüzü 'ortak ata' gibi kullanın: farklı sınıflar aynı metotla çağrılabilir.");
    }
}

internal interface IOdenebilir
{
    string Aciklama { get; }
    decimal KalanLimit { get; }
    bool Ode(decimal tutar);
}

internal interface IYazdirilabilir
{
    void Yazdir();
}

internal class Nakit : IOdenebilir
{
    public string Aciklama => "Nakit";
    public decimal KalanLimit => decimal.MaxValue;
    public bool Ode(decimal tutar) => tutar > 0;      // nakit varsa öder
}

internal class KrediKarti : IOdenebilir, IYazdirilabilir
{
    private readonly string _sonDort;
    private decimal _limit;

    public KrediKarti(string kartNo, decimal limit)
    {
        _sonDort = kartNo.Length >= 4 ? kartNo[^4..] : kartNo;
        _limit = limit;
    }

    public string Aciklama => $"Kredi kartı ****{_sonDort}";
    public decimal KalanLimit => _limit;

    public bool Ode(decimal tutar)
    {
        if (tutar <= 0 || tutar > _limit) return false;
        _limit -= tutar;
        return true;
    }

    public void Yazdir() => Console.WriteLine($"  [fiş] {Aciklama} · kalan limit {_limit:N2}");
}

internal class Havale : IOdenebilir
{
    private readonly string _iban;
    public Havale(string iban) => _iban = iban.IbanGizle();

    public string Aciklama => $"Havale {_iban}";
    public decimal KalanLimit => decimal.MaxValue;
    public bool Ode(decimal tutar) => tutar > 0;
}

internal static class IbanUzantilari
{
    // Basit maskeleme: ilk 4 ve son 4 karakter kalsın
    public static string IbanGizle(this string iban) =>
        iban.Length <= 8 ? iban : iban[..4] + " **** " + iban[^4..];
}

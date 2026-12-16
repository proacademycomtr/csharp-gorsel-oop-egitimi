namespace Bolum12.MiniProje;

/// <summary>Kahve boyutu. Sayısal değerler çarpan sırasını da verir.</summary>
internal enum Boyut
{
    Kucuk = 1,
    Orta = 2,
    Buyuk = 3
}

/// <summary>Ekstralar bit olarak birleşir: Sut | Karamel gibi.</summary>
[Flags]
internal enum Ekstra
{
    Yok = 0,
    Sut = 1,
    Seker = 2,
    Buz = 4,
    Karamel = 8
}

/// <summary>Tüm fiyatlar tek yerde: menü değişince sadece burası güncellenir.</summary>
internal static class Fiyatlar
{
    public const decimal TabanKahve = 60m;

    public static decimal BoyutCarpani(Boyut boyut) => boyut switch
    {
        Boyut.Kucuk => 0.8m,
        Boyut.Orta => 1.0m,
        Boyut.Buyuk => 1.25m,
        _ => throw new ArgumentOutOfRangeException(nameof(boyut), boyut, "Bilinmeyen boyut.")
    };

    public static decimal EkstraUcreti(Ekstra ekstra) => ekstra switch
    {
        Ekstra.Sut => 8m,
        Ekstra.Seker => 2m,
        Ekstra.Buz => 1m,
        Ekstra.Karamel => 10m,
        Ekstra.Yok => 0m,
        _ => 0m      // birden çok bayrak: aşağıda tek tek toplanır
    };

    public static decimal EkstraToplami(Ekstra ekstra)
    {
        decimal toplam = 0;
        foreach (Ekstra e in Enum.GetValues<Ekstra>())
            if (e != Ekstra.Yok && ekstra.HasFlag(e))
                toplam += EkstraUcreti(e);
        return toplam;
    }
}

/// <summary>
/// Tek bir sipariş. readonly struct: sipariş alındıktan sonra değişmez,
/// böylece fiş ile ekrandaki bilgi asla tutarsız olmaz.
/// </summary>
internal readonly struct Siparis
{
    public Siparis(string kahve, Boyut boyut, Ekstra ekstra)
    {
        if (string.IsNullOrWhiteSpace(kahve))
            throw new ArgumentException("Kahve adı boş olamaz.");
        if (!Enum.IsDefined(boyut))
            throw new ArgumentException("Geçersiz boyut.");

        Kahve = kahve.Trim();
        Boyut = boyut;
        Ekstra = ekstra;
    }

    public string Kahve { get; }
    public Boyut Boyut { get; }
    public Ekstra Ekstra { get; }

    /// <summary>Ekranda Türkçe ad (enum adı ASCII'dir, çıktı kullanıcı içindir).</summary>
    public string BoyutAdi => Boyut switch
    {
        Boyut.Kucuk => "Küçük",
        Boyut.Orta => "Orta",
        Boyut.Buyuk => "Büyük",
        _ => Boyut.ToString()
    };

    public decimal Taban => Fiyatlar.TabanKahve * Fiyatlar.BoyutCarpani(Boyut);
    public decimal EkstraTutari => Fiyatlar.EkstraToplami(Ekstra);
    public decimal Fiyat => Taban + EkstraTutari;

    /// <summary>Fiş metni: boyut adı + ekstra listesi + hesap.</summary>
    public string Ozet()
    {
        string ekstraMetni = Ekstra == Ekstra.Yok ? "ekstrasız" : $"[{Ekstra}]";
        return $"{BoyutAdi} {Kahve}  {ekstraMetni}\n" +
               $"  {Fiyatlar.TabanKahve:N2} × {Fiyatlar.BoyutCarpani(Boyut):N2} + {EkstraTutari:N2} = {Fiyat:N2} TL";
    }
}

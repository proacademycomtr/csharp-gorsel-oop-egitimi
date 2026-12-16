namespace Bolum13.MiniProje;

// ---- Özel istisnalar: her iş kuralı ayrı tür ----
internal class KitapYokException : Exception
{
    public KitapYokException(string kitapAdi) : base($"Kitap bulunamadı: {kitapAdi}") => KitapAdi = kitapAdi;
    public string KitapAdi { get; }
}

internal class StokYokException : Exception
{
    public StokYokException(string kitapAdi) : base($"{kitapAdi} şu anda ödünçte (stok 0).") => KitapAdi = kitapAdi;
    public string KitapAdi { get; }
}

internal class CezaVarException : Exception
{
    public CezaVarException(decimal ceza) : base($"Önce {ceza:N2} TL cezayı ödeyin.") => Ceza = ceza;
    public decimal Ceza { get; }
}

internal class LimitAsildiException : Exception
{
    public LimitAsildiException(int limit) : base($"En fazla {limit} kitap ödünç alınabilir.") => Limit = limit;
    public int Limit { get; }
}

internal class Kitap
{
    public Kitap(string ad, int stok)
    {
        if (string.IsNullOrWhiteSpace(ad)) throw new ArgumentException("Kitap adı boş olamaz.");
        if (stok < 0) throw new ArgumentException("Stok negatif olamaz.");
        Ad = ad.Trim();
        Stok = stok;
    }

    public string Ad { get; }
    public int Stok { get; private set; }

    public void StokAzalt() => Stok--;
    public void StokArttir() => Stok++;
    public override string ToString() => $"{Ad,-18} stok: {Stok}";
}

internal class Uye
{
    private readonly List<string> _aldigiKitaplar = new();

    public Uye(int no, string ad, decimal cezaBorcu = 0)
    {
        No = no;
        Ad = ad;
        CezaBorcu = cezaBorcu;
    }

    public int No { get; }
    public string Ad { get; }
    public decimal CezaBorcu { get; private set; }
    public IReadOnlyList<string> AldigiKitaplar => _aldigiKitaplar;
    public int KitapSayisi => _aldigiKitaplar.Count;

    public void KitapAl(string ad) => _aldigiKitaplar.Add(ad);

    public bool KitapVer(string ad) => _aldigiKitaplar.Remove(ad);

    public override string ToString() =>
        $"{No}) {Ad,-10} kitap: {KitapSayisi} · ceza: {CezaBorcu:N2} TL";
}

internal class Kutuphane
{
    public const int OduncLimiti = 3;

    private readonly Dictionary<string, Kitap> _kitaplar = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<int, Uye> _uyeler = new();

    public void KitapEkle(Kitap kitap) => _kitaplar[kitap.Ad] = kitap;
    public void UyeEkle(Uye uye) => _uyeler[uye.No] = uye;

    public IEnumerable<Kitap> Kitaplar => _kitaplar.Values;
    public IEnumerable<Uye> Uyeler => _uyeler.Values;

    /// <summary>
    /// Ödünç verme: kurallar sırayla kontrol edilir (guard clause).
    /// Her ihlal kendi istisna türünü fırlatır; çağıran türe göre karar verir.
    /// </summary>
    public void OduncVer(int uyeNo, string kitapAdi)
    {
        if (!_uyeler.TryGetValue(uyeNo, out Uye uye))
            throw new ArgumentException($"Üye bulunamadı: {uyeNo}", nameof(uyeNo));

        if (!_kitaplar.TryGetValue(kitapAdi.Trim(), out Kitap kitap))
            throw new KitapYokException(kitapAdi);

        if (uye.CezaBorcu > 0)
            throw new CezaVarException(uye.CezaBorcu);

        if (uye.KitapSayisi >= OduncLimiti)
            throw new LimitAsildiException(OduncLimiti);

        if (kitap.Stok <= 0)
            throw new StokYokException(kitap.Ad);

        kitap.StokAzalt();
        uye.KitapAl(kitap.Ad);
    }

    public void IadeEt(int uyeNo, string kitapAdi)
    {
        if (!_uyeler.TryGetValue(uyeNo, out Uye uye))
            throw new ArgumentException($"Üye bulunamadı: {uyeNo}", nameof(uyeNo));

        if (!_kitaplar.TryGetValue(kitapAdi.Trim(), out Kitap kitap))
            throw new KitapYokException(kitapAdi);

        if (!uye.KitapVer(kitap.Ad))
            throw new InvalidOperationException($"{uye.Ad} bu kitabı ödünç almamış.");

        kitap.StokArttir();
    }

    public void Listele()
    {
        Console.WriteLine("Kitaplar:");
        foreach (Kitap k in _kitaplar.Values) Console.WriteLine($"  {k}");

        Console.WriteLine("Üyeler:");
        foreach (Uye u in _uyeler.Values) Console.WriteLine($"  {u}");
    }
}

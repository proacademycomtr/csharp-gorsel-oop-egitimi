namespace Bolum10.MiniProje;

/// <summary>Tek bir hesap işlemini temsil eder (salt okunur küçük kayıt).</summary>
internal record Islem(DateTime Zaman, string Tur, decimal Tutar, decimal SonrakiBakiye);

/// <summary>
/// BANKA HESABI — Mini projenin kalbi.
/// Tüm kurallar burada; arayüz (konsol veya form) sadece bu metotları çağırır.
/// </summary>
internal class BankaHesabi
{
    private readonly List<Islem> _gecmis = new();
    private decimal _bakiye;

    public BankaHesabi(string sahip, decimal acilisBakiyesi = 0)
    {
        if (string.IsNullOrWhiteSpace(sahip))
            throw new ArgumentException("Hesap sahibi boş olamaz.");
        if (acilisBakiyesi < 0)
            throw new ArgumentException("Açılış bakiyesi negatif olamaz.");

        Sahip = sahip.Trim();
        _bakiye = acilisBakiyesi;
        if (acilisBakiyesi > 0) Kaydet("Açılış", acilisBakiyesi);
    }

    public string Sahip { get; }

    // Dışarıdan okunur, yazılamaz: kuralı sınıf korur.
    public decimal Bakiye => _bakiye;

    public IReadOnlyList<Islem> Gecmis => _gecmis;

    public int IslemSayisi => _gecmis.Count;

    public void ParaYatir(decimal tutar)
    {
        if (tutar <= 0)
            throw new ArgumentException("Yatırılan tutar 0'dan büyük olmalı.");

        _bakiye += tutar;
        Kaydet("Yatırma", tutar);
    }

    public void ParaCek(decimal tutar)
    {
        if (tutar <= 0)
            throw new ArgumentException("Çekilen tutar 0'dan büyük olmalı.");
        if (tutar > _bakiye)
            throw new InvalidOperationException($"Yetersiz bakiye. Kullanılabilir: {_bakiye:N2} TL");

        _bakiye -= tutar;
        Kaydet("Çekme", -tutar);
    }

    public void GecmisiYazdir()
    {
        Console.WriteLine($"--- {Sahip} · işlem geçmişi ({_gecmis.Count} kayıt) ---");
        if (_gecmis.Count == 0)
        {
            Console.WriteLine("  (henüz işlem yok)");
            return;
        }

        foreach (Islem i in _gecmis)
            Console.WriteLine($"  {i.Zaman:dd.MM HH:mm}  {i.Tur,-8} {i.Tutar,12:N2}  → {i.SonrakiBakiye,12:N2}");
    }

    public string Ozet() =>
        $"{Sahip}: {_bakiye:N2} TL · {_gecmis.Count} işlem · son işlem " +
        (_gecmis.Count == 0 ? "yok" : _gecmis[^1].Zaman.ToString("HH:mm"));

    // Tek kayıt noktası: her değişiklik buradan geçer → geçmiş asla atlanmaz.
    private void Kaydet(string tur, decimal tutar) =>
        _gecmis.Add(new Islem(DateTime.Now, tur, tutar, _bakiye));
}

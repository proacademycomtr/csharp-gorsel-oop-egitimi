using System.Globalization;
using System.Text;

namespace Bolum14.MiniProje;

internal enum RuhHali
{
    Mutlu,
    Normal,
    Uzgun,
    Heyecanli
}

internal class GunlukKaydi
{
    public GunlukKaydi(int id, DateTime tarih, RuhHali ruhHali, string metin)
    {
        Id = id;
        Tarih = tarih;
        RuhHali = ruhHali;
        Metin = metin;
    }

    public int Id { get; }
    public DateTime Tarih { get; }
    public RuhHali RuhHali { get; }
    public string Metin { get; }

    public string RuhHaliAdi => RuhHali switch
    {
        RuhHali.Mutlu => "Mutlu",
        RuhHali.Normal => "Normal",
        RuhHali.Uzgun => "Üzgün",
        RuhHali.Heyecanli => "Heyecanlı",
        _ => RuhHali.ToString()
    };

    public override string ToString() =>
        $"#{Id,-3} {Tarih:dd.MM.yyyy HH:mm}  {RuhHaliAdi,-10} {Metin}";
}

/// <summary>
/// Günlüğün tüm iş mantığı + kalıcılık. Arayüz (konsol) sadece bu metotları çağırır.
/// </summary>
internal class Gunluk
{
    private const string Ayrac = "|";
    private const string TarihBicimi = "dd.MM.yyyy HH:mm";

    private readonly List<GunlukKaydi> _kayitlar = new();
    private readonly string _dosyaYolu;
    private int _sonId;

    public Gunluk(string dosyaYolu)
    {
        _dosyaYolu = dosyaYolu;
        string klasor = Path.GetDirectoryName(dosyaYolu);
        if (!string.IsNullOrEmpty(klasor)) Directory.CreateDirectory(klasor);
    }

    public int Adet => _kayitlar.Count;
    public IReadOnlyList<GunlukKaydi> Kayitlar => _kayitlar;

    public GunlukKaydi Ekle(string metin, RuhHali ruhHali)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new ArgumentException("Günlük metni boş olamaz.", nameof(metin));

        var kayit = new GunlukKaydi(++_sonId, DateTime.Now, ruhHali, metin.Trim());
        _kayitlar.Add(kayit);
        return kayit;
    }

    public bool Sil(int id)
    {
        GunlukKaydi kayit = _kayitlar.FirstOrDefault(k => k.Id == id);
        return kayit != null && _kayitlar.Remove(kayit);
    }

    public List<GunlukKaydi> Ara(string kelime)
    {
        if (string.IsNullOrWhiteSpace(kelime)) return new List<GunlukKaydi>();

        return _kayitlar
            .Where(k => k.Metin.Contains(kelime, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(k => k.Tarih)
            .ToList();
    }

    public void Listele()
    {
        Console.WriteLine($"--- Günlük ({Adet} kayıt) ---");
        if (Adet == 0)
        {
            Console.WriteLine("  (henüz kayıt yok)");
            return;
        }

        foreach (GunlukKaydi k in _kayitlar.OrderByDescending(k => k.Tarih))
            Console.WriteLine(k);
    }

    public string Istatistik()
    {
        if (Adet == 0) return "Henüz kayıt yok.";

        string enSik = _kayitlar.GroupBy(k => k.RuhHali)
                                .OrderByDescending(g => g.Count())
                                .First().Key.ToString();

        int farkliGun = _kayitlar.Select(k => k.Tarih.Date).Distinct().Count();

        return $"{Adet} kayıt · en sık ruh hali: {enSik} · {farkliGun} farklı gün";
    }

    /// <summary>Kayıtları dosyaya yazar. Metin içindeki ayraç temizlenir ki format bozulmasın.</summary>
    public void Kaydet()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Id{Ayrac}Tarih{Ayrac}RuhHali{Ayrac}Metin");

        foreach (GunlukKaydi k in _kayitlar)
        {
            string temizMetin = k.Metin.Replace(Ayrac, "/").Replace("\r", " ").Replace("\n", " ");
            sb.AppendLine($"{k.Id}{Ayrac}{k.Tarih.ToString(TarihBicimi)}{Ayrac}{k.RuhHali}{Ayrac}{temizMetin}");
        }

        File.WriteAllText(_dosyaYolu, sb.ToString(), Encoding.UTF8);
    }

    /// <summary>Dosyadan yükler; bozuk satırları atlar ve kaç satırın atlandığını döndürür.</summary>
    public int Yukle()
    {
        if (!File.Exists(_dosyaYolu)) return 0;

        _kayitlar.Clear();
        _sonId = 0;
        int atlanan = 0;
        string[] satirlar = File.ReadAllLines(_dosyaYolu, Encoding.UTF8);

        for (int i = 1; i < satirlar.Length; i++)   // 0 = başlık
        {
            if (string.IsNullOrWhiteSpace(satirlar[i])) continue;

            string[] p = satirlar[i].Split(Ayrac);

            // Her alan ayrı ayrı doğrulanır: kısa devre (&&/||) yüzünden
            // out değişkenlerinin atanmaması sorununu böylece önleriz.
            if (p.Length != 4) { atlanan++; continue; }
            if (!int.TryParse(p[0], out int id)) { atlanan++; continue; }
            if (!DateTime.TryParseExact(p[1], TarihBicimi, CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out DateTime tarih)) { atlanan++; continue; }
            if (!Enum.TryParse(p[2], out RuhHali ruh)) { atlanan++; continue; }

            _kayitlar.Add(new GunlukKaydi(id, tarih, ruh, p[3]));
            _sonId = Math.Max(_sonId, id);
        }

        return atlanan;
    }
}

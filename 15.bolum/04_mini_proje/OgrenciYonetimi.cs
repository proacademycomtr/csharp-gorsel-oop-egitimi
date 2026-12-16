using System.Globalization;
using System.Text;

namespace Bolum15.MiniProje;

/// <summary>
/// CRUD + sorgular + kalıcılık. Anahtar → öğrenci eşlemesi için Dictionary kullanır:
/// numarayla arama O(1)'dir ve numara benzersizliği doğal olarak korunur.
/// </summary>
internal class OgrenciYonetimi
{
    private const string TarihSizBaslik = "No;Ad;Soyad;Notlar";
    private readonly Dictionary<int, Ogrenci> _ogrenciler = new();
    private readonly string _dosyaYolu;

    public OgrenciYonetimi(string dosyaYolu)
    {
        _dosyaYolu = dosyaYolu;
        string klasor = Path.GetDirectoryName(dosyaYolu);
        if (!string.IsNullOrEmpty(klasor)) Directory.CreateDirectory(klasor);
    }

    public int Adet => _ogrenciler.Count;

    public void Ekle(int no, string ad, string soyad)
    {
        if (_ogrenciler.ContainsKey(no)) throw new TekrarlananNoException(no);
        _ogrenciler[no] = new Ogrenci(no, ad, soyad);
    }

    public Ogrenci Bul(int no) =>
        _ogrenciler.TryGetValue(no, out Ogrenci o) ? o : throw new OgrenciYokException(no);

    public void Sil(int no)
    {
        if (!_ogrenciler.Remove(no)) throw new OgrenciYokException(no);
    }

    public void NotEkle(int no, int not) => Bul(no).NotEkle(not);

    public void Guncelle(int no, string ad, string soyad) => Bul(no).AdGuncelle(ad, soyad);

    public IEnumerable<Ogrenci> Tumu => _ogrenciler.Values;

    public List<Ogrenci> Sirali() =>
        _ogrenciler.Values.OrderByDescending(o => o.Ortalama).ThenBy(o => o.No).ToList();

    public List<Ogrenci> Ara(string kelime)
    {
        if (string.IsNullOrWhiteSpace(kelime)) return new List<Ogrenci>();
        return _ogrenciler.Values
            .Where(o => o.TamAd.Contains(kelime.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderBy(o => o.No)
            .ToList();
    }

    public void Listele(IEnumerable<Ogrenci> liste = null)
    {
        var secili = (liste ?? _ogrenciler.Values.OrderBy(o => o.No)).ToList();
        Console.WriteLine($"--- Öğrenciler ({secili.Count}) ---");
        if (secili.Count == 0) { Console.WriteLine("  (kayıt yok)"); return; }
        foreach (Ogrenci o in secili) Console.WriteLine("  " + o);
    }

    public string Istatistik()
    {
        if (Adet == 0) return "Henüz öğrenci yok.";

        var notuOlanlar = _ogrenciler.Values.Where(o => o.NotuVarMi).ToList();
        if (notuOlanlar.Count == 0) return $"{Adet} öğrenci · henüz not girilmemiş.";

        double genelOrtalama = notuOlanlar.Average(o => o.Ortalama);
        int gecen = notuOlanlar.Count(o => o.GectiMi);
        Ogrenci enIyi = notuOlanlar.OrderByDescending(o => o.Ortalama).First();

        return $"{Adet} öğrenci · notu olan {notuOlanlar.Count} · sınıf ortalaması {genelOrtalama:N1} · " +
               $"geçen {gecen} · en başarılı {enIyi.TamAd} ({enIyi.Ortalama:N1})";
    }

    /// <summary>CSV: No;Ad;Soyad;80,90,75 — notlar virgülle.</summary>
    public void Kaydet()
    {
        var sb = new StringBuilder();
        sb.AppendLine(TarihSizBaslik);

        foreach (Ogrenci o in _ogrenciler.Values.OrderBy(o => o.No))
        {
            string notlar = string.Join(",", o.Notlar);
            sb.AppendLine($"{o.No};{o.Ad};{o.Soyad};{notlar}");
        }

        File.WriteAllText(_dosyaYolu, sb.ToString(), Encoding.UTF8);
    }

    /// <summary>Dosyayı okur; bozuk satırları atlar ve sayısını döndürür.</summary>
    public int Yukle()
    {
        if (!File.Exists(_dosyaYolu)) return 0;

        _ogrenciler.Clear();
        int atlanan = 0;
        string[] satirlar = File.ReadAllLines(_dosyaYolu, Encoding.UTF8);

        for (int i = 1; i < satirlar.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(satirlar[i])) continue;

            string[] p = satirlar[i].Split(';');
            if (p.Length != 4) { atlanan++; continue; }
            if (!int.TryParse(p[0], out int no) || no <= 0) { atlanan++; continue; }
            if (string.IsNullOrWhiteSpace(p[1]) || string.IsNullOrWhiteSpace(p[2])) { atlanan++; continue; }

            var notlar = new List<int>();
            bool notlarGecerli = true;
            if (!string.IsNullOrWhiteSpace(p[3]))
            {
                foreach (string parca in p[3].Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (int.TryParse(parca, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n)
                        && n >= 0 && n <= 100)
                        notlar.Add(n);
                    else
                        notlarGecerli = false;
                }
            }

            if (!notlarGecerli) { atlanan++; continue; }
            if (_ogrenciler.ContainsKey(no)) { atlanan++; continue; }   // çift kayıt

            var ogrenci = new Ogrenci(no, p[1], p[2]);
            ogrenci.NotlariYukle(notlar);
            _ogrenciler[no] = ogrenci;
        }

        return atlanan;
    }
}

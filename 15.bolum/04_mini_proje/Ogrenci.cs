namespace Bolum15.MiniProje;

internal class OgrenciYokException : Exception
{
    public OgrenciYokException(int no) : base($"Öğrenci bulunamadı: {no}") => No = no;
    public int No { get; }
}

internal class TekrarlananNoException : Exception
{
    public TekrarlananNoException(int no) : base($"Bu numara zaten kayıtlı: {no}") => No = no;
    public int No { get; }
}

/// <summary>
/// Öğrenci: tüm kurallar sınıfın içinde. Notlar dışarıdan sadece okunur,
/// ekleme yalnızca NotEkle ile (doğrulamalı) yapılır.
/// </summary>
internal class Ogrenci
{
    public const int GecmeNotu = 50;

    private readonly List<int> _notlar = new();

    public Ogrenci(int no, string ad, string soyad)
    {
        if (no <= 0) throw new ArgumentException("Öğrenci numarası pozitif olmalı.", nameof(no));
        if (string.IsNullOrWhiteSpace(ad)) throw new ArgumentException("Ad boş olamaz.", nameof(ad));
        if (string.IsNullOrWhiteSpace(soyad)) throw new ArgumentException("Soyad boş olamaz.", nameof(soyad));

        No = no;
        Ad = ad.Trim();
        Soyad = soyad.Trim();
    }

    public int No { get; }
    public string Ad { get; private set; }
    public string Soyad { get; private set; }

    public IReadOnlyList<int> Notlar => _notlar;
    public int NotSayisi => _notlar.Count;
    public bool NotuVarMi => _notlar.Count > 0;

    public double Ortalama => _notlar.Count == 0 ? 0 : _notlar.Average();
    public bool GectiMi => NotuVarMi && Ortalama >= GecmeNotu;

    public string TamAd => $"{Ad} {Soyad}";

    public void AdGuncelle(string ad, string soyad)
    {
        if (string.IsNullOrWhiteSpace(ad)) throw new ArgumentException("Ad boş olamaz.", nameof(ad));
        if (string.IsNullOrWhiteSpace(soyad)) throw new ArgumentException("Soyad boş olamaz.", nameof(soyad));
        Ad = ad.Trim();
        Soyad = soyad.Trim();
    }

    public void NotEkle(int not)
    {
        if (not < 0 || not > 100)
            throw new ArgumentOutOfRangeException(nameof(not), $"Not 0-100 arasında olmalı (gelen: {not}).");
        _notlar.Add(not);
    }

    /// <summary>CSV'den gelen not listesini tek seferde yükler (doğrulamalı).</summary>
    public void NotlariYukle(IEnumerable<int> notlar)
    {
        _notlar.Clear();
        foreach (int n in notlar) NotEkle(n);
    }

    public override string ToString()
    {
        string ortalama = NotuVarMi ? $"{Ortalama,6:N1}" : "  ---";
        return $"{No,-5} {TamAd,-22} {NotSayisi,2} not  ort: {ortalama}  {(GectiMi ? "GEÇTİ" : "kaldı")}";
    }
}

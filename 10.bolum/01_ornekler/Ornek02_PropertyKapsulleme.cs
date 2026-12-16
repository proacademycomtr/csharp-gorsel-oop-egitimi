using Egitim.Ortak;

namespace Bolum10.Ornekler;

/// <summary>
/// KAPSÜLLEME (ENCAPSULATION)
/// ==========================
/// Veri `private` alanda saklanır; dışarıya `property` ile açılır.
/// `set` içinde kural kontrol edilir → nesne asla geçersiz duruma düşmez.
///
/// Bu, Bölüm 10'un en önemli fikridir: "Nesne kendi kuralını korur."
/// </summary>
internal static class Ornek02_PropertyIleKapsulleme
{
    public static void Calistir()
    {
        Konsol.Baslik("Kapsülleme");

        var p = new Personel2("Ayşe", 28);
        Console.WriteLine($"{p.Ad}, {p.Yas}");
        Console.WriteLine($"Etiket (salt okunur): {p.Etiket}");
        Console.WriteLine($"Reşit mi? {p.ResitMi}");

        // 1) Geçerli değişiklik
        p.Yas = 30;
        Console.WriteLine($"Yeni yaş: {p.Yas}");

        // 2) Geçersiz değer: set içindeki kural devreye girer
        try
        {
            p.Yas = -5;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Reddedildi: {ex.Message}");
        }

        try
        {
            p.Ad = "   ";
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Reddedildi: {ex.Message}");
        }

        Console.WriteLine($"Nesne hâlâ geçerli: {p.Ad}, {p.Yas}");

        Console.WriteLine();
        Konsol.Bilgi("Kural tek yerde: yaş kontrolü 10 farklı yerden değil, sadece set içinde.");
        Konsol.Uyari("Sık hata: property setter içinde 'Ad = value' yazmak → kendini sonsuz çağırır. '_ad = value' kullanın.");
        Konsol.Bilgi("İstisna (exception) konusu Bölüm 13'te ayrıntılı; şimdilik 'hatayı bildirme' yolu.");
    }
}

internal class Personel2
{
    private string _ad;
    private int _yas;

    public Personel2(string ad, int yas)
    {
        // Doğrulamayı atlamamak için property üzerinden atıyoruz.
        Ad = ad;
        Yas = yas;
    }

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ad boş olamaz.");
            _ad = value.Trim();
        }
    }

    public int Yas
    {
        get => _yas;
        set
        {
            if (value < 0 || value > 120)
                throw new ArgumentException($"Yaş 0-120 arasında olmalı (gelen: {value}).");
            _yas = value;
        }
    }

    // Hesaplanan, salt okunur özellik
    public bool ResitMi => _yas >= 18;

    // Salt okunur metin
    public string Etiket => $"Personel: {_ad} ({_yas})";
}

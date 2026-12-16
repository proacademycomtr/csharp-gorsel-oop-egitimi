using Egitim.Ortak;

namespace Bolum13.Ornekler;

/// <summary>
/// İŞ KURALI DOĞRULAMA
/// ===================
/// İki araç:
///   1) Guard clause (koruma bloğu): geçersiz durumda hemen istisna fırlat, devam etme.
///   2) TryX deseni: "başarılı mı?" döndür, hatayı istisna yerine mesajla bildir.
///
/// Hangisi? Beklenen kullanıcı hataları → Try deseni. Programcı/iş kuralı ihlali → istisna.
/// </summary>
internal static class Ornek05_IsKuraliDogrulama
{
    public static void Calistir()
    {
        Konsol.Baslik("İş kuralı doğrulama");

        // 1) Guard clause: metot başında kuralları sırala
        Console.WriteLine("1) Guard clause:");
        foreach (string ad in new[] { "Ayşe", "  ", "" })
        {
            try
            {
                Console.WriteLine($"  '{ad}' → {KullaniciOlustur(ad, 20).Ad}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"  '{ad}' → {ex.Message}");
            }
        }

        // 2) Try deseni: istisna fırlatmadan sonuç
        Console.WriteLine();
        Console.WriteLine("2) Try deseni:");
        foreach (string metin in new[] { "42", "-7", "abc", "0" })
        {
            if (YasDogrula(metin, out int yas, out string hata))
                Console.WriteLine($"  '{metin}' → geçerli yaş: {yas}");
            else
                Console.WriteLine($"  '{metin}' → geçersiz: {hata}");
        }

        // 3) İstisna fırlatmadan önce: gerçekten istisna mı?
        Console.WriteLine();
        Console.WriteLine("3) Karar:");
        Console.WriteLine("  Kullanıcı yanlış yazdı → beklenen, TryX ile bildir.");
        Console.WriteLine("  Metoda null geçildi   → programcı hatası, istisna.");

        Console.WriteLine();
        Konsol.Bilgi("Guard clause: 'if (gecersiz) throw ...' → metodun geri kalanı temiz kalır, iç içe if azalır.");
        Konsol.Uyari("Sık hata: doğrulamayı unutup NullReferenceException ile karşılaşmak. Girişte kontrol edin.");
        Konsol.Bilgi("ArgumentNullException.ThrowIfNull(x) (.NET 6+) kısa ve standart bir guard'dır.");
    }

    private static Kullanici KullaniciOlustur(string ad, int yas)
    {
        if (string.IsNullOrWhiteSpace(ad)) throw new ArgumentException("Ad boş olamaz.", nameof(ad));
        if (yas < 0 || yas > 120) throw new ArgumentOutOfRangeException(nameof(yas), "Yaş 0-120 olmalı.");
        return new Kullanici(ad.Trim(), yas);
    }

    /// <summary>TryX deseni: istisna yok, sonuç + hata mesajı var.</summary>
    private static bool YasDogrula(string metin, out int yas, out string hata)
    {
        yas = 0;
        hata = null;

        if (!int.TryParse(metin, out int deger))
        {
            hata = "sayı değil";
            return false;
        }
        if (deger < 0 || deger > 120)
        {
            hata = "0-120 aralığında olmalı";
            return false;
        }

        yas = deger;
        return true;
    }
}

internal class Kullanici
{
    public Kullanici(string ad, int yas)
    {
        Ad = ad;
        Yas = yas;
    }

    public string Ad { get; }
    public int Yas { get; }
}

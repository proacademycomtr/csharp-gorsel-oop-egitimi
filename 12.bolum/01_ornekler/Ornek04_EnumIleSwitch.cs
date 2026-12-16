using Egitim.Ortak;

namespace Bolum12.Ornekler;

/// <summary>
/// ENUM + SWITCH
/// =============
/// enum'u switch ile kullanmak, "duruma göre davranış" için en okunur yoldur.
/// switch expression (C# 8+) kısa ve ifadeseldir; derleyici eksik durumu uyarır.
///
/// İpucu: switch içinde `_` yerine tüm durumları yazarsanız yeni bir enum değeri
/// eklendiğinde derleyici sizi uyarır (CS8509) — bu bir güvenlik ağıdır.
/// </summary>
internal static class Ornek04_EnumIleSwitch
{
    public static void Calistir()
    {
        Konsol.Baslik("enum ile switch");

        foreach (SiparisDurumu durum in Enum.GetValues<SiparisDurumu>())
            Console.WriteLine($"{durum,-12} → {Mesaj(durum)}");

        Console.WriteLine();
        // Sipariş akışı: durum geçişleri
        var akis = new[] { SiparisDurumu.Yeni, SiparisDurumu.Hazirlaniyor, SiparisDurumu.Kargoda, SiparisDurumu.TeslimEdildi };
        foreach (SiparisDurumu d in akis)
            Console.WriteLine($"  {d} → {Ikon(d)} {Mesaj(d)}");

        // Geçersiz durum: savunmacı kod
        Console.WriteLine();
        try
        {
            Console.WriteLine(Mesaj((SiparisDurumu)42));
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Beklenen hata: {ex.Message}");
        }

        Console.WriteLine();
        Konsol.Bilgi("switch expression, enum değerini davranışa çevirir; her durum tek satırda okunur.");
        Konsol.Uyari("Sık hata: `default` yerine `_` yazıp yeni değerleri sessizce yutmak. Bilinmeyen durumda istisna fırlatın.");
    }

    private static string Mesaj(SiparisDurumu durum) => durum switch
    {
        SiparisDurumu.Yeni => "Sipariş alındı, onay bekliyor.",
        SiparisDurumu.Hazirlaniyor => "Mutfağımız hazırlıyor.",
        SiparisDurumu.Kargoda => "Kurye yolda.",
        SiparisDurumu.TeslimEdildi => "Teslim edildi, afiyet olsun!",
        SiparisDurumu.Iptal => "Sipariş iptal edildi.",
        _ => throw new ArgumentOutOfRangeException(nameof(durum), durum, "Bilinmeyen sipariş durumu.")
    };

    private static string Ikon(SiparisDurumu durum) => durum switch
    {
        SiparisDurumu.Yeni => "🆕",
        SiparisDurumu.Hazirlaniyor => "👩‍🍳",
        SiparisDurumu.Kargoda => "🛵",
        SiparisDurumu.TeslimEdildi => "✅",
        _ => "❌"
    };
}

internal enum SiparisDurumu
{
    Yeni,
    Hazirlaniyor,
    Kargoda,
    TeslimEdildi,
    Iptal
}

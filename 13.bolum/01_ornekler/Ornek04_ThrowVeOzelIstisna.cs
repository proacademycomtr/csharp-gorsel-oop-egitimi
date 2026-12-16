using Egitim.Ortak;

namespace Bolum13.Ornekler;

/// <summary>
/// THROW VE ÖZEL İSTİSNA
/// =====================
/// Kendi istisnanız, hatayı "tür" olarak ayırt etmenizi sağlar; mesaj metnine bakmak gerekmez.
/// Exception'dan türetin; sonunda "Exception" eki kullanın; en az 3 yapıcı yazın.
/// InnerException: alttaki gerçek hatayı kaybetmeden sarmalar.
/// </summary>
internal static class Ornek04_ThrowVeOzelIstisna
{
    public static void Calistir()
    {
        Konsol.Baslik("throw ve özel istisna");

        var hesap = new Hesap("Ayşe", 500m);

        try
        {
            hesap.ParaCek(800m);
        }
        catch (YetersizBakiyeException ex)
        {
            Console.WriteLine($"İş kuralı hatası: {ex.Message}");
            Console.WriteLine($"  eksik: {ex.Eksik:N2} TL · bakiye: {ex.MevcutBakiye:N2} TL");
        }

        // Tür bazlı yakalama: genel catch'ten ÖNCE
        Console.WriteLine();
        try
        {
            hesap.ParaCek(-5m);
        }
        catch (YetersizBakiyeException)
        {
            Console.WriteLine("buraya gelmez");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"girdi hatası: {ex.Message} (parametre: {ex.ParamName})");
        }

        // InnerException: düşük seviye hatayı sarmalamak
        Console.WriteLine();
        try
        {
            VeriOku("bozuk-veri");
        }
        catch (VeriOkumaException ex)
        {
            Console.WriteLine($"sarmalanmış hata: {ex.Message}");
            Console.WriteLine($"  iç hata: {ex.InnerException?.GetType().Name} → {ex.InnerException?.Message}");
        }

        Console.WriteLine();
        Konsol.Bilgi("Özel istisna = anlamlı tür. Çağıran taraf 'catch (YetersizBakiyeException)' ile ayırt eder.");
        Konsol.Uyari("Sık hata: her hata için yeni istisna türetmek. Gerçekten farklı ele alınacaksa türetin.");
        Konsol.Bilgi("İstisna mesajı kullanıcıya gösterilecekse sade ve Türkçe olmalı; teknik ayrıntı log'a.");
    }

    private static void VeriOku(string veri)
    {
        try
        {
            int sayi = int.Parse(veri);           // FormatException
            Console.WriteLine(sayi);
        }
        catch (FormatException ex)
        {
            // Alt hatayı kaybetmeden, anlamlı bir üst hataya sar.
            throw new VeriOkumaException("Kayıt okunamadı, veri bozuk olabilir.", ex);
        }
    }
}

internal class Hesap
{
    private decimal _bakiye;

    public Hesap(string sahip, decimal bakiye)
    {
        Sahip = sahip;
        _bakiye = bakiye;
    }

    public string Sahip { get; }
    public decimal Bakiye => _bakiye;

    public void ParaCek(decimal tutar)
    {
        if (tutar <= 0)
            throw new ArgumentException("Tutar 0'dan büyük olmalı.", nameof(tutar));
        if (tutar > _bakiye)
            throw new YetersizBakiyeException(tutar - _bakiye, _bakiye);

        _bakiye -= tutar;
    }
}

/// <summary>İş kuralı: bakiye yetersiz. Ek bilgi taşır (eksik tutar, mevcut bakiye).</summary>
internal class YetersizBakiyeException : Exception
{
    public YetersizBakiyeException(decimal eksik, decimal mevcutBakiye)
        : base($"Yetersiz bakiye. {eksik:N2} TL daha gerekiyor.")
    {
        Eksik = eksik;
        MevcutBakiye = mevcutBakiye;
    }

    public decimal Eksik { get; }
    public decimal MevcutBakiye { get; }
}

/// <summary>Veri okuma katmanı hatası; iç hatayı korur.</summary>
internal class VeriOkumaException : Exception
{
    public VeriOkumaException(string mesaj, Exception inner) : base(mesaj, inner) { }
}

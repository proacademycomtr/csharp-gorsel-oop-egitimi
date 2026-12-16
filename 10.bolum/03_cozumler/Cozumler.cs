using Egitim.Ortak;

namespace Bolum10.Cozumler;

/// <summary>
/// ÇÖZÜMLER — "Neden böyle yapıldı?" notlarıyla.
/// </summary>
internal static class Cozumler
{
    public static void Cozum1()
    {
        Konsol.Baslik("Çözüm 1 - Hesap sınıfı");
        var hesap = new BankaHesabi("Ayşe", 1000m);
        Console.WriteLine($"Sahip: {hesap.Sahip} | Bakiye: {hesap.Bakiye:N2} TL");

        Konsol.Bilgi("decimal seçildi: 0.1 + 0.2 gibi yuvarlama hataları parada kabul edilemez.");
        Konsol.Bilgi("Bakiye'nin set'i private: dışarıdan 'hesap.Bakiye = 0' yazılamaz.");
    }

    public static void Cozum2()
    {
        Konsol.Baslik("Çözüm 2 - Para çekme");
        var hesap = new BankaHesabi("Ayşe", 1000m);

        hesap.ParaCek(300m);
        Console.WriteLine($"300 TL çekildi → bakiye {hesap.Bakiye:N2}");

        try
        {
            hesap.ParaCek(1500m);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Reddedildi: {ex.Message} (bakiye {hesap.Bakiye:N2})");
        }

        try
        {
            hesap.ParaCek(-50m);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Reddedildi: {ex.Message}");
        }

        Konsol.Bilgi("İki farklı hata tipi: 'yanlış giriş' (ArgumentException) ve 'kural ihlali' (InvalidOperationException).");
        Konsol.Uyari("Bakiye kontrolünü metoda değil arayüze bırakmak klasik hatadır: başka bir ekran kuralı atlar.");
    }

    public static void Cozum3()
    {
        Konsol.Baslik("Çözüm 3 - İşlem geçmişi");
        var hesap = new BankaHesabi("Mehmet", 500m);
        hesap.ParaYatir(250m);
        hesap.ParaCek(100m);
        hesap.ParaYatir(75.5m);
        hesap.GecmisiYazdir();
        Console.WriteLine($"Güncel bakiye: {hesap.Bakiye:N2} TL");
        Konsol.Bilgi("Geçmiş, sınıfın içinde tutulduğu için dışarıdan bozulamaz; sadece okunur.");
    }

    public static void Cozum4()
    {
        Konsol.Baslik("Çözüm 4 - Kapsülleme karşılaştırması");
        Console.WriteLine("A) public decimal Bakiye → hesap.Bakiye = -999999 yazılabilir. Kural yok, veri bozulur.");
        Console.WriteLine("B) public decimal Bakiye { get; private set; } → sadece sınıf içi metotlar değiştirir.");
        Console.WriteLine("Sonuç: B, nesnenin 'her zaman geçerli' kalmasını garanti eder (invariant korunur).");
        Konsol.Bilgi("Kapsülleme = veriyi saklamak değil, veriye ERİŞİM KURALI koymaktır.");
    }
}

/// <summary>Alıştırmaların hedef sınıfı: tüm kurallar tek yerde.</summary>
internal class BankaHesabi
{
    private decimal _bakiye;
    private readonly List<string> _gecmis = new();

    public BankaHesabi(string sahip, decimal baslangicBakiyesi)
    {
        if (string.IsNullOrWhiteSpace(sahip))
            throw new ArgumentException("Hesap sahibi boş olamaz.");
        Sahip = sahip.Trim();
        _bakiye = baslangicBakiyesi < 0 ? 0 : baslangicBakiyesi;
        _gecmis.Add($"{DateTime.Now:HH:mm:ss}  AÇILIŞ  → {_bakiye:N2}");
    }

    public string Sahip { get; }
    public decimal Bakiye => _bakiye;

    public void ParaYatir(decimal tutar)
    {
        if (tutar <= 0) throw new ArgumentException("Yatırılan tutar 0'dan büyük olmalı.");
        _bakiye += tutar;
        Kaydet("+", tutar);
    }

    public void ParaCek(decimal tutar)
    {
        if (tutar <= 0) throw new ArgumentException("Çekilen tutar 0'dan büyük olmalı.");
        if (tutar > _bakiye) throw new InvalidOperationException("Yetersiz bakiye.");
        _bakiye -= tutar;
        Kaydet("-", tutar);
    }

    public void GecmisiYazdir()
    {
        Console.WriteLine($"--- {Sahip} işlem geçmişi ---");
        foreach (string satir in _gecmis) Console.WriteLine(satir);
    }

    private void Kaydet(string isaret, decimal tutar) =>
        _gecmis.Add($"{DateTime.Now:HH:mm:ss}  {isaret}{tutar,8:N2}  → {_bakiye:N2}");
}

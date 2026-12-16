using Egitim.Ortak;

namespace Bolum13.Ornekler;

/// <summary>
/// FINALLY VE USING
/// ================
/// finally: hata olsa da olmasa da çalışır. Kaynak kapatma, kilit bırakma, log yazma için.
/// using  : IDisposable nesnelerde Dispose'u otomatik çağırır (finally'nin kısa yolu).
///
/// DİKKAT: finally içinde `return` yazmayın; try'daki return değerini ezer.
/// </summary>
internal static class Ornek03_FinallyVeUsing
{
    public static void Calistir()
    {
        Konsol.Baslik("finally ve using");

        // 1) Hata olsa da finally çalışır
        Console.WriteLine("1) finally sırası:");
        KaynakliIslem(hataVer: false);
        Console.WriteLine();
        KaynakliIslem(hataVer: true);

        // 2) using: Dispose otomatik
        Console.WriteLine();
        Console.WriteLine("2) using:");
        using (var oturum = new Oturum("kullanıcı-1"))
        {
            oturum.Calis();
            // blok bitince Dispose çağrılır (hata olsa bile)
        }

        // 3) return + finally
        Console.WriteLine();
        Console.WriteLine($"3) return + finally → sonuç: {ReturnDene()}");

        // 4) using bloğu içinde hata
        Console.WriteLine();
        try
        {
            using var oturum2 = new Oturum("kullanıcı-2");
            oturum2.Calis();
            throw new InvalidOperationException("İşlem yarıda kaldı.");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  yakalandı: {ex.Message} (oturum yine kapatıldı)");
        }

        Console.WriteLine();
        Konsol.Bilgi("finally/using, 'temizlik her koşulda yapılır' garantisidir. Dosya, ağ, kilit, DB bağlantısı...");
        Konsol.Uyari("Sık hata: Dispose çağrılmadığı için dosya kilitli kalır. using kullanın.");
    }

    private static void KaynakliIslem(bool hataVer)
    {
        var kaynak = new Oturum(hataVer ? "hatalı" : "normal");
        try
        {
            Console.WriteLine("  try: işlem yapılıyor");
            if (hataVer) throw new InvalidOperationException("İşlem başarısız.");
            Console.WriteLine("  try: işlem tamam");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  catch: {ex.Message}");
        }
        finally
        {
            kaynak.Kapat();     // her durumda
            Console.WriteLine("  finally: kaynak kapatıldı");
        }
    }

    private static int ReturnDene()
    {
        try
        {
            return 1;
        }
        finally
        {
            Console.WriteLine("  finally, return'den ÖNCE çalışır");
            // return 2;  ← yazsaydık 1'i ezerdi (kötü uygulama)
        }
    }
}

internal class Oturum : IDisposable
{
    private readonly string _ad;
    private bool _kapandi;

    public Oturum(string ad)
    {
        _ad = ad;
        Console.WriteLine($"  oturum açıldı: {_ad}");
    }

    public void Calis() => Console.WriteLine($"  {_ad} çalışıyor");

    public void Kapat()
    {
        _kapandi = true;
        Console.WriteLine($"  oturum kapatıldı: {_ad}");
    }

    // using bloğu bitince otomatik çağrılır; iki kez çağrılsa bile güvenli olmalı.
    public void Dispose()
    {
        if (!_kapandi) Kapat();
    }
}

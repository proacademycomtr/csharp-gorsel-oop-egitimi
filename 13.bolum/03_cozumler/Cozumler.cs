using Egitim.Ortak;

namespace Bolum13.Cozumler;

internal static class Cozumler
{
    public static void Cozum1()
    {
        Konsol.Baslik("Çözüm 1 - Güvenli bölme");

        Bol(10, 2);
        Bol(10, 0);
        Bol(-9, 3);
        Console.WriteLine("Program çökmedi.");

        Konsol.Bilgi("TryParse ile girdi doğrulandı; sıfıra bölme istisnası catch ile ele alındı.");
    }

    private static void Bol(int a, int b)
    {
        try
        {
            Console.WriteLine($"  {a} / {b} = {a / b}");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine($"  {a} / {b} → bölen sıfır olamaz.");
        }
    }

    public static void Cozum2()
    {
        Konsol.Baslik("Çözüm 2 - Yaş doğrulama");

        foreach (string g in new[] { "25", "-3", "abc", "150" })
        {
            if (YasDogrula(g, out int yas, out string hata))
                Console.WriteLine($"  '{g}' → yaş {yas}");
            else
                Console.WriteLine($"  '{g}' → hata: {hata}");
        }

        Konsol.Bilgi("TryX deseni: istisna maliyeti yok, çağıran 'if' ile akışı yönetir.");
    }

    private static bool YasDogrula(string metin, out int yas, out string hata)
    {
        yas = 0;
        hata = null;

        if (!int.TryParse(metin, out int deger)) { hata = "sayı değil"; return false; }
        if (deger < 0) { hata = "negatif olamaz"; return false; }
        if (deger > 120) { hata = "120'den büyük olamaz"; return false; }

        yas = deger;
        return true;
    }

    public static void Cozum3()
    {
        Konsol.Baslik("Çözüm 3 - Özel istisna");

        var magaza = new Magaza("Kalem", 5);

        magaza.Sat(2);
        Console.WriteLine($"  {magaza.UrunAdi}: kalan {magaza.Stok}");

        try
        {
            magaza.Sat(10);
        }
        catch (StokYokException ex)
        {
            Console.WriteLine($"  {ex.UrunAdi} için stok yetersiz. Kalan: {ex.KalanStok}, istenen: {ex.Istenen}");
        }

        try
        {
            magaza.Sat(-1);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"  girdi hatası: {ex.Message}");
        }

        Konsol.Bilgi("Özel istisna, çağıranın 'hangi hata?' sorusunu mesaj okumadan yanıtlar.");
        Konsol.Uyari("Sat(-1) için ArgumentException, stok için StokYokException: iki farklı durum, iki farklı tür.");
    }

    public static void Cozum4()
    {
        Konsol.Baslik("Çözüm 4 - finally ile kaynak");

        var sayac = new Sayac("rapor");
        try
        {
            sayac.Baslat();
            Console.WriteLine("  işlem yapılıyor...");
            throw new InvalidOperationException("Rapor üretilemedi.");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  catch: {ex.Message}");
        }
        finally
        {
            sayac.Bitir();
            Console.WriteLine("  finally: kaynak bırakıldı");
        }

        Console.WriteLine("  program devam ediyor.");

        Konsol.Bilgi("Sıra: try → catch → finally → sonraki satır. finally her durumda çalışır.");
        Konsol.Uyari("Bitir() çağrısını finally'ye koymasaydık, istisna durumunda kaynak açık kalırdı.");
    }
}

internal class Magaza
{
    public Magaza(string urunAdi, int stok)
    {
        UrunAdi = urunAdi;
        Stok = stok;
    }

    public string UrunAdi { get; }
    public int Stok { get; private set; }

    public void Sat(int adet)
    {
        if (adet <= 0) throw new ArgumentException("Adet 0'dan büyük olmalı.", nameof(adet));
        if (adet > Stok) throw new StokYokException(UrunAdi, Stok, adet);
        Stok -= adet;
    }
}

internal class StokYokException : Exception
{
    public StokYokException(string urunAdi, int kalanStok, int istenen)
        : base($"{urunAdi} için yeterli stok yok.")
    {
        UrunAdi = urunAdi;
        KalanStok = kalanStok;
        Istenen = istenen;
    }

    public string UrunAdi { get; }
    public int KalanStok { get; }
    public int Istenen { get; }
}

internal class Sayac
{
    private readonly string _ad;
    public Sayac(string ad) => _ad = ad;
    public void Baslat() => Console.WriteLine($"  {_ad} açıldı");
    public void Bitir() => Console.WriteLine($"  {_ad} kapatıldı");
}

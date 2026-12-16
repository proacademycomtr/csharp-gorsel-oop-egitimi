using Egitim.Ortak;

namespace Bolum11.Cozumler;

internal static class Cozumler
{
    public static void Cozum1()
    {
        Konsol.Baslik("Çözüm 1 - Hayvan hiyerarşisi");

        Hayvan[] hayvanlar = { new Kedi("Pamuk"), new Kopek("Karabaş"), new Kus("Maviş") };

        foreach (Hayvan h in hayvanlar)
            Console.WriteLine($"{h.Tur,-8} {h.Ad,-10} → {h.Ses()}");

        Konsol.Bilgi("Dizi Hayvan türünde; çalışan metot nesnenin gerçek türünden geliyor. İşte polimorfizm.");
        Konsol.Uyari("Kus.Ses() içinde base.Ses() çağrılmasa '...' kaybolurdu; override üst davranışı silmek zorunda değil.");
    }

    public static void Cozum2()
    {
        Konsol.Baslik("Çözüm 2 - Maaş ve prim");

        Calisan[] ekip =
        {
            new Calisan("Ayşe", 30000m),
            new Yonetici("Mehmet", 45000m, 5),
            new Muhendis("Zeynep", 40000m, 3)
        };

        decimal toplam = 0;
        foreach (Calisan c in ekip)
        {
            decimal prim = c.PrimHesapla();
            toplam += prim;
            Console.WriteLine($"{c.Ad,-8} {c.GetType().Name,-10} prim {prim,10:N2}");
        }
        Console.WriteLine($"{"TOPLAM",-19} {toplam,10:N2}");

        Konsol.Bilgi("GetType().Name çalışma anındaki gerçek türü verir; hata ayıklamada çok işe yarar.");
        Konsol.Uyari("Prim hesabını dışarıda if/else ile yazsaydık her yeni unvan mevcut kodu değiştirmeyi gerektirirdi (OCP ihlali).");
    }

    public static void Cozum3()
    {
        Konsol.Baslik("Çözüm 3 - Soyut şekil");

        Sekil[] sekiller = { new Daire(2), new Dikdortgen(3, 4) };
        foreach (Sekil s in sekiller)
            Console.WriteLine($"{s.Ad,-12} alan {s.Alan(),8:N2}  çevre {s.Cevre(),8:N2}");

        // new Sekil("x");  → CS0144: Cannot create an instance of the abstract type or interface 'Sekil'
        Console.WriteLine("new Sekil(...) → CS0144 (soyut tür örneklenemez).");
        Konsol.Bilgi("Cevre() de abstract: her şeklin çevre formülü farklı, taban sınıf bilemez.");
    }

    public static void Cozum4()
    {
        Konsol.Baslik("Çözüm 4 - Arayüz ile bildirim");

        var kanallar = new List<IBildirim>
        {
            new EpostaBildirimi("ayse@ornek.com"),
            new SmsBildirimi("555 111 22 33"),
            new PushBildirimi("telefon-1")
        };

        foreach (IBildirim kanal in kanallar)
            kanal.Gonder("Dersiniz 10 dakika sonra başlıyor.");

        // Çoklu arayüz: aynı nesne hem bildirim hem log
        var smsLog = new SmsBildirimi("555 999 88 77");
        smsLog.Gonder("Sınav hatırlatması");
        ((ILoglanabilir)smsLog).Logla("SMS gönderildi");

        Konsol.Bilgi("List<IBildirim> sayesinde yeni kanal eklemek döngüyü değiştirmez.");
        Konsol.Uyari("Arayüzü gereksiz yere kalıtıma çevirmeyin: Sms bir Eposta değildir, ikisi de 'bildirim gönderebilir'.");
    }
}

// ---- Çözüm 1 ----
internal class Hayvan
{
    public Hayvan(string ad) => Ad = ad;
    public string Ad { get; }
    public virtual string Tur => "Hayvan";
    public virtual string Ses() => "...";
}

internal class Kedi : Hayvan
{
    public Kedi(string ad) : base(ad) { }
    public override string Tur => "Kedi";
    public override string Ses() => "Miyav";
}

internal class Kopek : Hayvan
{
    public Kopek(string ad) : base(ad) { }
    public override string Tur => "Köpek";
    public override string Ses() => "Hav hav";
}

internal class Kus : Hayvan
{
    public Kus(string ad) : base(ad) { }
    public override string Tur => "Kuş";
    public override string Ses() => base.Ses() + " cik cik";
}

// ---- Çözüm 2 ----
internal class Calisan
{
    public Calisan(string ad, decimal maas)
    {
        Ad = ad;
        Maas = maas;
    }

    public string Ad { get; }
    public decimal Maas { get; protected set; }
    public virtual decimal PrimHesapla() => Maas * 0.10m;
}

internal class Yonetici : Calisan
{
    public Yonetici(string ad, decimal maas, int ekipSayisi) : base(ad, maas) => EkipSayisi = ekipSayisi;
    public int EkipSayisi { get; }
    public override decimal PrimHesapla() => base.PrimHesapla() + EkipSayisi * 1500m;
}

internal class Muhendis : Calisan
{
    public Muhendis(string ad, decimal maas, int projeSayisi) : base(ad, maas) => ProjeSayisi = projeSayisi;
    public int ProjeSayisi { get; }
    public override decimal PrimHesapla() => Maas * 0.20m + ProjeSayisi * 500m;
}

// ---- Çözüm 3 ----
internal abstract class Sekil
{
    protected Sekil(string ad) => Ad = ad;
    public string Ad { get; }
    public abstract double Alan();
    public abstract double Cevre();
}

internal class Daire : Sekil
{
    private readonly double _r;
    public Daire(double r) : base("Daire") => _r = r;
    public override double Alan() => Math.PI * _r * _r;
    public override double Cevre() => 2 * Math.PI * _r;
}

internal class Dikdortgen : Sekil
{
    private readonly double _en, _boy;
    public Dikdortgen(double en, double boy) : base("Dikdörtgen") { _en = en; _boy = boy; }
    public override double Alan() => _en * _boy;
    public override double Cevre() => 2 * (_en + _boy);
}

// ---- Çözüm 4 ----
internal interface IBildirim
{
    void Gonder(string mesaj);
}

internal interface ILoglanabilir
{
    void Logla(string kayit);
}

internal class EpostaBildirimi : IBildirim
{
    private readonly string _adres;
    public EpostaBildirimi(string adres) => _adres = adres;
    public void Gonder(string mesaj) => Console.WriteLine($"  [e-posta → {_adres}] {mesaj}");
}

internal class SmsBildirimi : IBildirim, ILoglanabilir
{
    private readonly string _numara;
    public SmsBildirimi(string numara) => _numara = numara;
    public void Gonder(string mesaj) => Console.WriteLine($"  [sms → {_numara}] {mesaj}");
    public void Logla(string kayit) => Console.WriteLine($"  [log] {kayit}");
}

internal class PushBildirimi : IBildirim
{
    private readonly string _cihaz;
    public PushBildirimi(string cihaz) => _cihaz = cihaz;
    public void Gonder(string mesaj) => Console.WriteLine($"  [push → {_cihaz}] {mesaj}");
}

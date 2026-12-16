using Egitim.Ortak;

namespace Bolum11.Ornekler;

/// <summary>
/// KALITIM (INHERITANCE)
/// =====================
/// `Yonetici : Calisan` → "Yönetici BİR Çalışan'dır."
/// Ortak alan/metotlar üst sınıfta bir kez yazılır; alt sınıf devralır.
///
/// base(...) : üst sınıfın yapıcısını çağırır. Alt sınıf yapıcısı çalışmadan
///             önce üst sınıfın yapıcısı çalışır (temel önce kurulur).
/// protected : sadece bu sınıf ve alt sınıfları erişebilir (private'dan geniş, public'ten dar).
/// </summary>
internal static class Ornek01_Kalitim
{
    public static void Calistir()
    {
        Konsol.Baslik("Kalıtım");

        var c = new Calisan("Ayşe", 30000m);
        var y = new Yonetici("Mehmet", 45000m, 5);

        Console.WriteLine(c.Tanit());
        Console.WriteLine(y.Tanit());          // üst sınıfın metodu aynen çalışır

        Console.WriteLine($"Yönetici primi: {y.PrimHesapla():N2} TL");
        Console.WriteLine($"Çalışan primi : {c.PrimHesapla():N2} TL");

        // Alt sınıf, üst sınıfın yerine geçebilir (Liskov)
        Calisan[] ekip = { c, y };
        foreach (Calisan kisi in ekip)
            Console.WriteLine($"  {kisi.Ad} → {kisi.PrimHesapla():N2} TL prim");

        // Tür kontrolü: yöneticiye özel üyeye erişmek için cast gerekir
        if (ekip[1] is Yonetici yonetici)
            Console.WriteLine($"{yonetici.Ad} {yonetici.EkipSayisi} kişilik ekibi yönetiyor.");

        Console.WriteLine();
        Konsol.Bilgi("Alt sınıf, üst sınıfın tüm public/protected üyelerini devralır. Kod tekrarı yok.");
        Konsol.Uyari("Kalıtım 'is-a' ilişkisi olmalı. 'Araba bir Motor'dur' yanlış; motoru içerir (kompozisyon).");
        Konsol.Uyari("Sık hata: üst sınıf alanını private yapıp alt sınıfta kullanmaya çalışmak → CS0122.");
    }
}

internal class Calisan
{
    public Calisan(string ad, decimal maas)
    {
        Ad = ad;
        Maas = maas;
    }

    public string Ad { get; }
    public decimal Maas { get; protected set; }   // alt sınıf maaşı güncelleyebilir

    public virtual decimal PrimHesapla() => Maas * 0.10m;   // varsayılan prim %10

    public string Tanit() => $"{Ad} — maaş {Maas:N2} TL";
}

internal class Yonetici : Calisan
{
    public Yonetici(string ad, decimal maas, int ekipSayisi)
        : base(ad, maas)                  // ← üst sınıfın yapıcısı
    {
        EkipSayisi = ekipSayisi;
    }

    public int EkipSayisi { get; }

    // Yöneticinin primi farklı: üst sınıftaki davranışı değiştiriyoruz
    public override decimal PrimHesapla() => base.PrimHesapla() + EkipSayisi * 1000m;
}

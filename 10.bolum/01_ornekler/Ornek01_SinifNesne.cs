using Egitim.Ortak;

namespace Bolum10.Ornekler;

/// <summary>
/// İLK SINIF
/// =========
/// Sınıf: veri (alan) + davranış (metot) bir arada.
/// Bu ilk örnekte alanları bilerek public bıraktık; BİR SONRAKİ örnekte
/// kapsülleme ile bunu düzelteceğiz (öğrenme sırası böyle).
/// </summary>
internal static class Ornek01_SinifVeNesne
{
    public static void Calistir()
    {
        Konsol.Baslik("Sınıf ve nesne");

        // 1) Nesne üretimi
        Personel p1 = new Personel();
        p1.ad = "Ayşe";
        p1.yas = 28;

        Personel p2 = new Personel();
        p2.ad = "Mehmet";
        p2.yas = 35;

        // 2) Aynı sınıftan iki farklı nesne: verileri ayrı
        Console.WriteLine($"p1: {p1.ad}, {p1.yas}");
        Console.WriteLine($"p2: {p2.ad}, {p2.yas}");

        // 3) Davranış (metot)
        p1.Selamla();
        p2.Selamla();

        p1.YasArtir();
        Console.WriteLine($"{p1.ad} yeni yaş: {p1.yas}");

        // 4) Nesneler birbirinden bağımsız
        Console.WriteLine($"p2 hâlâ: {p2.yas}");

        Console.WriteLine();
        Konsol.Bilgi("Sınıf = kalıp, nesne = o kalıptan üretilen varlık. p1 ve p2 ayrı bellek alanlarıdır.");
        Konsol.Uyari("SORUN: alanlar public olduğu için p1.yas = -5 yazılabilir. Kural yok! Çözüm: sonraki örnek.");
    }
}

/// <summary>Personel: ad ve yaş taşıyan basit sınıf.</summary>
internal class Personel
{
    public string ad;      // ← geçici olarak public (kapsülleme dersinde düzelecek)
    public int yas;

    public void Selamla()
    {
        Console.WriteLine($"Merhaba, ben {ad}. {yas} yaşındayım.");
    }

    public void YasArtir()
    {
        yas++;
    }
}

using Egitim.Ortak;

namespace Bolum11.Ornekler;

/// <summary>
/// POLİMORFİZM (ÇOK BİÇİMLİLİK)
/// ===========================
/// Aynı çağrı (`s.Alan()`), nesnenin gerçek türüne göre farklı kod çalıştırır.
/// Bu sayede "tür tür if/else" yazmadan yeni türler eklenebilir.
///
/// is / as / switch pattern: karışık listede türe özel iş yapmak için.
/// </summary>
internal static class Ornek04_Polimorfizm
{
    public static void Calistir()
    {
        Konsol.Baslik("Polimorfizm");

        var sekiller = new List<Sekil>
        {
            new Daire(2),
            new Dikdortgen(3, 5),
            new Ucgen(6, 8, 10),
            new Daire(1.5)
        };

        // 1) Tek döngü, tür ayrımı yok
        foreach (Sekil s in sekiller)
            Console.WriteLine(s.Tanit());

        Console.WriteLine($"\nToplam alan : {sekiller.Sum(s => s.Alan()):N2}");
        Console.WriteLine($"En büyük    : {EnBuyuk(sekiller).Tanit()}");

        // 2) Türe özel iş: Dairelerin yarıçapına erişmek
        Console.WriteLine();
        foreach (Sekil s in sekiller)
        {
            if (s is Daire d)
                Console.WriteLine($"Daire bulundu → çevresi {2 * Math.PI * d.YariCap:N2}");
            else if (s is Dikdortgen)
                Console.WriteLine("Dikdörtgen bulundu (kenarları kare mi diye kontrol edilebilir).");
            else
                Console.WriteLine($"{s.Ad}: özel işlem yok.");
        }

        // 3) switch expression ile tür raporu
        Console.WriteLine();
        foreach (Sekil s in sekiller)
            Console.WriteLine($"{s.Ad,-10} → {TurRaporu(s)}");

        // 4) Sıralama: karşılaştırma kuralı dışarıdan verilir
        var sirali = sekiller.OrderByDescending(s => s.Alan()).ToList();
        Console.WriteLine("\nAlança büyükten küçüğe:");
        foreach (Sekil s in sirali) Console.WriteLine($"  {s.Ad,-10} {s.Alan(),8:N2}");

        Console.WriteLine();
        Konsol.Bilgi("Yeni bir şekil (ör. Altıgen) eklemek için mevcut döngüleri DEĞİŞTİRMEK gerekmez.");
        Konsol.Uyari("Sık hata: 'if (s is Daire) ... else if (s is Dikdortgen)' zincirini her yere kopyalamak → switch pattern kullanın.");
    }

    private static Sekil EnBuyuk(List<Sekil> liste)
    {
        Sekil en = liste[0];
        foreach (Sekil s in liste)
            if (s.Alan() > en.Alan()) en = s;
        return en;
    }

    private static string TurRaporu(Sekil s) => s switch
    {
        Daire d => $"Daire (r={d.YariCap})",
        Dikdortgen => "Dikdörtgen",
        Ucgen => "Üçgen",
        _ => "Bilinmeyen şekil"
    };
}

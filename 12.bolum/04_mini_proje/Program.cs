using Bolum12.MiniProje;
using Egitim.Ortak;

Sunum.Calistir(
    "Bölüm 12 – Mini Proje: Kafe Sipariş Fişi",
    ("01 - Örnek fişler (otomatik)", Demo.Calistir),
    ("02 - Kafe menüsü (etkileşimli)", KafeMenusu.Calistir));

internal static class Demo
{
    public static void Calistir()
    {
        Konsol.Baslik("Örnek fişler");

        var siparisler = new List<Siparis>
        {
            new Siparis("Latte", Boyut.Buyuk, Ekstra.Sut | Ekstra.Karamel),
            new Siparis("Filtre Kahve", Boyut.Orta, Ekstra.Yok),
            new Siparis("Espresso", Boyut.Kucuk, Ekstra.Seker | Ekstra.Buz)
        };

        decimal ciro = 0;
        for (int i = 0; i < siparisler.Count; i++)
        {
            Console.WriteLine($"--- Fiş #{i + 1} ---");
            Console.WriteLine(siparisler[i].Ozet());
            Console.WriteLine();
            ciro += siparisler[i].Fiyat;
        }

        Console.WriteLine($"Toplam ciro: {ciro:N2} TL · {siparisler.Count} sipariş");

        // Kural ihlalleri
        Console.WriteLine();
        try { _ = new Siparis("", Boyut.Orta, Ekstra.Yok); }
        catch (ArgumentException ex) { Console.WriteLine($"✖ {ex.Message}"); }

        try { _ = new Siparis("Latte", (Boyut)9, Ekstra.Yok); }
        catch (ArgumentException ex) { Console.WriteLine($"✖ {ex.Message}"); }

        // Flags ile tek tek kontrol
        Ekstra istek = Ekstra.Sut | Ekstra.Buz;
        Console.WriteLine($"\nSüt var mı? {istek.HasFlag(Ekstra.Sut)} · Karamel var mı? {istek.HasFlag(Ekstra.Karamel)}");

        Konsol.Bilgi("Siparis readonly struct: fiş oluştuktan sonra fiyatı değiştirilemez.");
        Konsol.Uyari("Fiyat hesabını menüde yapsaydık, ikinci ekran (form) farklı sonuç üretebilirdi.");
    }
}

internal static class KafeMenusu
{
    public static void Calistir()
    {
        Konsol.Baslik("Kafe menüsü");
        var siparisler = new List<Siparis>();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"=== Kafe · {siparisler.Count} sipariş ===");
            Console.WriteLine("1) Sipariş al   2) Fişleri listele   3) Ciro   0) Çık");
            string secim = Konsol.MetinOku("Seçim", "0");
            if (secim == "0") break;

            try
            {
                switch (secim)
                {
                    case "1":
                        string kahve = Konsol.MetinOku("Kahve", "Latte");
                        Boyut boyut = BoyutSec();
                        Ekstra ekstra = EkstraSec();
                        siparisler.Add(new Siparis(kahve, boyut, ekstra));
                        Console.WriteLine("✔ Sipariş eklendi.");
                        break;
                    case "2":
                        if (siparisler.Count == 0) { Console.WriteLine("Henüz sipariş yok."); break; }
                        for (int i = 0; i < siparisler.Count; i++)
                        {
                            Console.WriteLine($"--- Fiş #{i + 1} ---");
                            Console.WriteLine(siparisler[i].Ozet());
                        }
                        break;
                    case "3":
                        Console.WriteLine($"Toplam ciro: {siparisler.Sum(s => s.Fiyat):N2} TL");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim.");
                        break;
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"✖ {ex.Message}");
            }
        }
    }

    private static Boyut BoyutSec()
    {
        Console.WriteLine("Boyut: 1) Küçük  2) Orta  3) Büyük");
        string secim = Konsol.MetinOku("Boyut", "2");
        return secim switch
        {
            "1" => Boyut.Kucuk,
            "3" => Boyut.Buyuk,
            _ => Boyut.Orta
        };
    }

    private static Ekstra EkstraSec()
    {
        Ekstra sonuc = Ekstra.Yok;
        Console.WriteLine("Ekstralar (virgülle, boş = yok): Süt, Şeker, Buz, Karamel");

        foreach (string parca in Konsol.MetinOku("Ekstra", "").Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            switch (parca.Trim().ToLowerInvariant())
            {
                case "süt" or "sut": sonuc |= Ekstra.Sut; break;
                case "şeker" or "seker": sonuc |= Ekstra.Seker; break;
                case "buz": sonuc |= Ekstra.Buz; break;
                case "karamel": sonuc |= Ekstra.Karamel; break;
                default: Console.WriteLine($"  (bilinmeyen ekstra: {parca.Trim()})"); break;
            }
        }

        return sonuc;
    }
}

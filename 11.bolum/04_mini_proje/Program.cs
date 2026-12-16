using Bolum11.MiniProje;
using Egitim.Ortak;

Sunum.Calistir(
    "Bölüm 11 – Mini Proje: Şekil Stüdyosu",
    ("01 - Hazır stüdyo raporu (otomatik)", Demo.Calistir),
    ("02 - Stüdyo menüsü (etkileşimli)", StudioMenusu.Calistir));

internal static class Demo
{
    public static void Calistir()
    {
        Konsol.Baslik("Hazır rapor");

        var studio = new SekilStudyo();
        studio.Ekle(new Daire(2));
        studio.Ekle(new Dikdortgen(3, 5));
        studio.Ekle(new Ucgen(6, 8, 10));
        studio.Ekle(new Daire(1.5));

        studio.Listele();
        Console.WriteLine($"\nToplam alan : {studio.ToplamAlan():N2}");
        Console.WriteLine($"En büyük    : {studio.EnBuyuk().Ad} ({studio.EnBuyuk().Alan():N2})");
        Console.WriteLine("Tür dağılımı:");
        Console.WriteLine(studio.TurRaporu());

        // Kural ihlali sınıfta yakalanır
        Console.WriteLine();
        try { studio.Ekle(new Ucgen(1, 2, 10)); }
        catch (ArgumentException ex) { Console.WriteLine($"✖ {ex.Message}"); }

        try { studio.Ekle(new Daire(-3)); }
        catch (ArgumentException ex) { Console.WriteLine($"✖ {ex.Message}"); }

        Konsol.Bilgi("Listele() tek satır: tür ayrımı yok. Yeni şekil (Altıgen) eklense burası değişmezdi.");
        Konsol.Uyari("Kuralları forma/konsola değil sınıfa koyduk; iki arayüz de aynı kuralları görür.");
    }
}

internal static class StudioMenusu
{
    public static void Calistir()
    {
        Konsol.Baslik("Şekil stüdyosu menüsü");
        var studio = new SekilStudyo();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"=== Şekil Stüdyosu · {studio.Adet} şekil ===");
            Console.WriteLine("1) Daire ekle   2) Dikdörtgen ekle   3) Üçgen ekle");
            Console.WriteLine("4) Listele      5) Rapor            6) Temizle   0) Çık");
            string secim = Konsol.MetinOku("Seçim", "0");

            if (secim == "0") break;

            try
            {
                switch (secim)
                {
                    case "1":
                        studio.Ekle(new Daire(Konsol.OndalikOku("Yarıçap", 1)));
                        Console.WriteLine("✔ Daire eklendi.");
                        break;
                    case "2":
                        studio.Ekle(new Dikdortgen(
                            Konsol.OndalikOku("En", 1),
                            Konsol.OndalikOku("Boy", 1)));
                        Console.WriteLine("✔ Dikdörtgen eklendi.");
                        break;
                    case "3":
                        studio.Ekle(new Ucgen(
                            Konsol.OndalikOku("a kenarı", 3),
                            Konsol.OndalikOku("b kenarı", 4),
                            Konsol.OndalikOku("c kenarı", 5)));
                        Console.WriteLine("✔ Üçgen eklendi.");
                        break;
                    case "4":
                        studio.Listele();
                        break;
                    case "5":
                        if (studio.Adet == 0) { Console.WriteLine("Stüdyo boş."); break; }
                        Console.WriteLine($"Toplam alan: {studio.ToplamAlan():N2}");
                        Console.WriteLine($"En büyük  : {studio.EnBuyuk().Tanit()}");
                        Console.WriteLine("Türler    :");
                        Console.WriteLine(studio.TurRaporu());
                        break;
                    case "6":
                        studio.Temizle();
                        Console.WriteLine("Stüdyo temizlendi.");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim.");
                        break;
                }
            }
            catch (Exception ex) when (ex is ArgumentException or ArgumentNullException)
            {
                Console.WriteLine($"✖ {ex.Message}");
            }
        }
    }
}

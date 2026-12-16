using Bolum10.MiniProje;
using Egitim.Ortak;

Sunum.Calistir(
    "Bölüm 10 – Mini Proje: Banka Hesabı",
    ("01 - Kural demosu (otomatik)", Demo.Calistir),
    ("02 - Banka menüsü (etkileşimli)", BankaMenusu.Calistir));

internal static class Demo
{
    public static void Calistir()
    {
        Konsol.Baslik("Kural demosu");

        var hesap = new BankaHesabi("Ayşe", 1000m);
        Console.WriteLine(hesap.Ozet());

        hesap.ParaYatir(250m);
        hesap.ParaCek(400m);
        Console.WriteLine(hesap.Ozet());

        // 1) Kural ihlali: yetersiz bakiye
        try { hesap.ParaCek(5000m); }
        catch (InvalidOperationException ex) { Console.WriteLine($"✖ {ex.Message}"); }

        // 2) Kural ihlali: negatif tutar
        try { hesap.ParaYatir(-10m); }
        catch (ArgumentException ex) { Console.WriteLine($"✖ {ex.Message}"); }

        // 3) Derleme hatası olsun diye deneyin: hesap.Bakiye = 999999;  → CS0200 (salt okunur)
        hesap.GecmisiYazdir();

        Konsol.Bilgi("Bakiye'yi değiştirmenin tek yolu ParaYatir/ParaCek. Kural tek yerde.");
        Konsol.Uyari("Arayüzde 'if (tutar > bakiye)' yazsaydık, ikinci bir ekran bu kontrolü atlayabilirdi.");
    }
}

internal static class BankaMenusu
{
    public static void Calistir()
    {
        Konsol.Baslik("Banka menüsü");

        string sahip = Konsol.MetinOku("Hesap sahibi", "Misafir");
        var hesap = new BankaHesabi(sahip, 0);

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"=== Banka Hesabı — {hesap.Sahip} · {hesap.Bakiye:N2} TL ===");
            Console.WriteLine("1) Para yatır   2) Para çek   3) Geçmiş   4) Özet   0) Çık");
            string secim = Konsol.MetinOku("Seçim", "0");

            if (secim == "0") break;

            try
            {
                switch (secim)
                {
                    case "1":
                        hesap.ParaYatir((decimal)Konsol.OndalikOku("Tutar", 0));
                        Console.WriteLine($"✔ Yatırıldı. Bakiye: {hesap.Bakiye:N2} TL");
                        break;
                    case "2":
                        hesap.ParaCek((decimal)Konsol.OndalikOku("Tutar", 0));
                        Console.WriteLine($"✔ Çekildi. Bakiye: {hesap.Bakiye:N2} TL");
                        break;
                    case "3":
                        hesap.GecmisiYazdir();
                        break;
                    case "4":
                        Console.WriteLine(hesap.Ozet());
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim.");
                        break;
                }
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                // Beklenen iş kuralı hataları: program çökmez, kullanıcıya mesaj gösterilir.
                Console.WriteLine($"✖ {ex.Message}");
            }
        }

        Console.WriteLine($"Görüşürüz! Son bakiye: {hesap.Bakiye:N2} TL");
    }
}

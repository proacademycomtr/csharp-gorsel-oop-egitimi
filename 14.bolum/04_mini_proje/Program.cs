using Bolum14.MiniProje;
using Egitim.Ortak;

Sunum.Calistir(
    "Bölüm 14 – Mini Proje: Günlük Defteri",
    ("01 - Örnek günlük (otomatik)", Demo.Calistir),
    ("02 - Günlük menüsü (etkileşimli)", GunlukMenusu.Calistir));

internal static class Demo
{
    private static string DosyaYolu =>
        Path.Combine(Path.GetTempPath(), "csharp-egitim", "gunluk-demo.csv");

    public static void Calistir()
    {
        Konsol.Baslik("Örnek günlük");

        if (File.Exists(DosyaYolu)) File.Delete(DosyaYolu);   // temiz başlangıç
        var gunluk = new Gunluk(DosyaYolu);

        gunluk.Ekle("Bugün C# öğrendim, dosya işlemleri çok mantıklıymış.", RuhHali.Mutlu);
        gunluk.Ekle("StreamReader ile satır satır okumayı tekrar ettim.", RuhHali.Normal);
        gunluk.Ekle("Hata yönetimi zor ama artık try/catch yazabiliyorum.", RuhHali.Heyecanli);

        gunluk.Kaydet();
        Console.WriteLine($"Kaydedildi: {DosyaYolu} ({gunluk.Adet} kayıt)");

        // Yeni bir nesne: bellekte hiçbir şey yok, sadece dosya var
        var yeniden = new Gunluk(DosyaYolu);
        int atlanan = yeniden.Yukle();
        Console.WriteLine($"\nDosyadan yüklendi: {yeniden.Adet} kayıt (atlanan: {atlanan})\n");
        yeniden.Listele();

        Console.WriteLine($"\nArama \"C#\": {yeniden.Ara("C#").Count} sonuç");
        Console.WriteLine($"İstatistik: {yeniden.Istatistik()}");

        // Bozuk satır denemesi
        File.AppendAllText(DosyaYolu, "bozuk satır burada\n");
        var uclu = new Gunluk(DosyaYolu);
        int atlanan2 = uclu.Yukle();
        Console.WriteLine($"\nBozuk satır eklendi → yüklenen: {uclu.Adet}, atlanan: {atlanan2}");

        Konsol.Bilgi("Program kapansa da veri durur: kalıcılık dosyayla sağlandı.");
        Konsol.Uyari("Bozuk satırı yutmak yerine sayıp raporluyoruz: sessiz veri kaybı en tehlikelisidir.");
    }
}

internal static class GunlukMenusu
{
    private static string DosyaYolu =>
        Path.Combine(Path.GetTempPath(), "csharp-egitim", "gunluk.csv");

    public static void Calistir()
    {
        Konsol.Baslik("Günlük menüsü");

        var gunluk = new Gunluk(DosyaYolu);
        int atlanan = gunluk.Yukle();
        Console.WriteLine($"Yüklenen: {gunluk.Adet} kayıt" + (atlanan > 0 ? $", atlanan bozuk satır: {atlanan}" : ""));

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1) Ekle  2) Listele  3) Ara  4) Sil  5) İstatistik  6) Kaydet  0) Çık");
            string secim = Konsol.MetinOku("Seçim", "0");
            if (secim == "0") break;

            try
            {
                switch (secim)
                {
                    case "1":
                        string metin = Konsol.MetinOku("Not", "");
                        RuhHali ruh = RuhHaliSec();
                        var k = gunluk.Ekle(metin, ruh);
                        Console.WriteLine($"✔ Kayıt #{k.Id} eklendi.");
                        break;
                    case "2":
                        gunluk.Listele();
                        break;
                    case "3":
                        string kelime = Konsol.MetinOku("Aranacak kelime", "");
                        var sonuc = gunluk.Ara(kelime);
                        Console.WriteLine($"{sonuc.Count} sonuç:");
                        foreach (GunlukKaydi s in sonuc) Console.WriteLine($"  {s}");
                        break;
                    case "4":
                        int id = Konsol.SayiOku("Silinecek kayıt no", 0);
                        Console.WriteLine(gunluk.Sil(id) ? "✔ Silindi." : "✖ Kayıt bulunamadı.");
                        break;
                    case "5":
                        Console.WriteLine(gunluk.Istatistik());
                        break;
                    case "6":
                        gunluk.Kaydet();
                        Console.WriteLine($"✔ {gunluk.Adet} kayıt dosyaya yazıldı.");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim.");
                        break;
                }
            }
            catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"✖ {ex.Message}");
            }
        }

        // Çıkışta sessizce kaydet: kullanıcı unutsa bile veri kaybolmaz.
        try
        {
            gunluk.Kaydet();
            Console.WriteLine($"Görüşürüz! {gunluk.Adet} kayıt kaydedildi.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"✖ Kaydedilemedi: {ex.Message}");
        }
    }

    private static RuhHali RuhHaliSec()
    {
        Console.WriteLine("Ruh hali: 1) Mutlu  2) Normal  3) Üzgün  4) Heyecanlı");
        string s = Konsol.MetinOku("Seçim", "2");
        return s switch
        {
            "1" => RuhHali.Mutlu,
            "3" => RuhHali.Uzgun,
            "4" => RuhHali.Heyecanli,
            _ => RuhHali.Normal
        };
    }
}

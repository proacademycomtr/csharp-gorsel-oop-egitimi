using Bolum15.MiniProje;
using Egitim.Ortak;

Sunum.Calistir(
    "Bölüm 15 – FİNAL: Öğrenci Yönetim Sistemi",
    ("01 - Hazır veriyle tanıtım (otomatik)", Demo.Calistir),
    ("02 - Öğrenci yönetimi (etkileşimli)", OgrenciMenusu.Calistir));

internal static class Demo
{
    private static string DosyaYolu =>
        Path.Combine(Path.GetTempPath(), "csharp-egitim", "ogrenciler-demo.csv");

    public static void Calistir()
    {
        Konsol.Baslik("Öğrenci yönetimi — tanıtım");

        if (File.Exists(DosyaYolu)) File.Delete(DosyaYolu);

        var yonetim = new OgrenciYonetimi(DosyaYolu);
        yonetim.Ekle(101, "Ayşe", "Yılmaz");
        yonetim.Ekle(102, "Mehmet", "Demir");
        yonetim.Ekle(103, "Zeynep", "Kaya");
        yonetim.Ekle(104, "Ali", "Çelik");

        yonetim.NotEkle(101, 85); yonetim.NotEkle(101, 92); yonetim.NotEkle(101, 78);
        yonetim.NotEkle(102, 45); yonetim.NotEkle(102, 52);
        yonetim.NotEkle(103, 100); yonetim.NotEkle(103, 95);
        // 104: not yok

        yonetim.Listele();
        Console.WriteLine($"\nİstatistik: {yonetim.Istatistik()}");

        Console.WriteLine("\nSıralı (ortalamaya göre):");
        yonetim.Listele(yonetim.Sirali());

        Console.WriteLine($"\nArama \"ka\":");
        yonetim.Listele(yonetim.Ara("ka"));

        // Kural ihlalleri
        Console.WriteLine();
        Dene(() => yonetim.Ekle(101, "Kopya", "Kayıt"), "aynı no ile ekleme");
        Dene(() => yonetim.NotEkle(104, 101), "101 not girme");
        Dene(() => yonetim.Sil(999), "olmayan öğrenciyi silme");
        Dene(() => yonetim.Ekle(-5, "Eksi", "No"), "negatif numara");

        // Kalıcılık: yeni nesne, sadece dosya var
        yonetim.Kaydet();
        var yeniden = new OgrenciYonetimi(DosyaYolu);
        int atlanan = yeniden.Yukle();
        Console.WriteLine($"\nDosyadan yüklendi: {yeniden.Adet} öğrenci (atlanan: {atlanan})");
        yeniden.Listele();

        Konsol.Bilgi("Dictionary<int, Ogrenci>: numarayla arama hızlı, çift numara doğal olarak engellenir.");
        Konsol.Uyari("Kurallar (not aralığı, boş ad) sınıfta: konsol ve form aynı davranışı alır.");
        Konsol.Bilgi("Veri dosyada: uygulama kapansa da kayıtlar kalıcı.");
    }

    private static void Dene(Action islem, string etiket)
    {
        try
        {
            islem();
            Console.WriteLine($"✔ {etiket}");
        }
        catch (Exception ex) when (ex is ArgumentException or OgrenciYokException or TekrarlananNoException)
        {
            Console.WriteLine($"✖ {etiket} → {ex.GetType().Name}: {ex.Message}");
        }
    }
}

internal static class OgrenciMenusu
{
    private static string DosyaYolu =>
        Path.Combine(Path.GetTempPath(), "csharp-egitim", "ogrenciler.csv");

    public static void Calistir()
    {
        Konsol.Baslik("Öğrenci yönetimi");

        var yonetim = new OgrenciYonetimi(DosyaYolu);
        int atlanan = yonetim.Yukle();
        Console.WriteLine($"Yüklenen: {yonetim.Adet} öğrenci" + (atlanan > 0 ? $" (atlanan bozuk satır: {atlanan})" : ""));

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1) Ekle  2) Not gir  3) Listele  4) Sıralı  5) Ara");
            Console.WriteLine("6) Güncelle  7) Sil  8) İstatistik  9) Kaydet  0) Çık");
            string secim = Konsol.MetinOku("Seçim", "0");
            if (secim == "0") break;

            try
            {
                switch (secim)
                {
                    case "1":
                        int no = Konsol.SayiOku("No", 1);
                        string ad = Konsol.MetinOku("Ad", "");
                        string soyad = Konsol.MetinOku("Soyad", "");
                        yonetim.Ekle(no, ad, soyad);
                        Console.WriteLine("✔ Öğrenci eklendi.");
                        break;
                    case "2":
                        int notNo = Konsol.SayiOku("Öğrenci no", 1);
                        int not = Konsol.SayiOku("Not (0-100)", 0);
                        yonetim.NotEkle(notNo, not);
                        Console.WriteLine("✔ Not eklendi.");
                        break;
                    case "3":
                        yonetim.Listele();
                        break;
                    case "4":
                        yonetim.Listele(yonetim.Sirali());
                        break;
                    case "5":
                        yonetim.Listele(yonetim.Ara(Konsol.MetinOku("Aranacak ad", "")));
                        break;
                    case "6":
                        int gNo = Konsol.SayiOku("No", 1);
                        yonetim.Guncelle(gNo, Konsol.MetinOku("Yeni ad", ""), Konsol.MetinOku("Yeni soyad", ""));
                        Console.WriteLine("✔ Güncellendi.");
                        break;
                    case "7":
                        yonetim.Sil(Konsol.SayiOku("Silinecek no", 1));
                        Console.WriteLine("✔ Silindi.");
                        break;
                    case "8":
                        Console.WriteLine(yonetim.Istatistik());
                        break;
                    case "9":
                        yonetim.Kaydet();
                        Console.WriteLine($"✔ {yonetim.Adet} öğrenci kaydedildi.");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim.");
                        break;
                }
            }
            catch (Exception ex) when (ex is ArgumentException or OgrenciYokException
                                          or TekrarlananNoException or IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"✖ {ex.Message}");
            }
        }

        try
        {
            yonetim.Kaydet();
            Console.WriteLine($"Görüşürüz! {yonetim.Adet} öğrenci kaydedildi.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"✖ Kaydedilemedi: {ex.Message}");
        }
    }
}

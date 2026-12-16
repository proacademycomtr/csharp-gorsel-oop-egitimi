using Bolum13.MiniProje;
using Egitim.Ortak;

Sunum.Calistir(
    "Bölüm 13 – Mini Proje: Kütüphane",
    ("01 - Kural demosu (otomatik)", Demo.Calistir),
    ("02 - Kütüphane menüsü (etkileşimli)", KutuphaneMenusu.Calistir));

internal static class Demo
{
    public static void Calistir()
    {
        Konsol.Baslik("Kural demosu");
        Kutuphane k = OrnekKutuphane();

        Dene(() => k.OduncVer(1, "Sefiller"), "Ayşe → Sefiller");
        Dene(() => k.OduncVer(2, "Sefiller"), "Mehmet → Sefiller");
        Dene(() => k.OduncVer(1, "Kürk Mantolu Madonna"), "Ayşe → Madonna");
        Dene(() => k.OduncVer(1, "Kürk Mantolu Madonna"), "Ayşe → Madonna (2. kez)");
        Dene(() => k.OduncVer(1, "Olmayan Kitap"), "Ayşe → Olmayan Kitap");
        Dene(() => k.IadeEt(1, "Sefiller"), "Ayşe → Sefiller iadesi");
        Dene(() => k.IadeEt(1, "Sefiller"), "Ayşe → Sefiller (tekrar iade)");

        Console.WriteLine();
        k.Listele();

        Konsol.Bilgi("Kurallar tek yerde (Kutuphane.OduncVer): iki arayüz de aynı davranışı alır.");
        Konsol.Uyari("Sadece 2 kitap ödünç alsa da limit kuralı kodu var; sınırı değiştirmek tek satır (OduncLimiti).");
    }

    private static void Dene(Action islem, string etiket)
    {
        try
        {
            islem();
            Console.WriteLine($"✔ {etiket}");
        }
        catch (Exception ex) when (ex is KitapYokException or StokYokException
                                      or CezaVarException or LimitAsildiException
                                      or ArgumentException or InvalidOperationException)
        {
            Console.WriteLine($"✖ {etiket} → {ex.GetType().Name}: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("   [log] işlem kaydedildi");
        }
    }

    private static Kutuphane OrnekKutuphane()
    {
        var k = new Kutuphane();
        k.KitapEkle(new Kitap("Sefiller", 2));
        k.KitapEkle(new Kitap("Kürk Mantolu Madonna", 1));
        k.KitapEkle(new Kitap("Simyacı", 0));
        k.UyeEkle(new Uye(1, "Ayşe"));
        k.UyeEkle(new Uye(2, "Mehmet", cezaBorcu: 25m));
        return k;
    }
}

internal static class KutuphaneMenusu
{
    public static void Calistir()
    {
        Konsol.Baslik("Kütüphane menüsü");

        var k = new Kutuphane();
        k.KitapEkle(new Kitap("Sefiller", 3));
        k.KitapEkle(new Kitap("Simyacı", 1));
        k.KitapEkle(new Kitap("Kürk Mantolu Madonna", 0));
        k.UyeEkle(new Uye(1, "Ayşe"));
        k.UyeEkle(new Uye(2, "Mehmet", 25m));

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1) Ödünç ver  2) İade et  3) Liste  0) Çık");
            string secim = Konsol.MetinOku("Seçim", "0");
            if (secim == "0") break;

            try
            {
                switch (secim)
                {
                    case "1":
                        int uyeNo = Konsol.SayiOku("Üye no", 1);
                        string kitap = Konsol.MetinOku("Kitap", "");
                        k.OduncVer(uyeNo, kitap);
                        Console.WriteLine($"✔ {kitap} ödünç verildi.");
                        break;
                    case "2":
                        int iadeUye = Konsol.SayiOku("Üye no", 1);
                        string iadeKitap = Konsol.MetinOku("Kitap", "");
                        k.IadeEt(iadeUye, iadeKitap);
                        Console.WriteLine($"✔ {iadeKitap} iade alındı.");
                        break;
                    case "3":
                        k.Listele();
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim.");
                        break;
                }
            }
            catch (Exception ex) when (ex is KitapYokException or StokYokException
                                          or CezaVarException or LimitAsildiException
                                          or ArgumentException or InvalidOperationException)
            {
                // Beklenen iş kuralı hataları: kullanıcıya mesaj, program devam.
                Console.WriteLine($"✖ {ex.Message}");
            }
            finally
            {
                Console.WriteLine("  [log] işlem defterine yazıldı");
            }
        }
    }
}

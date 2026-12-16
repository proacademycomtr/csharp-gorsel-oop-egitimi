using Egitim.Ortak;

namespace Bolum02.Ornekler;

/// <summary>
/// MESSAGEBOX VE ONAY ALMA
/// =======================
/// WinForms:
///     DialogResult cevap = MessageBox.Show("Silmek istiyor musunuz?", "Onay",
///                                           MessageBoxButtons.YesNo, MessageBoxIcon.Question);
///     if (cevap == DialogResult.Yes) { ... }
///
/// MessageBox bir "modal" penceredir: kullanıcı cevap vermeden kod devam etmez.
/// Aşağıda aynı mantığı konsolda canlandırıyoruz.
/// </summary>
internal static class Ornek04_MessageBoxSimulasyonu
{
    // WinForms'taki DialogResult enum'unun küçük bir kopyası.
    private enum MesajSonucu { Tamam, Evet, Hayir, Iptal }

    public static void Calistir()
    {
        Konsol.Baslik("Onay kutusu");

        string dosya = "odev.txt";

        Console.WriteLine($"'{dosya}' silinmek üzere.");
        MesajSonucu cevap = MesajKutusu($"{dosya} silinsin mi?", true);

        // Sonucu MUTLAKA kontrol et. Kontrol etmezseniz "Hayır" da siler!
        if (cevap == MesajSonucu.Evet)
            Console.WriteLine("Dosya silindi.");
        else
            Console.WriteLine("İşlem iptal edildi.");

        Console.WriteLine();
        Console.WriteLine("Bilgi kutusu örneği:");
        MesajKutusu("Kayıt başarıyla tamamlandı.", false);

        Console.WriteLine();
        Konsol.Bilgi("WinForms karşılığı: MessageBox.Show(...) → DialogResult döner.");
        Konsol.Uyari("Sık hata: 'Hayır' seçeneğini kontrol etmemek. Onay sorusunda her zaman if kullanın.");
    }

    /// <summary>soru=true ise Evet/Hayır, değilse sadece Tamam.</summary>
    private static MesajSonucu MesajKutusu(string metin, bool soru)
    {
        Console.WriteLine();
        Console.WriteLine("  ┌───────────────────────────────────────────┐");
        Console.WriteLine($"  │ {metin}");
        Console.WriteLine("  └───────────────────────────────────────────┘");

        if (!soru) return MesajSonucu.Tamam;

        return Konsol.EvetMi("  Seçiminiz") ? MesajSonucu.Evet : MesajSonucu.Hayir;
    }
}

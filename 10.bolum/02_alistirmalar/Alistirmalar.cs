using Egitim.Ortak;

namespace Bolum10.Alistirmalar;

/// <summary>
/// BÖLÜM 10 ALIŞTIRMALARI — BankaHesabi sınıfını adım adım siz yazacaksınız.
/// Her görev bir öncekinin üzerine eklenir. Takıldığınızda 03_cozumler'e bakın,
/// ama önce kendiniz deneyin: hata yapmak bu dersin parçası.
/// </summary>
internal static class Alistirmalar
{
    /// <summary>GÖREV 1 — `BankaHesabi` sınıfı oluşturun.
    /// • private string _sahip;  private decimal _bakiye;
    /// • Yapıcı: sahip + başlangıç bakiyesi (negatifse 0 kabul et).
    /// • Sahip ve Bakiye özellikleri: Bakiye SADECE okunabilir (private set).
    /// • ParaYatir(decimal) metodu bakiyeyi artırsın.
    /// İpucu: decimal parayı float/double yuvarlama hatasından korur.</summary>
    public static void Gorev1()
    {
        Konsol.Baslik("Görev 1 - Hesap sınıfını oluştur");
        Console.WriteLine("[Görev 1 henüz tamamlanmadı]");
        Console.WriteLine("Hedef çıktı:");
        Console.WriteLine("  Sahip: Ayşe | Bakiye: 1000,00 TL");
    }

    /// <summary>GÖREV 2 — ParaCekme metodu ekleyin.
    /// • Tutar 0 veya negatifse ArgumentException.
    /// • Bakiye yetersizse InvalidOperationException ("Yetersiz bakiye").
    /// • Başarılıysa bakiyeyi azaltın.
    /// Test: 1000 TL bakiyeden 1500 çekmeye çalışın; hata mesajı görün.</summary>
    public static void Gorev2()
    {
        Konsol.Baslik("Görev 2 - Para çekme ve kurallar");
        Console.WriteLine("[Görev 2 henüz tamamlanmadı]");
        Console.WriteLine("Beklenen: önce 700,00 TL, sonra 'Yetersiz bakiye' uyarısı.");
    }

    /// <summary>GÖREV 3 — İşlem geçmişi ekleyin.
    /// • private List<string> _gecmis;
    /// • Her yatırma/çekmede "TARİH  +TUTAR  → BAKİYE" satırı ekleyin.
    /// • GecmisiYazdir() metodu tüm satırları yazdırsın.
    /// İpucu: koleksiyon konusu Bölüm 15'te; şimdilik List&lt;string&gt; yeter.</summary>
    public static void Gorev3()
    {
        Konsol.Baslik("Görev 3 - İşlem geçmişi");
        Console.WriteLine("[Görev 3 henüz tamamlanmadı]");
        Console.WriteLine("Beklenen: 3 işlem satırı + güncel bakiye.");
    }

    /// <summary>GÖZLEM GÖREVÜ 4 — Kapsülleme savunması.
    /// Aşağıdaki iki tasarımı karşılaştırın ve hangisinin neden daha güvenli olduğunu
    /// 3 cümleyle yazın:
    ///   A) public decimal Bakiye;              // herkes yazabilir
    ///   B) public decimal Bakiye { get; private set; }
    /// Sonra A'daki riski gösteren bir kod parçası yazın (bakiye = -999999).</summary>
    public static void Gorev4()
    {
        Konsol.Baslik("Görev 4 - Kapsülleme karşılaştırması");
        Console.WriteLine("[Görev 4 henüz tamamlanmadı]");
        Console.WriteLine("A: bakiye herkese açık → hesap = -999999 yazılabilir, kural yok.");
        Console.WriteLine("B: private set → sadece sınıfın metotları değiştirir, kural korunur.");
    }
}

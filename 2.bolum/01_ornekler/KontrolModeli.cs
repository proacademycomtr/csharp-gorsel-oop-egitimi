namespace Bolum02.Ornekler;

/// <summary>
/// DERS İÇİN MİNİK KONTROL MODELİ
/// ==============================
/// WinForms'taki Label / TextBox / Button'ın çok basitleştirilmiş hâli.
/// Amaç: "kontrol = nesne, tıklama = olay" fikrini konsolda gösterebilmek.
///
/// Gerçek WinForms karşılıkları:
///   MetinKutusu → System.Windows.Forms.TextBox  (özellik: Text)
///   Etiket      → System.Windows.Forms.Label    (özellik: Text)
///   Dugme       → System.Windows.Forms.Button   (olay: Click)
///
/// Not: Bu sınıflar Bölüm 10'da göreceğimiz sınıf/property konusunun ön izlemesidir.
/// </summary>

/// <summary>Kullanıcının yazı yazdığı kutu.</summary>
internal class MetinKutusu
{
    // "_metin" alanı dışarıdan doğrudan değiştirilemez; sadece Metin özelliği ile erişilir.
    private string _metin = "";

    public string Metin
    {
        get { return _metin; }
        set { _metin = value ?? ""; }   // null gelirse boş metne çevir (küçük ama önemli koruma)
    }

    public int MaxUzunluk { get; set; } = 100;

    /// <summary>Kullanıcının yazdığı metni temizler.</summary>
    public void Temizle() => _metin = "";
}

/// <summary>Ekranda yazı gösteren etiket.</summary>
internal class Etiket
{
    public string Metin { get; set; } = "";
}

/// <summary>Tıklanabilir düğme. Tıklandığında bağlı metotları çağırır.</summary>
internal class Dugme
{
    public string Baslik { get; set; } = "Tamam";

    // WinForms karşılığı: public event EventHandler Click;
    // Burada parametresiz Action kullanıyoruz; mantık aynı: "abone olunan metotlar listesi".
    public event Action Tiklandi;

    /// <summary>Gerçek hayatta bunu fare yapar; biz simülasyon için elle çağırıyoruz.</summary>
    public void Tikla()
    {
        Console.WriteLine($"  [düğme tıklandı: {Baslik}]");
        Tiklandi?.Invoke();
    }
}

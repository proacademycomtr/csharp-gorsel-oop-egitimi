using Egitim.Ortak;

namespace Bolum02.Ornekler;

/// <summary>
/// OLAY BAĞLAMA: += ve -=
/// =====================
/// Bir olaya birden fazla metot bağlanabilir. Hepsi, bağlanma sırasıyla çalışır.
/// -= ile bir metodu olaydan çıkarabiliriz (ör. form kapanırken hafızayı rahatlatmak için).
/// </summary>
internal static class Ornek03_OlayBaglama
{
    public static void Calistir()
    {
        Konsol.Baslik("Birden çok olay işleyici");

        var btn = new Dugme { Baslik = "Kaydet" };

        void Birinci() => Console.WriteLine("  1) Birinci(): veri kontrol edildi");
        void Ikinci() => Console.WriteLine("  2) Ikinci(): dosyaya yazıldı");
        void Ucuncu() => Console.WriteLine("  3) Ucuncu(): ekrana bilgi verildi");

        btn.Tiklandi += Birinci;
        btn.Tiklandi += Ikinci;
        btn.Tiklandi += Ucuncu;

        btn.Tikla();

        Console.WriteLine();
        Console.WriteLine("Şimdi Ikinci() metodunu çıkarıyoruz (-=):");
        btn.Tiklandi -= Ikinci;
        btn.Tikla();

        Console.WriteLine();
        Konsol.Bilgi("WinForms'ta olay metodu şu imzaya sahiptir:");
        Console.WriteLine("    private void Btn_Click(object sender, EventArgs e)");
        Console.WriteLine("    sender → olayı tetikleyen kontrol, e → olay bilgisi");
        Konsol.Uyari("Aynı metodu iki kez += ile bağlarsanız iki kez çalışır. Bu, sessiz bir hatadır!");
    }
}

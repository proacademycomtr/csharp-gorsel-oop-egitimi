using Egitim.Ortak;

namespace Bolum04.Ornekler;

/// <summary>
/// TERNARY (?:) VE GİRİŞ DOĞRULAMA
/// ===============================
/// ternary → kosul ? dogruysa : yanlissa
/// Tek satırlık, basit kararlar içindir. İç içe ternary okunmaz; if kullanın.
///
/// Doğrulama (validation): Kullanıcıdan gelen her değeri "kötü niyetli/yanlış" kabul edip kontrol edin.
/// </summary>
internal static class Ornek05_TernaryVeDogrulama
{
    public static void Calistir()
    {
        Konsol.Baslik("Ternary ve giriş doğrulama");

        int yas = Konsol.SayiOku("Yaş", 16, 0, 120);
        string durum = yas >= 18 ? "Yetişkin" : "Çocuk";
        Console.WriteLine($"Durum: {durum}");

        // Basit giriş doğrulama
        string kullanici = Konsol.MetinOku("Kullanıcı adı", "ogrenci");
        string sifre = Konsol.MetinOku("Şifre", "1234");

        bool kullaniciGecerli = kullanici.Length >= 3;
        bool sifreGecerli = sifre.Length >= 4;
        bool dogruGiris = kullanici == "ogrenci" && sifre == "1234";

        // Hata mesajını tek tek göstermek, "hatalı giriş" demekten daha yardımcıdır.
        if (!kullaniciGecerli)
            Konsol.Hata("Kullanıcı adı en az 3 karakter olmalı.");
        else if (!sifreGecerli)
            Konsol.Hata("Şifre en az 4 karakter olmalı.");
        else if (!dogruGiris)
            Konsol.Hata("Kullanıcı adı veya şifre yanlış.");
        else
            Konsol.Basarili("Giriş başarılı. Hoş geldiniz!");

        // üçgen kontrolü: kenarlar pozitif ve üçgen eşitsizliği sağlanmalı
        int a = Konsol.SayiOku("Üçgen 1. kenar", 3, 0, 100);
        int b = Konsol.SayiOku("Üçgen 2. kenar", 4, 0, 100);
        int c = Konsol.SayiOku("Üçgen 3. kenar", 5, 0, 100);

        bool ucgenMi = a + b > c && a + c > b && b + c > a;
        Console.WriteLine(ucgenMi ? "Bu kenarlarla üçgen çizilebilir." : "Bu kenarlarla üçgen çizilemez.");

        Console.WriteLine();
        Konsol.Uyari("Sık hata: yalnızca 'a + b > c' kontrolü yetmez; üç eşitsizliğin hepsi gerekir.");
    }
}

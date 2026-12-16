using Egitim.Ortak;

namespace Bolum04.Cozumler;

internal static class Cozumler
{
    public static void Cozum1()
    {
        Konsol.Baslik("Çözüm 1");

        int sayi = Konsol.SayiOku("Bir sayı", 7);

        // Sıra önemli: 0 özel durumu en üstte, çünkü 0 % 2 == 0 → "çift" derdi.
        if (sayi == 0)
            Console.WriteLine("sıfır");
        else if (sayi % 2 == 0)
            Console.WriteLine("çift");
        else
            Console.WriteLine("tek");

        // NEDEN önce 0? Matematikte 0 çifttir ama günlük dilde "sıfır" demek daha anlaşılır.
    }

    public static void Cozum2()
    {
        Konsol.Baslik("Çözüm 2");

        int vize = Konsol.SayiOku("Vize (0-100)", 70, 0, 100);
        int final = Konsol.SayiOku("Final (0-100)", 80, 0, 100);

        double ortalama = vize * 0.40 + final * 0.60;

        string harf;
        if (ortalama >= 90) harf = "A";
        else if (ortalama >= 80) harf = "B";
        else if (ortalama >= 70) harf = "C";
        else if (ortalama >= 60) harf = "D";
        else if (ortalama >= 50) harf = "E";
        else harf = "F";

        // İki koşul: ortalama da final de yeterli olmalı.
        bool gecti = ortalama >= 50 && final >= 50;

        Console.WriteLine($"Ortalama: {ortalama:0.0} → {harf} ({(gecti ? "Geçti" : "Kaldı")})");

        // NEDEN iki koşul? Sadece ortalamaya bakmak, finalden 20 alan birini geçirebilirdi.
    }

    public static void Cozum3()
    {
        Konsol.Baslik("Çözüm 3");

        string kullanici = Konsol.MetinOku("Kullanıcı adı", "admin");
        string sifre = Konsol.MetinOku("Şifre", "123456");

        bool kullaniciGecerli = kullanici == "admin" || kullanici == "ogretmen";
        bool sifreGecerli = sifre.Length >= 6;

        if (!kullaniciGecerli && !sifreGecerli)
            Konsol.Hata("Kullanıcı adı ve şifre geçersiz.");
        else if (!kullaniciGecerli)
            Konsol.Hata("Kullanıcı adı tanınmadı (admin veya ogretmen olmalı).");
        else if (!sifreGecerli)
            Konsol.Hata($"Şifre en az 6 karakter olmalı (şu an {sifre.Length}).");
        else
            Konsol.Basarili($"Hoş geldiniz, {kullanici}!");

        // NEDEN ayrı mesajlar? Kullanıcıya neyi düzelteceğini söylemek, "hatalı giriş" demekten iyidir.
        // GÜVENLİK NOTU: Gerçek sistemde "kullanıcı yok" demek bilgi sızdırır;
        // orada tek tip "kullanıcı adı veya şifre hatalı" mesajı tercih edilir.
    }

    public static void Cozum4()
    {
        Konsol.Baslik("Çözüm 4");

        int a = Konsol.SayiOku("1. kenar", 3, 0, 1000);
        int b = Konsol.SayiOku("2. kenar", 4, 0, 1000);
        int c = Konsol.SayiOku("3. kenar", 5, 0, 1000);

        // Pozitiflik + üçgen eşitsizliği (üçü birden).
        bool gecerli = a > 0 && b > 0 && c > 0
                       && a + b > c && a + c > b && b + c > a;

        if (!gecerli)
        {
            Konsol.Hata("Bu kenarlarla üçgen çizilemez.");
            return;
        }

        if (a == b && b == c)
            Console.WriteLine("Eşkenar üçgen");
        else if (a == b || a == c || b == c)
            Console.WriteLine("İkizkenar üçgen");
        else
            Console.WriteLine("Çeşitkenar üçgen");

        // NEDEN eşkenar önce? Eşkenar üçgen aynı zamanda ikizkenardır; ilk koşul daha özel.
    }
}

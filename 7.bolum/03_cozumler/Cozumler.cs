using Egitim.Ortak;

namespace Bolum07.Cozumler;

internal static class Cozumler
{
    public static void Cozum1()
    {
        Konsol.Baslik("Çözüm 1");
        double r = Konsol.OndalikOku("Yarıçap", 2);
        if (r < 0) { Konsol.Hata("Yarıçap negatif olamaz."); return; }

        double alan = Math.PI * r * r;
        double cevre = 2 * Math.PI * r;
        Console.WriteLine($"Alan  = {alan:0.00}");
        Console.WriteLine($"Çevre = {cevre:0.00}");
        // NEDEN Math.PI? 3.14 yazmak yuvarlama hatası getirir; hazır sabit daha doğru.
    }

    public static void Cozum2()
    {
        Konsol.Baslik("Çözüm 2");
        string metin = Konsol.MetinOku("Metin", "  merhaba  ");

        string temiz = metin.Trim();
        string buyuk = temiz.ToUpper();
        Console.WriteLine($"'{metin}' → '{buyuk}' ({buyuk.Length})");

        // NEDEN iki ayrı değişken? Her adımı görünür kılmak öğrenmeyi kolaylaştırır.
        // Tek satır da olurdu: Console.WriteLine(metin.Trim().ToUpper().Length);
    }

    public static void Cozum3()
    {
        Konsol.Baslik("Çözüm 3");
        string cumle = Konsol.MetinOku("Cümle", "C# çok kolay");

        string[] kelimeler = cumle.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine($"Kelime sayısı: {kelimeler.Length}");

        string ters = "";
        for (int i = cumle.Length - 1; i >= 0; i--) ters += cumle[i];
        Console.WriteLine($"Tersten: {ters}");

        // NEDEN RemoveEmptyEntries? Çift boşluk yazan kullanıcıda kelime sayısı yanlış çıkmasın.
    }

    public static void Cozum4()
    {
        Konsol.Baslik("Çözüm 4");
        string sifre = Konsol.MetinOku("Şifre", "abc12345");

        bool uzunlukTamam = sifre.Length >= 8;
        bool harfVar = false, rakamVar = false;

        foreach (char c in sifre)
        {
            if (char.IsLetter(c)) harfVar = true;
            if (char.IsDigit(c)) rakamVar = true;
        }

        if (uzunlukTamam && harfVar && rakamVar)
            Konsol.Basarili("Güçlü şifre");
        else
        {
            if (!uzunlukTamam) Konsol.Uyari("En az 8 karakter olmalı.");
            if (!harfVar) Konsol.Uyari("En az 1 harf olmalı.");
            if (!rakamVar) Konsol.Uyari("En az 1 rakam olmalı.");
        }

        // NEDEN tek tek eksik söylüyoruz? "Zayıf şifre" demek kullanıcıya yol göstermez.
    }
}

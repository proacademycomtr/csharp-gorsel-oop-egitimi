using Egitim.Ortak;

namespace Bolum02.Cozumler;

internal static class Cozumler
{
    public static void Cozum1()
    {
        Konsol.Baslik("Çözüm 1");

        string etiket = "";
        string kutu = Konsol.MetinOku("Kutuya yazın", "Ayşe");

        // Düğme tıklamasının karşılığı: bir Action (parametresiz metot).
        Action selamla = () =>
        {
            etiket = "Merhaba " + kutu + "!";
        };

        Console.WriteLine($"Basılmadan önce etiket: '{etiket}'");
        selamla();                       // düğmeye basıldı
        Console.WriteLine($"Basıldıktan sonra: '{etiket}'");

        // NEDEN Action? WinForms'ta düğme olayı da "parametresiz iş" fikridir;
        // sadece imzasında (object sender, EventArgs e) vardır. Mantık aynı.
    }

    public static void Cozum2()
    {
        Konsol.Baslik("Çözüm 2");

        Action tiklandi = null;

        void Kaydedildi() => Console.WriteLine("  1) Kaydedildi()");
        void BilgiVerildi() => Console.WriteLine("  2) BilgiVerildi()");

        tiklandi += Kaydedildi;
        tiklandi += BilgiVerildi;

        Console.WriteLine("İki metot bağlı:");
        tiklandi?.Invoke();

        Console.WriteLine("BilgiVerildi çıkarıldı (-=):");
        tiklandi -= BilgiVerildi;
        tiklandi?.Invoke();

        // NEDEN ?.Invoke()? Olaya hiç metot bağlanmadıysa null olur ve
        // doğrudan Invoke() çağrısı NullReferenceException verir.
    }

    public static void Cozum3()
    {
        Konsol.Baslik("Çözüm 3");

        bool silinsinMi = Konsol.EvetMi("odev.txt dosyası silinsin mi?");

        // NEDEN bool değişkende tuttuk? Sonucu iki kez sormadan kullanmak ve
        // ileride loglamak için. MessageBox.Show sonucunu da böyle saklarsınız.
        if (silinsinMi)
            Console.WriteLine("Dosya silindi.");
        else
            Console.WriteLine("İşlem iptal edildi.");
    }

    public static void Cozum4()
    {
        Konsol.Baslik("Çözüm 4");

        int sayi1 = SayiSor("1. sayı");
        int sayi2 = SayiSor("2. sayı");

        Console.WriteLine($"Toplam: {sayi1 + sayi2}");
    }

    /// <summary>Geçerli bir tam sayı gelene kadar sorar.</summary>
    private static int SayiSor(string etiket)
    {
        while (true)
        {
            Console.Write($"{etiket}: ");
            string cevap = Console.ReadLine();

            if (cevap == null) return 0;   // giriş kapandı

            // TryParse: dönüştürme başarılıysa true ve sayı "out" parametresine yazılır.
            if (int.TryParse(cevap, out int sayi))
                return sayi;

            Konsol.Uyari("  ! Lütfen sadece sayı girin.");
        }

        // NEDEN Parse değil TryParse? int.Parse("abc") istisna fırlatır ve
        // program çöker. Kullanıcı girişi her zaman şüphelidir → TryParse.
    }
}

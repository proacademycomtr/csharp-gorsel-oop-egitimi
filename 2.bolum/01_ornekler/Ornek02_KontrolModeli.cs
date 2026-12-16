using Egitim.Ortak;

namespace Bolum02.Ornekler;

/// <summary>
/// KONTROLLER DE BİRER NESNEDİR
/// ============================
/// Formdaki her kutu, etiket, düğme aslında bir sınıftan üretilmiş nesnedir.
/// Özellikleri vardır (Text, Name, Enabled) ve olayları vardır (Click).
/// Formu "boş bir tuval", kontrolleri de üzerine yerleştirdiğimiz "eşyalar" gibi düşünün.
/// </summary>
internal static class Ornek02_KontrolModeli
{
    public static void Calistir()
    {
        Konsol.Baslik("Kontrolleri elle oluşturuyoruz");

        // 1) Nesneleri üret (WinForms'ta bunu Designer.cs yapar)
        var txtAd = new MetinKutusu { MaxUzunluk = 20 };
        var lblSonuc = new Etiket { Metin = "(henüz tıklanmadı)" };
        var btnSelamla = new Dugme { Baslik = "Selamla" };

        // 2) Olayı bağla
        btnSelamla.Tiklandi += () =>
        {
            // Lambda: kısa, tek kullanımlık olay metodu. Aynı şey:
            //   void Handler() { lblSonuc.Metin = ...; }
            lblSonuc.Metin = "Merhaba " + txtAd.Metin + "!";
            Console.WriteLine("  etiket güncellendi → " + lblSonuc.Metin);
        };

        // 3) Kullanıcı gibi davran
        txtAd.Metin = Konsol.MetinOku("Adınız", "Ayşe");
        Console.WriteLine($"  kutudaki metin: '{txtAd.Metin}' (uzunluk: {txtAd.Metin.Length})");

        btnSelamla.Tikla();

        Console.WriteLine();
        Konsol.Bilgi("Bir kontrolün 'Text' özelliği yoksa ekranda yazı göremezsiniz.");
        Konsol.Bilgi("WinForms'ta bu üç satır Designer.cs içinde otomatik yazılır:");
        Console.WriteLine("    this.btnSelamla.Text = \"Selamla\";");
        Console.WriteLine("    this.btnSelamla.Click += new EventHandler(this.btnSelamla_Click);");
        Console.WriteLine("    this.Controls.Add(this.btnSelamla);");
    }
}

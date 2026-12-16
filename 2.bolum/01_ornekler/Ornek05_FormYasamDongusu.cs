using Egitim.Ortak;

namespace Bolum02.Ornekler;

/// <summary>
/// FORM YAŞAM DÖNGÜSÜ
/// ==================
/// Bir formun hayatı sırayla şöyle ilerler:
///   1) new Form1()        → yapıcı metot, InitializeComponent() kontrolleri kurar
///   2) Load               → form ekrana gelmeden hemen önce (veri yüklemek için ideal)
///   3) Shown              → form göründü
///   4) Click / TextChanged → kullanıcı etkileşimi (defalarca)
///   5) FormClosing        → kapanmadan önce ("kaydetmediniz!" uyarısı için)
///   6) Dispose            → kaynaklar serbest bırakılır
///
/// Bu sırayı bilmek, "neden verim Load'da yüklenmiyor?" sorusunun cevabıdır.
/// </summary>
internal static class Ornek05_FormYasamDongusu
{
    public static void Calistir()
    {
        Konsol.Baslik("Form yaşam döngüsü simülasyonu");

        var lblDurum = new Etiket();
        var btnKaydet = new Dugme { Baslik = "Kaydet" };

        Console.WriteLine("1) Form oluşturuluyor (new Form1)");
        Console.WriteLine("   InitializeComponent() → kontroller hazır");

        Console.WriteLine("2) Load olayı");
        lblDurum.Metin = "Hazır";
        Console.WriteLine($"   durum etiketi: {lblDurum.Metin}");

        btnKaydet.Tiklandi += () =>
        {
            lblDurum.Metin = "Kaydedildi";
            Console.WriteLine("   dugme tıklandı → Kaydet() çalıştı, durum: " + lblDurum.Metin);
        };

        Console.WriteLine("3) Shown olayı → form göründü");
        Console.WriteLine("4) Kullanıcı düğmeye basıyor");
        btnKaydet.Tikla();

        Console.WriteLine("5) FormClosing olayı");
        if (lblDurum.Metin != "Kaydedildi")
            Console.WriteLine("   UYARI: kaydedilmemiş değişiklik var!");

        Console.WriteLine("6) Dispose → form kapanıyor");

        Console.WriteLine();
        Konsol.Bilgi("Pratik kural: Başlangıç verilerini Load'da yükle, kapanış kontrolünü FormClosing'de yap.");
    }
}

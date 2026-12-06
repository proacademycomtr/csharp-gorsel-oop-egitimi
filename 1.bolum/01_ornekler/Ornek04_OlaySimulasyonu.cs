using Egitim.Ortak;

namespace Bolum01.Ornekler;

/// <summary>
/// OLAY (EVENT) MANTIĞINA İLK BAKIŞ
/// ================================
/// Görsel programlamanın kalbi şu cümledir:
///   "Kullanıcı bir şey yaptığında, benim metodum çalışsın."
///
/// WinForms'ta bunu şöyle yazarız:
///     btnHesapla.Click += BtnHesapla_Click;
///
/// Yani "Click olayına benim metodumu EKLE (+=)" deriz.
/// Aşağıda düğme yerine Action (parametresiz metot tutan tip) kullanıyoruz;
/// mantık birebir aynıdır. Bölüm 2'de bunun gerçek form karşılığını göreceğiz.
/// </summary>
internal static class Ornek04_OlaySimulasyonu
{
    // Bir "düğme" düşünelim: tıklandığında bağlı metotları çağırsın.
    private static Action tiklandiOlayi;

    public static void Calistir()
    {
        Konsol.Baslik("Düğme tıklaması simülasyonu");

        // 1) Olaya metot bağlıyoruz. += "abone ol" demektir.
        tiklandiOlayi += DugmeTiklandi;
        tiklandiOlayi += IkinciIslem;

        Console.WriteLine("Düğmeye basılıyor...");
        tiklandiOlayi?.Invoke();       // ?. → olay boşsa hata verme

        Console.WriteLine();
        Konsol.Bilgi("İkinci metodu olaydan çıkarıyoruz (-=).");

        tiklandiOlayi -= IkinciIslem;
        Console.WriteLine("Düğmeye tekrar basılıyor...");
        tiklandiOlayi?.Invoke();

        Console.WriteLine();
        Konsol.Uyari("Sık hata: metodu çağırmak yerine adını yazmayı unutmak.");
        Konsol.Uyari("Yanlış: btn.Click += DugmeTiklandi();   Doğru: btn.Click += DugmeTiklandi;");
    }

    private static void DugmeTiklandi()
    {
        Console.WriteLine("  → DugmeTiklandi() çalıştı: 'Merhaba!' yazıldı.");
    }

    private static void IkinciIslem()
    {
        Console.WriteLine("  → IkinciIslem() çalıştı: sayaç arttı.");
    }
}

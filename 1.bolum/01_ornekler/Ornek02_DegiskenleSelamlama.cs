using Egitim.Ortak;

namespace Bolum01.Ornekler;

/// <summary>
/// DEĞİŞKEN NEDİR? (Bölüm 3'ün ön izlemesi)
/// =========================================
/// Değişken, içine değer koyduğumuz isimli bir kutudur.
///   string  → metin
///   int     → tam sayı
/// Kutunun türünü bir kez söyleriz, sonra adıyla kullanırız.
/// </summary>
internal static class Ornek02_DegiskenleSelamlama
{
    public static void Calistir()
    {
        Konsol.Baslik("Değişkenlerle selamlama");

        // Konsol.MetinOku: boş Enter'a basılırsa varsayılan değeri kullanır.
        string ad = Konsol.MetinOku("Adınız nedir", "Ayşe");
        int yas = Konsol.SayiOku("Yaşınız kaç", 12, 1, 120);

        // 1) "+" ile birleştirme: metin + sayı → metin
        Console.WriteLine("Merhaba " + ad + "! " + yas + " yaşındasın.");

        // 2) String interpolation ($"...") daha okunur ve daha az hata yapılır.
        Console.WriteLine($"Merhaba {ad}! {yas} yaşındasın.");

        // 3) Bu yıl doğum yılını hesaplayalım: int ile işlem yapılabilir.
        int simdikiYil = DateTime.Now.Year;
        int dogumYili = simdikiYil - yas;
        Console.WriteLine($"Yaklaşık doğum yılın: {dogumYili}");

        Konsol.Uyari("Dikkat: Yaş tam sayı (int) olarak saklandı. 12,5 gibi bir değer için double gerekir (Bölüm 3).");
    }
}

// Bu dosyada bilerek "blok namespace" (süslü parantezli) kullanıldı.
// Aynı dosyada iki farklı namespace tanımlanabildiğini göstermek için.
//
// KURAL: Bir .cs dosyasında ya "namespace X;" (dosya kapsamlı) ya da
//        "namespace X { ... }" (blok) kullanılır. İkisi aynı dosyada karışmaz.
namespace Okul.Satis
{
    internal class Sifre
    {
        public void Yaz() => System.Console.WriteLine("  Okul.Satis.Sifre  → satış biriminin şifresi");
    }
}

namespace Okul.Idari
{
    internal class Sifre
    {
        public void Yaz() => System.Console.WriteLine("  Okul.Idari.Sifre  → idari birimin şifresi");
    }
}

namespace Egitim.Ortak;

/// <summary>
/// Her bölümdeki örnekleri numaralı bir menü ile çalıştırır.
///
/// Bu dosya sayesinde her bölümün Program.cs dosyası yalnızca
/// "hangi örnekler var?" sorusunu cevaplar; geri kalan iş burada yapılır.
/// (Bölüm 10'da göreceğiniz "sınıfları tekrar kullanma" fikrinin küçük bir örneği.)
/// </summary>
public static class Sunum
{
    public static void Calistir(string baslik, params (string Ad, Action Islem)[] adimlar)
    {
        Konsol.Basla(baslik);

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Çalıştırmak istediğiniz örneği seçin:");
            for (int i = 0; i < adimlar.Length; i++)
                Console.WriteLine($"  {i + 1}) {adimlar[i].Ad}");
            Console.WriteLine("  0) Çıkış");

            int secim = Konsol.SayiOku("Seçiminiz", 0, 0, adimlar.Length);

            if (secim == 0)
            {
                Console.WriteLine("Görüşmek üzere!");
                return;
            }

            Console.WriteLine();
            try
            {
                adimlar[secim - 1].Islem();
            }
            catch (Exception ex)
            {
                // Örnek içinde yakalanmayan bir hata olursa menü çökmesin.
                // Not: Gerçek projelerde hatayı yakalamak kadar "anlamlı mesaj" yazmak da önemlidir.
                Konsol.Hata($"Beklenmeyen hata ({ex.GetType().Name}): {ex.Message}");
            }

            Console.WriteLine();
            Konsol.Bekle();

            if (Konsol.GirisKapandi) return; // Örnek otomatik çalıştırıldıysa menüyü kapat.
        }
    }
}

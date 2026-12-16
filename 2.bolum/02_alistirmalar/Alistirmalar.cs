using Egitim.Ortak;

namespace Bolum02.Alistirmalar;

/// <summary>
/// BÖLÜM 2 ALIŞTIRMALARI
/// WinForms olmadan da olay mantığını çalışabilmeniz için Action ve metotlarla yazılmıştır.
/// </summary>
internal static class Alistirmalar
{
    /// <summary>
    /// GÖREV 1 — Bir "metin kutusu" ve bir "etiket" düşünün.
    /// Kullanıcıdan ad alın, "Selamla" düğmesine basıldığında etikete
    /// "Merhaba <ad>!" yazdırın.
    /// Beklenen: düğmeye basmadan önce etiket boş, bastıktan sonra dolu.
    /// </summary>
    public static void Gorev1()
    {
        Konsol.Baslik("Görev 1 - Kutudan etikete aktar");

        string etiket = "";
        string kutu = Konsol.MetinOku("Kutuya yazın", "Ayşe");

        // TODO 1: "Selamla" işlemini temsil eden bir Action tanımlayın,
        //         içinde etiket = "Merhaba " + kutu + "!"; yapın ve çağırın.
        //         Sonra etiketi yazdırın.

        Console.WriteLine($"[Görev 1 henüz tamamlanmadı] etiket: '{etiket}'");
    }

    /// <summary>
    /// GÖREV 2 — Bir düğmeye iki metot bağlayın: biri "kaydedildi", diğeri "bilgi verildi" yazsın.
    /// İkisinin de sırayla çalıştığını gösterin. Sonra ikinci metodu olaydan çıkarın (-=)
    /// ve düğmeye tekrar basıldığında sadece birincisinin çalıştığını gösterin.
    /// </summary>
    public static void Gorev2()
    {
        Konsol.Baslik("Görev 2 - İki olay bağla, birini kaldır");

        // TODO 2: Önce "Action tiklandi = null;" tanımlayın, sonra += ile iki
        //         metot/lambda bağlayın, Invoke edin; sonra -= ile birini çıkarıp
        //         tekrar Invoke edin.

        Console.WriteLine("[Görev 2 henüz tamamlanmadı]");
    }

    /// <summary>
    /// GÖREV 3 — "odev.txt dosyası silinsin mi?" diye sorun (Konsol.EvetMi).
    /// Evet ise "Dosya silindi.", Hayır ise "İşlem iptal edildi." yazdırın.
    /// Ekstra: kullanıcı 'e' yerine 'E' veya 'evet' yazarsa da çalışsın (Konsol.EvetMi hallediyor).
    /// </summary>
    public static void Gorev3()
    {
        Konsol.Baslik("Görev 3 - Silme onayı");

        // TODO 3: Onay alın ve sonuca göre iki farklı mesaj yazdırın.

        Console.WriteLine("[Görev 3 henüz tamamlanmadı]");
    }

    /// <summary>
    /// GÖREV 4 — İki sayı isteyin. Kullanıcı harf yazarsa program çökmesin;
    /// "Lütfen sayı girin" uyarısı verip tekrar sorsun. Geçerli iki sayının toplamını yazdırın.
    /// İpucu: int.TryParse. (Konsol.SayiOku bunu zaten yapıyor; bu görevde kendiniz yazın!)
    /// </summary>
    public static void Gorev4()
    {
        Konsol.Baslik("Görev 4 - Güvenli sayı girişi");

        // TODO 4: Döngü içinde Console.ReadLine + int.TryParse kullanın.
        //         Hatalı girişte uyarı verip döngüye devam edin.

        Console.WriteLine("[Görev 4 henüz tamamlanmadı]");
    }
}

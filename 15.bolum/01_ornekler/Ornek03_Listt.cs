using Egitim.Ortak;

namespace Bolum15.Ornekler;

/// <summary>
/// LIST&lt;T&gt;
/// ==========
/// En çok kullanılan koleksiyon: sıralı, indeksli, boyutu büyüyebilir.
/// Diziden farkı: Add/Remove ile boyut değişir, hazır metotlar vardır.
///
/// Count = eleman sayısı · Capacity = ayrılmış yer (performans detayı).
/// </summary>
internal static class Ornek03_Listt
{
    public static void Calistir()
    {
        Konsol.Baslik("List<T>");

        var notlar = new List<int> { 85, 42, 91, 67, 50 };
        Console.WriteLine($"Başlangıç: {string.Join(", ", notlar)} · Count={notlar.Count}");

        // 1) Ekleme
        notlar.Add(78);
        notlar.Insert(0, 100);          // başa ekle
        Console.WriteLine($"Ekleme sonrası: {string.Join(", ", notlar)}");

        // 2) Arama
        Console.WriteLine($"67 var mı? {notlar.Contains(67)} · indeksi: {notlar.IndexOf(67)}");
        Console.WriteLine($"İlk 60'tan büyük: {notlar.Find(n => n > 60)}");

        // 3) Filtreleme (yeni liste döner, orijinal bozulmaz)
        List<int> gecenler = notlar.FindAll(n => n >= 60);
        Console.WriteLine($"Geçenler: {string.Join(", ", gecenler)}");

        // 4) Sıralama
        notlar.Sort();
        Console.WriteLine($"Küçükten büyüğe: {string.Join(", ", notlar)}");
        notlar.Reverse();
        Console.WriteLine($"Büyükten küçüğe: {string.Join(", ", notlar)}");

        // 5) Silme
        bool silindi = notlar.Remove(42);       // değere göre
        Console.WriteLine($"42 silindi mi? {silindi} → {string.Join(", ", notlar)}");
        notlar.RemoveAt(0);                     // indekse göre
        Console.WriteLine($"İlk eleman silindi: {string.Join(", ", notlar)}");

        // 6) İstatistik
        Console.WriteLine($"\nOrtalama: {notlar.Average():N1} · En yüksek: {notlar.Max()} · En düşük: {notlar.Min()}");
        Console.WriteLine($"Toplam: {notlar.Sum()}");

        // 7) Döngü sırasında silme tuzağı
        var kopya = new List<int>(notlar);
        foreach (int n in kopya)
            if (n < 60) notlar.Remove(n);       // kopyada geziyoruz → güvenli
        Console.WriteLine($"\n60 altı temizlendi: {string.Join(", ", notlar)}");

        Console.WriteLine();
        Konsol.Bilgi("FindAll/Where yeni liste döndürür; orijinali değiştirmez. Yan etkisiz kod daha güvenli.");
        Konsol.Uyari("Sık hata: foreach içinde aynı listeyi Remove etmek → InvalidOperationException. Kopya veya RemoveAll.");
        Konsol.Bilgi("RemoveAll(n => n < 60) tek satırda aynı işi yapar; foreach'ten daha okunur.");
    }
}

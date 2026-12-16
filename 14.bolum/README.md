# Bölüm 14 — Dosya ve Klasör İşlemleri

**Süre:** 4 ders saati · **Ön koşul:** Bölüm 13 (hata yönetimi)

> Program kapandığında bellekteki her şey silinir. Kalıcı olması için **diske** yazmak gerekir.
> Bu bölümde metin dosyası, satır satır okuma, bayt (byte) işlemleri, klasör yönetimi ve CSV görüyoruz.
>
> Tüm örnekler `%TEMP%/csharp-egitim` klasöründe çalışır; proje klasörünüz kirlenmez.
> Yolu ekrana yazdırıyoruz; dosyaları oradan inceleyebilirsiniz.

## Öğrenme hedefleri

- `File.WriteAllText / ReadAllText / AppendAllText / Exists` ile hızlı metin işlemleri yapar.
- `StreamWriter` / `StreamReader` ile satır satır yazar/okur, `using` ile kaynağı kapatır.
- `FileStream` ile bayt düzeyinde okuma/yazma yapar.
- `Directory` ile klasör oluşturur, listeler, taşır, siler.
- `Path.Combine` ile platformdan bağımsız yol kurar.
- CSV gibi basit metin formatlarını yazar/okur; ayraç ve kaçış karakterlerini bilir.
- Dosya işlemlerinde `try/catch` ve `File.Exists` kontrolünü doğru kullanır.

## Adım adım ders akışı

| Dk | Adım | Ne yapılır? |
|---|---|---|
| 0-40 | File | **01**: yaz, oku, ekle, var mı? |
| 40-80 | StreamReader/Writer | **02**: satır satır, UTF-8, using |
| 80-110 | FileStream | **03**: baytlar, kopyalama |
| 110-145 | Directory | **04**: klasör, listeleme, silme |
| 145-175 | CSV | **05**: kayıt formatı |
| 175-200 | Alıştırma | `02_alistirmalar` |
| 200-240 | Çözüm + mini proje | Günlük uygulaması |

## Kavram özeti

```csharp
string klasor = Path.Combine(Path.GetTempPath(), "csharp-egitim");
Directory.CreateDirectory(klasor);                 // yoksa oluştur, varsa hata vermez
string yol = Path.Combine(klasor, "notlar.txt");

File.WriteAllText(yol, "ilk satır\n");             // üzerine yazar
File.AppendAllText(yol, "ikinci satır\n");         // sonuna ekler
Console.WriteLine(File.ReadAllText(yol));          // tümü

if (File.Exists(yol))
{
    foreach (string satir in File.ReadLines(yol))  // belleğe tamamını almadan
        Console.WriteLine(satir);
}

using var yazici = new StreamWriter(yol, append: true, Encoding.UTF8);
yazici.WriteLine("üçüncü satır");                  // Dispose → flush + close
```

| Araç | Ne zaman? |
|---|---|
| `File.ReadAllText` | Küçük dosya, tek seferde |
| `File.ReadLines` | Büyük dosya, satır satır (tembel) |
| `StreamReader/Writer` | Döngü içinde yazma, kodlama kontrolü |
| `FileStream` | Binary veri, bayt kontrolü |
| `Directory.GetFiles` | Klasör içeriği listeleme |
| `Path.Combine` | Yol birleştirme (Windows `\`, Linux `/`) |

**Sık hatalar**
- `using` kullanmamak → dosya kilitli kalır, sonraki okuma `IOException` verir.
- `File.Exists` kontrolünü yarış koşulu sanmak → kontrol ile açma arasında dosya silinebilir; yine `try/catch` gerekir.
- Yolu elle `klasor + "\\" + dosya` diye birleştirmek → `Path.Combine` kullanın.
- `ReadAllLines` ile 2 GB dosyayı okumak → `ReadLines` kullanın.
- CSV'de virgül içeren metni tırnaksız yazmak → alanlar kayar; tırnak veya farklı ayraç kullanın.

## Dosya haritası

| Yol | İçerik |
|---|---|
| `01_ornekler/Ornek01_FileIleOkumaYazma.cs` | yaz/oku/ekle/var mı |
| `01_ornekler/Ornek02_StreamwriterStreamreader.cs` | satır satır, UTF-8 |
| `01_ornekler/Ornek03_Filestream.cs` | bayt düzeyi |
| `01_ornekler/Ornek04_DirectoryIslemleri.cs` | klasör yönetimi |
| `01_ornekler/Ornek05_CsvKayit.cs` | CSV yaz/oku |

## Mini proje: Günlük Defteri

Tarih, ruh hali ve not; dosyaya kalıcı kayıt, listeleme, arama, silme, istatistik.
Yönerge: [`04_mini_proje/README.md`](04_mini_proje/README.md)

⬅️ [Bölüm 13](../13.bolum/README.md) · ➡️ [Bölüm 15 — Generic ve Koleksiyonlar](../15.bolum/README.md)

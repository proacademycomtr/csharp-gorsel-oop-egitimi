# C# ile Görsel ve Nesne Tabanlı Programlama

Çocuklar ve yeni başlayanlar için **sıfırdan ileri seviyeye** C# eğitimi.
15 bölüm, her bölümde çalışan örnekler, alıştırmalar, açıklamalı çözümler ve mini proje.

> **Bu depo kimin için?**
> - Hiç kod yazmamış 12+ yaş öğrenciler (veli/eğitmen desteğiyle 10+)
> - C# temellerini düzenli bir sırayla tekrar etmek isteyen yetişkinler
> - Sınıfta kullanacak eğitmenler (her bölüm kendi başına bir ders planıdır)

<!-- ACIK-BOLUMLER:BAS -->
> **Şu an açık bölüm(ler): 1, 2** — `1.bolum`, `2.bolum`
> Diğer bölümler ders anlatıldıkça sırayla açılır; açılmayan bölümün klasörü depoda bulunmaz.
<!-- ACIK-BOLUMLER:SON -->

---

## İçindekiler

1. [Hızlı Başlangıç](#hızlı-başlangıç)
2. [Klasör Düzeni (Her Bölümde Aynı)](#klasör-düzeni-her-bölümde-aynı)
3. [Müfredat Haritası](#müfredat-haritası)
4. [Öğrenme Yolu](#öğrenme-yolu)
5. [Nasıl Çalıştırılır?](#nasıl-çalıştırılır)
6. [Mevcut Durum Teşhis Raporu](#mevcut-durum-teşhis-raporu)
7. [Düzeltilen Hatalar](#düzeltilen-hatalar)
8. [Windows Forms (Görsel) Örnekleri](#windows-forms-görsel-örnekleri)
9. [Değerlendirme ve İlerleme](#değerlendirme-ve-ilerleme)
10. [Eğitmen Materyalleri](#eğitmen-materyalleri)

---

## Hızlı Başlangıç

```bash
# 1) .NET SDK 8.0 (veya üzeri) kurulu olmalı: https://dotnet.microsoft.com/download
dotnet --version

# 2) Depoyu indirin
git clone https://github.com/proacademycomtr/csharp-gorsel-oop-egitimi.git
cd csharp-gorsel-oop-egitimi

# 3) Her şeyin derlendiğini görün
dotnet build Egitim.sln

# 4) İlk bölümün örneklerini çalıştırın
dotnet run --project 1.bolum/01_ornekler
```

Kurulum, editör seçimi ve sık görülen hatalar için: **[KURULUM.md](KURULUM.md)**

---

## Klasör Düzeni (Her Bölümde Aynı)

Her bölüm (`1.bolum` … `15.bolum`) şu yapıya sahiptir:

| Klasör / Dosya | Ne işe yarar? |
|---|---|
| `README.md` | Öğrenme hedefleri, ön koşullar, adım adım ders akışı, kavram özeti, sık yapılan hatalar |
| `01_ornekler/` | Konuyu adım adım gösteren kısa, çalışan C# örnekleri (numaralı menü ile) |
| `02_alistirmalar/` | Öğrencinin kendi başına tamamlayacağı görevler (kod iskeleti hazır, `TODO` doldurulacak) |
| `03_cozumler/` | Alıştırmaların açıklamalı çözümleri + "neden böyle yapıldı?" notları |
| `04_mini_proje/` | Bölüm sonu uygulamalı proje yönergesi ve başlangıç iskeleti |

**Ortak dosyalar**

| Klasör | Ne işe yarar? |
|---|---|
| `Ortak/` | Bütün bölümlerin kullandığı küçük yardımcı kütüphane (`Konsol`, `Sunum`) |
| `Egitim.sln` | 60 projeyi birlikte derleyen çözüm dosyası |
| `KURULUM.md` | SDK, editör, WinForms ve sorun giderme rehberi |

> **Not:** Bölüm klasörlerindeki eski Visual Studio 2010 projeleri (ör. `3.bolum/bolum6Degiskenler`)
> **arşiv** olarak korunmuştur. Güncel ve derlenebilir içerik yukarıdaki 4 standart klasördedir.
> Arşiv kodlarının düzeltilmiş, modern karşılıkları yeni örneklerin içindedir.

---

## Müfredat Haritası

Toplam **63 ders saati** (1 ders saati = 45 dk ders + 15 dk uygulama) + final projesi için 8 saat.

### Aşama 1 — Temeller (10 saat)

| # | Klasör | Konu | Kazanımlar | Süre | Mini Proje |
|---|---|---|---|---|---|
| 1 | `1.bolum` | Kurulum, IDE, ilk program | Editör kurulumu, `Main`, derleme/çalıştırma, hata mesajı okuma, konsol çıktısı | 3 sa | Kendini Tanıt |
| 2 | `2.bolum` | Proje yapısı, form ve olay mantığı | Solution/proje/namespace, WinForms formu, kontrol, `Click` olayı, `MessageBox` | 4 sa | Hesap Makinesi Formu |
| 3 | `3.bolum` | Değişkenler ve veri tipleri | `int/double/string/bool/char`, kapsam (lokal/global/blok), `const`, dönüşümler, boxing | 3 sa | Kişi Kartı |

### Aşama 2 — Kontrol Akışı ve Metotlar (12 saat)

| # | Klasör | Konu | Kazanımlar | Süre | Mini Proje |
|---|---|---|---|---|---|
| 4 | `4.bolum` | Operatörler ve karar yapıları | Aritmetik/karşılaştırma/mantık, `if-else`, `switch`, ternary, doğrulama | 4 sa | Not Değerlendirme |
| 5 | `5.bolum` | Döngüler | `for`, `while`, `do-while`, iç içe döngüler, `break/continue`, birikimli hesap | 4 sa | Sayı Tahmin Oyunu |
| 6 | `6.bolum` | Metotlar | Parametre, dönüş değeri, aşırı yükleme, `ref/out`, özyineleme, temiz isimlendirme | 4 sa | Metot Kütüphanesi |

### Aşama 3 — Hazır Sınıflar, Diziler, Algoritmalar (12 saat)

| # | Klasör | Konu | Kazanımlar | Süre | Mini Proje |
|---|---|---|---|---|---|
| 7 | `7.bolum` | `Math` ve `String` sınıfları | Hazır sınıf kullanımı, yuvarlama, metin işleme, `Split/Replace/Substring` | 3 sa | Metin İstatistik Aracı |
| 8 | `8.bolum` | Diziler | Tek/iki boyutlu dizi, `Length`, döngüyle gezinme, `Sort/Reverse/IndexOf` | 4 sa | Sınıf Not Defteri |
| 9 | `9.bolum` | Dizi algoritmaları | Doğrusal/ikili arama, sıralama, asal/fibonacci, sayı sistemi dönüşümü | 5 sa | Algoritma Laboratuvarı |

### Aşama 4 — Nesne Tabanlı Programlama (15 saat)

| # | Klasör | Konu | Kazanımlar | Süre | Mini Proje |
|---|---|---|---|---|---|
| 10 | `10.bolum` | Sınıf, nesne, kapsülleme | `class`, nesne üretimi, alan/property, `get/set` doğrulama, yapıcı/yıkıcı, `static`, `this` | 6 sa | Banka Hesabı |
| 11 | `11.bolum` | Kalıtım, polimorfizm, soyutlama | `:`, `base`, `virtual/override`, `abstract`, `interface`, çok biçimlilik | 6 sa | Şekil Stüdyosu |
| 12 | `12.bolum` | `struct` ve `enum` | Değer/referans tipi farkı, `struct` tasarımı, `enum`, `ToString`, `[Flags]` | 3 sa | Kafe Sipariş Fişi |

### Aşama 5 — Dayanıklılık, Kalıcılık, Koleksiyonlar (14 saat)

| # | Klasör | Konu | Kazanımlar | Süre | Mini Proje |
|---|---|---|---|---|---|
| 13 | `13.bolum` | Hata yönetimi | `try/catch/finally`, çoklu `catch`, `throw`, özel istisna sınıfı, iş kuralı doğrulama | 4 sa | Kütüphane Ödünç Sistemi |
| 14 | `14.bolum` | Dosya ve klasör işlemleri | `File`, `Directory`, `FileStream`, `StreamReader/Writer`, CSV kayıt, `using` | 4 sa | Günlük Defteri (kalıcı) |
| 15 | `15.bolum` | Generic'ler ve koleksiyonlar | Generic metot/sınıf, `List<T>`, `Stack<T>`, `Queue<T>`, `Dictionary<K,V>` | 6 sa | **FİNAL:** Öğrenci Yönetim Sistemi |

**Final projesi (8 saat):** `15.bolum/04_mini_proje` — OOP + koleksiyon + dosya + hata yönetimini
birleştiren, menüden kullanılan tam bir uygulama.

---

## Öğrenme Yolu

```
Bölüm 1-3            Bölüm 4-6              Bölüm 7-9
Kurulum, IDE    →    Karar + döngü     →    Hazır sınıflar,
değişkenler          metotlar               diziler, algoritma
                                                        │
                                                        ▼
Bölüm 13-15          Bölüm 10-12
Hata, dosya,    ←    Sınıf/nesne, kalıtım,
koleksiyon           polimorfizm, enum
(final proje)
```

Her bölüm şu ritimle ilerler:

1. **Oku** — `README.md` (10-15 dk)
2. **İzle** — `dotnet run --project N.bolum/01_ornekler`, menüden örnekleri tek tek çalıştır (20-25 dk)
3. **Yap** — `02_alistirmalar` görevlerini kendin tamamla (30-40 dk)
4. **Karşılaştır** — `03_cozumler` ile kontrol et; farklıysa "neden?" sorusunu cevapla (10 dk)
5. **Birleştir** — `04_mini_proje` (30-45 dk)

---

## Nasıl Çalıştırılır?

```bash
# Bir bölümün örnekleri
dotnet run --project 1.bolum/01_ornekler

# Alıştırmalar (TODO'ları doldurduktan sonra)
dotnet run --project 1.bolum/02_alistirmalar

# Çözümler (açıldıysa)
dotnet run --project 1.bolum/03_cozumler

# Mini proje
dotnet run --project 1.bolum/04_mini_proje
```

Her proje bir **numaralı menü** açar. `0` yazarak çıkabilirsiniz.
Örneklerde boş `Enter`'a basarsanız varsayılan değer kullanılır (ör. sayı sorusunda `5`).

---

## Mevcut Durum Teşhis Raporu

Depo düzenlenmeden önce yapılan tarama:

| Bulgu | Ayrıntı |
|---|---|
| Klasör sayısı | 15 (`1.bolum` … `15.bolum`), numaralandırma doğru ama sıra karışık (9, 15, 11, 13…) |
| Eski proje sayısı | 200 proje + 200 çözüm dosyası, 1.000'den fazla `.cs`; her biri `bin/`, `obj/`, `.suo` ile birlikte |
| Hedef platform | .NET Framework 4.5 / 4.5.2 (Visual Studio 2010/2012), yalnızca Windows |
| Kod stili | `Main` içine gömülü, yorumsuz, Türkçe/İngilizce karışık isimler (`topla1n`, `bolum6Degiskenler`) |
| Aynı konu tekrarı | Bölüm 3–5 arasında aynı "1'den n'e topla" örneği 3 kez, farklı isimlerle |
| Çalışmayan kod | `soyutSinif` (abstract metot, abstract olmayan sınıfta), sabit `C:\uygulama\test.txt` yolu, `Console.Read()` sonrası kapanmayan akış |
| Öğretim materyali | Hiçbir klasörde README, alıştırma, çözüm veya proje yönergesi yok |
| Sürüm kontrolü | Git deposu yok, `.gitignore` yok (bin/obj çıktıları da depolanacaktı) |

**Yapılan düzenleme:** Eski projeler silinmedi (arşiv), üzerine her bölüm için standart
4 klasörlü öğretim yapısı eklendi. Tüm yeni kod .NET 8 ile derlenir ve Windows/macOS/Linux'ta çalışır.

---

## Düzeltilen Hatalar

| Eski örnek | Sorun | Yeni karşılığı |
|---|---|---|
| `10.bolum/setGet` | `public bool hata` alanı dışarıdan değiştirilebiliyor; kapsülleme bozuk | `Ornek02_PropertyIleKapsulleme` — `set` içinde doğrulama, `try/catch` ile anlamlı hata |
| `11.bolum/soyutSinif` | `abstract` metot, `abstract` olmayan sınıfta → **derlenmez** | `Ornek03_SoyutSinifAbstract` — `abstract class Sekil` + `override` |
| `11.bolum/interfaceKalitim` | Arayüz üyeleri gövdesiz, uygulama sınıfı eksik | `Ornek05_ArayuzInterface` — `ISekil` + `Dikdortgen/Daire` uygulamaları |
| `14.bolum/*` | Sabit `C:\uygulama\...` yolu; macOS/Linux'ta çalışmaz | `Ornek01_FileIleOkumaYazma` — `Path.Combine` ile geçici klasör |
| `13.bolum/istisna` | `catch (Exception)` her şeyi yutuyor, öğretici değil | `Ornek02_CokluCatchVeFiltre` — özel catch sırası + `finally` |
| `10.bolum/soyutlama` | `toplamGoster()` metot adı karışık; alan doğrudan değiştirilebilir | `Ornek01_SinifVeNesne` — property + anlamlı metot adları |
| `12.bolum/enumOrnek` | `enum` içeride, anlamlı kullanım yok | `Ornek03_EnumTemelleri` — ayrı `enum`, `switch` ile eşleme |
| `15.bolum/koleksiyonList` | `Reverse()` sonra `Sort()` → ters çevirme etkisi kayboluyor (mantık hatası) | `Ornek03_Listt` — adımlar ayrı ayrı gösterilir, çıktı yorumlanır |

---

## Windows Forms (Görsel) Örnekleri

Dersin "Görsel" kısmı **Windows Forms** ile anlatılır. WinForms yalnızca Windows'ta çalışır
(.NET 8'de `net8.0-windows` hedefi gerekir). Bu yüzden:

- Konsol projeleri **her işletim sisteminde** çalışır ve doğrulanmıştır.
- Form kodları `Forms/` alt klasöründe **tam ve kopyalanmaya hazır** durur; derlemeye dahil edilmez.
- Windows'ta: Visual Studio → *Windows Forms App (.NET)* projesi aç → dosyaları kopyala → çalıştır.

Form içeren bölümler: **2** (form + kontroller + olaylar), **10** (sınıf + doğrulama + form),
**11** (kalıtım/polimorfizm ile şekil stüdyosu formu). 12-15 konsol uygulamalarıdır.

Her form örneğinin konsol karşılığı da vardır; böylece Windows olmadan da olay (event)
mantığını `Action`/`delegate` üzerinden görebilirsiniz.

---

## Değerlendirme ve İlerleme

Her bölüm sonunda kendinize sorun:

- [ ] Örnekleri **yazmadan** okuyup ne yaptığını anlatabiliyor muyum?
- [ ] Alıştırmaları çözüm dosyasına bakmadan bitirdim mi?
- [ ] Mini projeyi en az bir kez **kendi cümlelerimle** genişlettim mi?
- [ ] Bölümdeki "Sık yapılan hatalar" listesindeki hatalardan birini kendim yaptım mı, nedenini biliyor muyum?

**Seviye testi:** `15.bolum/04_mini_proje` finalini çözümüne bakmadan tamamlayan öğrenci,
C# temelleri + OOP konularında başlangıç-orta seviyeyi tamamlamış sayılır.

---

## Eğitmen Notları

- Her bölüm tek ders (3-6 saat) olarak planlandı; 12+ yaş grubunda 2 oturuma bölün.
- Bölüm 10-11 en kritik eşik: burada yavaşlayın, bol bol "gerçek hayattan nesne" örneği isteyin.
- `03_cozumler` klasörünü öğrenciye **erken vermeyin**; önce `02_alistirmalar` üzerinde 15 dk çalışsın.
- Kod okuma alışkanlığı için her derste 5 dk "bu kod ne yapıyor?" turu yapın.

---

## Eğitmen Materyalleri

Her bölümün **ders planı**, **10 soruluk quiz + cevap anahtarı** ve **mini proje rubriği**
öğretmene özel olarak tutulur; cevap anahtarları herkese açık depoya **konmaz**.

- Ders planı ve ölçme politikası: 16 haftalık takvim, %30 quiz + %70 proje, rubrik uygulama kuralları.
- Rubrik puanları, ilgili bölümün `04_mini_proje/README.md` dosyasındaki ölçütlerle birebir aynıdır.

> Eğitmen dosyalarını öğrenciyle paylaşmayın; cevap anahtarları öğretmen içindir.

---

## Lisans

Eğitim amaçlı kullanım için hazırlanmıştır. Derslerde, atölyelerde ve okullarda serbestçe kullanılabilir.

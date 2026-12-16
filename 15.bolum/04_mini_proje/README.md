# FİNAL PROJESİ — Öğrenci Yönetim Sistemi

**Süre:** 8 saat · **Kapsam:** Bölüm 1-15'in tamamı

## Senaryo

Bir kurs merkezi, öğrencilerini tek bir konsol uygulamasıyla yönetmek istiyor:
kayıt, not girişi, ortalama, sıralama, arama, silme ve **program kapansa da kaybolmayan** veri.

Bu proje; sınıf, kapsülleme, kalıtım/arayüz (isteğe bağlı), istisna, dosya ve koleksiyon
bilgilerini bir arada kullanır. **Baştan sona kendi başınıza yazın**; çözüm olarak
`Program.cs` + `OgrenciYonetimi.cs` dosyaları yol gösterir.

## Özellikler (zorunlu)

| # | Özellik | Kullanılan konu |
|---|---|---|
| 1 | Öğrenci ekle (no, ad, soyad) | sınıf, kapsülleme, `List`/`Dictionary` |
| 2 | Aynı no ile ikinci kayıt reddi | özel istisna |
| 3 | Not ekle (0-100 doğrulaması) | guard clause |
| 4 | Öğrenci sil / ad güncelle | koleksiyon işlemleri |
| 5 | Liste: no, ad, not sayısı, ortalama | hesaplanan özellik |
| 6 | Ortalamaya göre sıralı liste | `OrderByDescending` |
| 7 | Ada göre arama | `Where` + `Contains` |
| 8 | Sınıf istatistikleri (ortalama, geçen sayısı, en başarılı) | LINQ |
| 9 | CSV'ye kaydet / açılışta yükle | dosya, kültür, ayrıştırma |
| 10 | Menü hiçbir hatalı girişte çökmez | `try/catch` |

## İş kuralları

- Not `0-100` aralığında; geçme notu **50**.
- Öğrenci numarası pozitif ve **benzersiz**.
- Ad/soyad boş olamaz; baş/son boşluklar temizlenir.
- Notu olmayan öğrencinin ortalaması `0` kabul edilir, listelemede "not yok" yazar.
- CSV biçimi: `No;Ad;Soyad;Not1,Not2,Not3`

## Dosya yapısı (öneri)

```
04_mini_proje/
├── README.md
├── Ogrenci.cs            // Ogrenci + OgrenciYokException + TekrarlananNoException
├── OgrenciYonetimi.cs    // CRUD + istatistik + Kaydet/Yukle
└── Program.cs            // demo + menü
```

## Değerlendirme (100 puan)

| Ölçüt | Puan |
|---|---|
| Ekleme/silme/güncelleme doğru, no benzersizliği korunuyor | 20 |
| Not doğrulama ve ortalama/geçme hesabı | 15 |
| Sıralama, arama, istatistik | 15 |
| Kaydet/Yükle çalışıyor, bozuk satır atlanıyor | 20 |
| Menü hatalı girişte çökmüyor, mesajlar anlaşılır | 10 |
| Kapsülleme (alanlar private, kurallar sınıfta) | 10 |
| İsimlendirme, yorumlar, dosya düzeni | 10 |

## Teslimden önce kontrol listesi

- [ ] Negatif no, boş ad, 101 not → hepsi reddediliyor.
- [ ] Aynı no iki kez → anlamlı hata.
- [ ] Programı kapatıp açtım → veriler yerinde.
- [ ] CSV'ye elle bozuk satır ekledim → program çökmedi, satır atlandı.
- [ ] `dotnet build` → 0 hata, 0 uyarı.

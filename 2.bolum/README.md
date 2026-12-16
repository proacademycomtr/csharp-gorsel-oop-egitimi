# Bölüm 2 — Proje Yapısı, Form ve Olay (Event) Mantığı

**Süre:** 4 ders saati · **Seviye:** Başlangıç · **Ön koşul:** Bölüm 1

> Bu bölüm dersin adındaki **"Görsel"** kelimesinin karşılığıdır: ekranda gördüğümüz
> düğme, metin kutusu ve etiket aslında birer **nesnedir**; tıklama ise bir **olaydır**.
> Form kodları yalnızca Windows'ta çalıştığı için her konunun konsol karşılığını da yazdık.

## Öğrenme hedefleri

- Solution / proje / namespace / class hiyerarşisini açıklayabilir.
- Bir WinForms formunun `Form1.cs` + `Form1.Designer.cs` iş bölümünü anlatabilir.
- `Label`, `TextBox`, `Button` kontrollerinin ortak özelliklerini (`Text`, `Name`, `Enabled`) bilir.
- `Click` olayına metot bağlamayı (`+=`) ve çıkarmayı (`-=`) yapabilir.
- `MessageBox.Show` ile kullanıcıdan onay alıp sonuca göre işlem yapabilir.
- Form yaşam döngüsünü (`Load` → etkileşim → `FormClosing`) sıralayabilir.

## Adım adım ders akışı

| Dk | Adım | Ne yapılır? |
|---|---|---|
| 0-20 | Proje yapısı | **01** örneği: solution, proje, namespace, sınıf ilişkisi |
| 20-45 | Kontroller nesnedir | **02** örneği: `MetinKutusu`, `Etiket`, `Dugme` sınıfları |
| 45-70 | Olay bağlama | **03** örneği: `+=` / `-=`, birden çok handler, çalışma sırası |
| 70-95 | MessageBox | **04** örneği: onay kutusu ve `DialogResult` mantığı |
| 95-115 | Form yaşam döngüsü | **05** örneği: `Load`, `Click`, `FormClosing` sırası |
| 115-145 | Gerçek form | `01_ornekler/Forms` — Windows'ta çalıştır (mümkünse) |
| 145-175 | Alıştırmalar | `02_alistirmalar` (4 görev) |
| 175-215 | Çözüm + proje | `03_cozumler`, `04_mini_proje` (hesap makinesi formu) |
| 215-240 | Kapanış | Mini projeyi göster, ödev: 4 işlem + sıfırlama |

## Kavram özeti

| Kavram | Günlük hayat karşılığı | Kodda |
|---|---|---|
| Solution | Bütün ders malzemelerinin çantası | `Egitim.sln` |
| Proje | Çantanın içindeki tek bir defter | `Bolum02.Ornekler.csproj` |
| Namespace | Defterin bölüm başlığı | `namespace Bolum02.Ornekler` |
| Class | Defterdeki bir sayfa türü | `class Dugme` |
| Nesne (object) | O sayfadan çoğaltılmış tek yaprak | `new Dugme()` |
| Özellik (property) | Nesnenin bir bilgisi | `dugme.Baslik = "Topla"` |
| Olay (event) | "Bir şey oldu" duyurusu | `dugme.Tiklandi += ...` |
| Olay işleyici | Duyuruya koşan kişi (metot) | `void Btn_Click(...)` |

```csharp
// WinForms'ta tipik akış:
Dugme btnTopla = new Dugme();          // 1) nesne üret
btnTopla.Baslik = "Topla";             // 2) özelliğini ayarla
btnTopla.Tiklandi += BtnTopla_Click;   // 3) olaya metot bağla  (DİKKAT: parantez yok!)
// ... kullanıcı tıklar ...
void BtnTopla_Click() { /* 4) çalışan metot */ }
```

> **En kritik kural:** `+=` sağında metot **adı** yazılır, çağrı yazılmaz.
> `+= BtnTopla_Click;` doğru, `+= BtnTopla_Click();` yanlış.

## Dosya haritası

| Yol | İçerik |
|---|---|
| `01_ornekler/KontrolModeli.cs` | Ders için yazılmış minik `MetinKutusu`, `Etiket`, `Dugme` sınıfları |
| `01_ornekler/Ornek01_ProjeYapisi.cs` | Solution → namespace → class haritası |
| `01_ornekler/Ornek02_KontrolModeli.cs` | Kontrollerin nesne olduğunun kanıtı |
| `01_ornekler/Ornek03_OlayBaglama.cs` | `+=`, `-=`, birden çok olay işleyici |
| `01_ornekler/Ornek04_MessageBoxSimulasyonu.cs` | Onay kutusu ve sonucuna göre davranış |
| `01_ornekler/Ornek05_FormYasamDongusu.cs` | `Load` → `Click` → `FormClosing` |
| `01_ornekler/Forms/` | Gerçek WinForms formu (Windows) |
| `04_mini_proje/Forms/` | Hesap makinesi formunun tam kodu |

## Sık yapılan hatalar

1. **`+=` yerine `=` yazmak:** `btn.Click = Handler;` derlenmez; olaylar yalnızca `+=`/`-=` ile bağlanır.
2. **Metodu çağırmak:** `btn.Click += Handler();` → metot hemen çalışır, olaya `void` döner ve hata verir.
3. **`sender`'ı yanlış kullanmak:** Tıklanan düğmeyi bulmak için `sender as Button` gerekir; `e` tıklamada boştur.
4. **`Designer.cs`'i elle bozmak:** Tasarımcı bu dosyayı yeniden yazar. Kendi kodunuz `Form1.cs`'e aittir.
5. **`MessageBox.Show` sonucunu okumamak:** Onay sorusunda dönüş değeri `DialogResult`'tır; kontrol etmezseniz "Hayır" da "Evet" gibi işlenir.

## Mini proje: Hesap Makinesi Formu

Dört işlem yapan, sıfırlama düğmesi olan, hatalı girişte kullanıcıyı uyaran bir form.
Konsol sürümü her yerde, WinForms sürümü Windows'ta çalışır.
Yönerge: [`04_mini_proje/README.md`](04_mini_proje/README.md)

⬅️ Önceki: [Bölüm 1](../1.bolum/README.md) · ➡️ Sonraki: [Bölüm 3 — Değişkenler ve Veri Tipleri](../3.bolum/README.md)

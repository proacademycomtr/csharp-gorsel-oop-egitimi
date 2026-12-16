# Bölüm 2 — Alıştırmalar

| # | Görev | Beklenen |
|---|---|---|
| 1 | Kutudan etikete aktar | Düğme çalışınca `Merhaba Ayşe!` |
| 2 | İki olay bağla, birini kaldır | Önce 2 satır, `-=` sonrası 1 satır |
| 3 | Silme onayı | `e` → "Dosya silindi.", `h` → "İşlem iptal edildi." |
| 4 | Güvenli sayı girişi | Harf girilince uyarı, sayı girilince toplam |

## WinForms sürümü (Windows)

Aynı görevleri form üzerinde yapmak için `../04_mini_proje/Forms` klasöründeki örneği
temel alın: `txtSayi1`, `txtSayi2`, `btnTopla`, `lblSonuc`.

**Görev 1'in form hali:** `btnSelamla.Click += ...` içinde `lblSonuc.Text = "Merhaba " + txtAd.Text;`

## İpucu

- Görev 2'de `Action tiklandi = null;` başlangıcı önemli: `+=` yapmadan önce boş olabilir.
- Görev 4'te `int.TryParse` **iki** şey döner: başarılı mı? (`bool`) ve sayı (`out int`).

```bash
dotnet run --project 2.bolum/02_alistirmalar
```

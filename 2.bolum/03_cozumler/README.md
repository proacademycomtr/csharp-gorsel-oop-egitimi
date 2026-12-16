# Bölüm 2 — Çözümler

```bash
dotnet run --project 2.bolum/03_cozumler
```

## Çözümlerden alınacak dersler

1. **Olay = abone listesi.** `+=` ekler, `-=` çıkarır; sıra korunur.
2. **Onay sorusunun cevabını saklayın.** `MessageBox.Show` sonucu `DialogResult`'tır; `if` ile kontrol edilmezse "Hayır" da işlem yapar.
3. **Kullanıcı girişi güvenilmezdir.** `int.Parse` yerine `int.TryParse` kullanın; program çökmesin.
4. **`null` olay.** Hiç işleyici bağlanmamış bir olayı çağırmak `NullReferenceException` verir; `?.Invoke()` kullanın.

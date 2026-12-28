# Models klasörünün işlevi

Bu klasör, uygulamada kullanılan verilerin yapısını tanımlar.
Kullanıcı, ürün, yedek parça, kayıt başvurusu ve destek
talebi gibi kayıtların hangi bilgileri içereceğini belirler.
Bazı doğrulama kuralları da bu dosyalarda bulunur.

| Model dosyası | SQL tablosu | Tutulan bilgiler |
|---|---|---|---|---|---|
| `User.cs`             | `Users`           | Ad soyad, e-posta, rol ve hesap durumu |
| `Product.cs`          | `Products`        | Ürün adı, seri numarası, ürün tipi, sahibi ve servis durumu |
| `Part.cs`             | `Parts`           | Parça adı, birim fiyatı ve stok adedi |
| `AccountRequest.cs`   | `AccountRequests` | Başvuranın adı, e-postası, mesajı, başvuru tarihi ve onay durumu |
| `DestekTalebi.cs`     | `DestekTalepleri` | Talebi açan kullanıcı, başlık, mesaj ve tarih |

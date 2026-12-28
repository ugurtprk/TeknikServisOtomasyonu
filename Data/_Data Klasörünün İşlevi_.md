# Data klasörünün işlevi

Bu klasör, uygulamanın SQL Server ile bağlantısını ve kullanıcı hesaplarıyla ilgili ortak işlemleri yönetir.

## `Accounts.cs` — Hesap işlemleri

- **E-posta düzenleme.** Adresin başındaki ve sonundaki boşlukları kaldırır, büyük harfleri küçük harfe çevirir.
- **Bilgi kontrolü.** Ad soyad 2–100 karakter olmalıdır. E-posta adresi geçerli biçimde olmalı, boşluk içermemeli ve 254 karakteri aşmamalıdır.
- **Parola kontrolü.** Parolanın uzunluğunu kontrol eder. Baş ve son boşluklar çıkarıldığında en az 10, toplamda en fazla 128 karakter kabul edilir.
- **Kurtarma kodu.** Rastgele bir kod üretir.
- **Doğrulama.** `User` modelinde parola ve kurtarma kodunun özet değerlerini (hash) saklar. Girilen bilgiyi kayıtlı özetle karşılaştırır. Gerekli değerlerden biri boşsa doğrulama başarısız olur.

## `TeknikServisDbContext.cs` — Veritabanı işlemleri

Bu sınıf, uygulamanın veritabanındaki tablolara erişmesini sağlar.

| Model | SQL tablosu | İçerik |
|---|---|---|---|---|
| `User`            | `Users`           | Kullanıcı hesapları |
| `Product`         | `Products`        | Servise gönderilen ürünler |
| `Part`            | `Parts`           | Yedek parçalar ve stoklar |
| `AccountRequest`  | `AccountRequests` | Kayıt başvuruları |
| `DestekTalebi`    | `DestekTalepleri` | Destek talepleri |

### Tabloları Visual Studio’da görüntüleme

1. **Görünüm → SQL Server Nesne Gezgini** bölümünü açın.
2. Varsayılan kurulumda `.\SQLEXPRESS` sunucusunu genişletin.
3. **Databases → TeknikServisYerel → Tables** yolunu izleyin.
4. Kayıtları görmek için tabloya sağ tıklayıp **View Data** seçeneğini kullanın.

Farklı bir sunucu veya veritabanı seçtiyseniz `appsettings.json` içindeki bağlantı bilgilerini esas alın.

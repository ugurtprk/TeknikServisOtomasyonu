# appsettings.json — Uygulamanın ayarları

Bu dosyada firma bilgileri, SQL Server bağlantısı ve uygulamanın hangi mesajları kaydedeceği belirlenir. Müşteriler, ürünler ve stoklar SQL Server’da saklanır.

**Bir ayarı değiştirmek için** uygulamayı kapatın. Proje klasöründeki `appsettings.json` dosyasına sağ tıklayıp **Birlikte aç → Not Defteri** seçeneğini kullanın. Önce dosyanın bir kopyasını saklayın. Düzenlerken tırnakları ve virgülleri koruyun. **Ctrl + S** ile kaydedip uygulamayı yeniden açın.

## Firma bilgileri

| Alan | Ne işe yarar? |
|---|---|
| `Ad` | Varsayılan firma adıdır. İlk kurulumda kaydettiğiniz ad önceliklidir. Sonradan değiştirmek için **Admin → Firma adı** bölümünü kullanın. |
| `Telefon` | Sayfanın altında görünen telefon numarasıdır. |
| `Eposta` | Sayfanın altındaki iletişim adresidir. Yönetici hesabının giriş adresini değiştirmez. |
| `Logo` | Giriş yaptıktan sonra yan menüde görünen görselin dosya adıdır. |
| `ArkaPlan` | Giriş ekranının arka planında kullanılacak görselin dosya adıdır. |

Telefon, e-posta veya görsel kullanmayacaksanız ilgili değeri `""` olarak bırakın.

### Örnek — Firma logosunu ekleme

1. Bilgisayarınızdaki logo dosyasını projenin `wwwroot/images` klasörüne kopyalayın.
2. Dosyanın adı `logo.png` ise `appsettings.json` içindeki `"Logo": ""` bölümünü `"Logo": "logo.png"` olarak değiştirin. Satırın sonundaki virgülü koruyun.
3. Kaydedin, uygulamayı yeniden çalıştırın ve giriş yapın. Logo sol menüde görünür.

Arka plan için aynı işlemi `ArkaPlan` alanıyla yapabilirsiniz. Dosya adı ile uzantısı görselin gerçek adıyla aynı olmalıdır.

## SQL Server bağlantısı

`ConnectionStrings` bölümündeki `DefaultConnection`, uygulamanın hangi veritabanına bağlanacağını belirler. Varsayılan kurulumda bu satırı değiştirmeniz gerekmez.

| Ayar | Anlamı |
|---|---|
| `Server=.\\SQLEXPRESS` | Bu bilgisayardaki SQLEXPRESS adlı SQL Server hizmetine bağlanır. |
| `Database=TeknikServisYerel` | Kullanılacak veritabanının adıdır. |
| `Trusted_Connection=True` | SQL Server’a bağlanmak için oturum açtığınız Windows hesabını kullanır. |
| `TrustServerCertificate=True` | Uygulama, SQL Server’ın sunduğu sertifikaya doğrulama yapmadan güvenir. |
| `Connect Timeout=8` | Bağlantı kurulması için en fazla 8 saniye bekler. |

### SQL Server farklı bir adla kurulduysa

**Windows + R** tuşlarına basın, `services.msc` yazın ve **Enter** tuşuna basın. Listede bilgisayarınızda çalışan SQL Server hizmetini bulun. Bağlantı satırının yalnızca `Server=` ile başlayan kısmını düzenleyin.

| Hizmetler ekranındaki ad | JSON dosyasına yazılacak bölüm |
|---|---|
| SQL Server (SQLEXPRESS) | `Server=.\\SQLEXPRESS;` |
| SQL Server (MSSQLSERVER) | `Server=localhost;` |
| SQL Server (SQLEXPRESS01) | `Server=.\\SQLEXPRESS01;` |

> JSON dosyasında ters eğik çizgi iki kez yazılır. Örneğin sunucu adı `.\SQLEXPRESS` ise dosyada `.\\SQLEXPRESS` görünür.

**Eski kayıtlar görünmüyorsa** önce sunucu ve veritabanı adlarını kontrol edin. Veritabanı adını değiştirmek kayıtları taşımaz. Önceki bağlantı bilgilerini geri yazıp uygulamayı yeniden başlatarak eski kayıtlarınıza dönebilirsiniz.

## Diğer ayarlar

- **AllowedHosts** uygulamanın kabul ettiği adres adlarını belirler. Bu projede `localhost` ve `127.0.0.1` kullanılır.
- **Logging** uygulamanın hangi mesajları günlüğe yazacağını belirler. `Warning` seçildiğinde uyarılar ve daha ciddi hatalar kaydedilir.

Normal kurulumda bu iki alanı olduğu gibi bırakabilirsiniz.

### Deneme amaçlı yeni bir veritabanı oluşturma

Mevcut kayıtlarınızı silmeden uygulamayı sıfırdan kurmak veya
deneme yapmak istiyorsanız aşağıdaki adımları uygulayabilirsiniz.

1. Uygulamayı kapatın.
2. `appsettings.json` dosyasını açın.
3. `Database=TeknikServisYerel;` kısmını bulun.
4. `Database=TeknikServisTest;` olarak değiştirin.
5. **Ctrl + S** ile kaydedin ve uygulamayı yeniden çalıştırın.

Uygulama, belirtilen isimde bir veritabanı bulunmuyorsa ve gerekli
yetkilere sahipseniz yeni bir veritabanı oluşturacaktır.
Ardından İlk Kurulum ekranı açılacaktır.

### Eski veritabanına geri dönme

`Database=TeknikServisTest;` kısmını tekrar
`Database=TeknikServisYerel;` olarak değiştirin.
Dosyayı kaydedip uygulamayı yeniden çalıştırın.

> **Not:** Veritabanı adını değiştirmek mevcut kayıtlarınızı silmez.
> Her veritabanının kullanıcıları, ürünleri ve stokları birbirinden bağımsızdır.

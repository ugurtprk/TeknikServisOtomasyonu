# Controllers klasörünün işlevi

Her kullanıcıya bir rol atanır. Yönetici bu rolleri düzenleyebilir. Kullanıcının rolü, hangi sayfalara erişebileceğini ve hangi işlemleri yapabileceğini belirler.

## İlk kurulum ve oturum işlemleri

`AccountController.cs`

- **`Setup`** Sistemde henüz kullanıcı yoksa ilk yönetici hesabını oluşturur.
- **`Login`** E-posta ve parolayı kontrol ederek kullanıcıyı yetkisine uygun panele yönlendirir. Geçici parolayla giriş yapan kullanıcıdan yeni bir parola belirlemesini ister.
- **`Register`** Kayıt talebini yöneticiye iletmek üzere kaydeder. Hesap onaydan sonra açılır.
- **`Change`** Kullanıcının mevcut parolasını doğrulayıp yeni parolasını kaydeder.
- **`Key`** Yönetici için yeni bir kurtarma kodu oluşturur. Önceki kod geçersiz olur.
- **`Recover`** Yöneticiye e-posta adresi ve kurtarma koduyla parolasını yenileme imkânı verir.
- **`Logout`** Oturumu kapatır ve kullanıcıyı giriş ekranına yönlendirir.
## Yönetici paneli

`AdminController.cs`

- **`Index`** Kullanıcıları ve işlem bekleyen başvuruları listeler.
- **`Company`** Firma adını günceller.
- **`Approve`** Başvuruyu onaylayarak müşteri hesabı açar ve geçici parolayı yöneticiye gösterir.
- **`Delete`** Seçilen kayıt başvurusunu siler. Kullanıcı hesabı korunur.
- **`Edit`** Yeni kullanıcı ekleme veya mevcut kullanıcıyı düzenleme formunu açar.
- **`Save`** Ad soyad, e-posta ve rol bilgilerini kontrol edip kaydeder. E-posta değiştiğinde ilgili ürün, destek talebi ve kayıt başvurularını da günceller.
- **`Manage`** Başka bir hesabı pasifleştirmek, etkinleştirmek veya parolasını sıfırlamak için kullanılır.
## Müşteri paneli

`MusteriController.cs`

- **`Index`** Oturum açan kullanıcının e-posta adresine bağlı ürünleri listeler.
- **`Create`** Yeni ürün formunu açar ve form gönderildiğinde ürün bilgilerini kontrol eder. Seri numarası 9 karakter olmalıdır. İlk karakter ürün tipini belirler. Ürünün sahibi, oturum açan kullanıcının e-posta adresine göre belirlenir.
- **`KabulEt`** Müşterinin onayladığı teklifi tamir aşamasına geçirir.
- **`Reddet`** Reddedilen teklifin ürün durumunu depoya geri gönderildi olarak günceller.
### Ürün tiplerini değiştirme

1. Controllers klasöründeki MusteriController.cs dosyasını açın.
2. **Ctrl + F** ile `first switch` ifadesini arayın.
3. Tek tırnak içindeki karakter seri numarasının ilk karakteridir. Çift tırnak içindeki metin ise panelde görünecek ürün tipidir.
4. Değişiklikleri kaydedip projeyi yeniden derleyin ve yeni bir ürün ekleyerek deneyin. Önceden kaydedilmiş ürünlerin tipi değişmez.
## Ürün ve stok işlemleri

`DepoController.cs`

- **`Index`** Son 10 ürünü ve parça stoklarını gösterir.
- **`AllProducts`** Kayıtlı tüm ürünleri listeler.
- **`UpdateStatus`** Ürünün durumunu günceller. Örneğin ürünün teknisyene gönderildiğini kaydeder.
- **`DeleteProduct`** Seçilen ürün kaydını kalıcı olarak siler.
- **`NewPart`** Parça adını, birim fiyatını ve başlangıç adedini kaydeder.
- **`AddStock`** Girilen miktarı mevcut stoğa ekler. Örneğin 5 adet varken 3 eklerseniz stok 8 olur.
## Teklif ve tamir işlemleri

`TeknisyenController.cs`

- **`Index`** Teknisyendeki veya teklif sürecindeki son 10 ürünü gösterir.
- **`AllProducts`** Aynı koşullara uyan tüm ürünleri listeler.
- **`Details`** Seçilen ürünün bilgilerini ve kullanılabilecek parçaları gösterir.
- **`TeklifOlustur`** Seçilen farklı parçaların birim fiyatlarını toplayıp müşteriye teklif sunar. Teklif oluşturulduğunda stok değişmez.
- **`TamirEt`** Müşteri onayından sonra kullanılan her farklı parçadan bir adet düşer. Bir parçanın stoğu yetersizse işlem geri alınır ve diğer parçaların stoğu da korunur.
- **`Gecmis_Islem`** Güncel durumunda “tamir edildi” ifadesi bulunan ürünleri listeler.
## Destek talepleri

`DestekController.cs`

- **`Index`** Yöneticiye bütün talepleri, diğer kullanıcılara yalnızca kendi taleplerini gösterir.
- **`Yeni`** Destek formunu açar. Form gönderildiğinde başlık ve mesajı kontrol eder. Talebi, kullanıcının e-posta adresi ve işlem tarihiyle birlikte kaydeder.
- **`Sil`** Yöneticinin seçilen destek talebini kaldırmasını sağlar.

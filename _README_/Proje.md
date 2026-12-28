# Teknik Servis Otomasyonu

Teknik Servis Otomasyonu, bir cihazın servis kaydından müşteriye teslimine kadar geçen süreci takip etmek için geliştirilmiş bir web uygulamasıdır. Müşteri cihazının hangi aşamada olduğunu görür ve onarım teklifine yanıt verir. Teknisyen onaylanan işlemi tamamlar, depocu da parça stoklarını ve teslimatı takip eder.

## Kim hangi işlemleri yapabilir?

| Kullanıcı | Panelde yapabildiği işlemler |
|---|---|
| **Müşteri** | Ürün kaydı açar, kendi ürünlerinin durumunu takip eder ve onarım teklifini kabul eder veya reddeder. |
| **Depocu** | Ürünün servise ulaştığını kaydeder, teknisyene yönlendirir ve teslim durumunu günceller. Yeni yedek parça ekler, birim fiyatını ve başlangıç stoğunu belirler. Mevcut stoklara ekleme yapabilir. |
| **Teknisyen** | Cihazı inceler, gerekli parçaları seçerek teklif hazırlar ve müşteri onayından sonra tamiri kaydeder. |
| **Yönetici** | Kayıt başvurularını değerlendirir, kullanıcı hesaplarını ve yetkilerini yönetir. Tüm panellere erişebilir. |

Her kullanıcı kendi destek taleplerini görebilir. Yönetici tüm talepleri inceleyebilir.

## Bir cihazın servis süreci nasıl ilerler?

Bir müşterinin arızalı bir cihazını servise gönderdiğini düşünelim.

1. **Müşteri kayıt açar.** Ürün adını ve `812345678` seri numarasını girer. Uygulama, seri numarasının ilk karakterine göre ürün tipini **Ürün Tipi 4** olarak belirler. Ürün tiplerinin nasıl değiştirileceği [Ayarlar.md](./Ayarlar.md)
dosyasında açıklanmıştır. Müşteri, cihazı depoya göndermesi gerektiğini panelinde görür.
2. **Depocu cihazı teslim alır.** Ürünün durumunu önce **Ürün depoda**, incelemeye gönderdiğinde ise **Ürün teknisyende** olarak günceller.
3. **Teknisyen teklif hazırlar.** Cihazın ayrıntılarını açar ve gerekli parçaları seçer. Uygulama, seçilen parçaların birim fiyatlarını toplayarak onarım bedelini müşterinin panelinde gösterir.
4. **Müşteri karar verir.** Teklifi kabul ederse cihaz tamir aşamasına geçer. Reddederse ürünün durumu **Depoya geri gönderildi** olarak güncellenir.
5. **Teknisyen tamiri kaydeder.** Onaylanan işlem için kullandığı parçaları tekrar seçer ve **Tamir Et** düğmesine basar. Uygulama stokları günceller ve cihazın depoya gönderildiğini kaydeder.
6. **Depocu teslimatı takip eder.** Cihazı kargoya verdiğinde ve müşteriye teslim edildiğinde ürünün durumunu günceller. Müşteri bu değişiklikleri kendi panelinden izler.

Depocu, garanti kapsamında üreticiye gönderilen cihazlar için de ilgili durumu seçebilir.

## Teklif ve stok nasıl hesaplanır?

Teknisyenin cihazın onarımı için bir adaptör ve bir bağlantı kablosu seçtiğini varsayalım. Aşağıdaki fiyat ve stoklar örnektir.

| Parça | Birim fiyat | Teklif verildiğinde stok | Tamirden sonra stok |
|---|---:|---:|---:|
| Adaptör | 450 TL | 5 adet | 4 adet |
| Bağlantı kablosu | 150 TL | 8 adet | 7 adet |

Müşteriye **600 TL** teklif gösterilir. Teklif hazırlanırken stok değişmez. Teknisyen tamiri aynı iki parçayla tamamladığında her birinin stoğu bir adet azalır.

**Parçalardan biri tükenmişse** uygulama tamir kaydını tamamlamaz. Örneğin kablo kalmadıysa adaptörün stoğu da değişmez.

## Seri numarası ürün tipini nasıl belirler?

Ürün adı müşteri tarafından yazılır. Ürün tipini ise uygulama, **9 karakterli seri numarasının ilk karakterine** göre belirler.

Bu eşleştirmeler [MusteriController.cs](../Controllers/MusteriController.cs) dosyasındaki `first switch` bölümünde tanımlanır. Kuralları değiştirip projeyi yeniden derlediğinizde yeni kayıtlar güncel kuralları kullanır. Önceki ürünlerin kayıtlı tipleri korunur.

## Hesaplar ve ilk giriş

- **İlk yönetici** kurulum ekranında firma adını ve hesap bilgilerini girer. Parolasını unutması durumunda kullanacağı kurtarma kodunu saklar.
- **Müşteri** giriş ekranından kayıt talebi gönderir. Yönetici başvuruyu onayladığında müşteri hesabı açılır. Geçici parolayı yönetici iletir. Uygulama otomatik e-posta göndermez.
- **Teknisyen ve depocu** hesaplarını yönetici oluşturur ve uygun rolü seçer. Geçici parolayla giriş yapan kullanıcı ilk girişte kendi parolasını belirler.

## Projenin teknik yapısı

Uygulama C# ve ASP.NET Core MVC ile geliştirilmiştir. .NET 10 üzerinde çalışır. Veritabanı işlemlerinde Entity Framework Core ve SQL Server kullanılır.

Varsayılan kurulumda uygulama kendi bilgisayarınızda çalışır. İlk çalıştırmada gerekli izinler varsa uygulama veritabanını ve tabloları oluşturur. Başlamak için [Kurulum.md](./Kurulum.md) rehberini izleyebilirsiniz.

# Views klasörünün işlevi

Tarayıcıda gördüğünüz sayfalar burada hazırlanır. Örneğin `Musteri/Create.cshtml` ürün formunu gösterir. **Kaydet** düğmesine bastığınızda bilgileri `MusteriController.cs` işler.

## Account — Hesap işlemleri

| Dosya | Görevi |
|---|---|
| `Login.cshtml` | Giriş ve kayıt başvurusu |
| `Security.cshtml` | İlk kurulum, parola değiştirme ve hesap kurtarma |
| `Code.cshtml` | Kurtarma kodunun veya geçici parolanın gösterimi |
| `AccessDenied.cshtml` | Yetki olmadığı zaman gösterilen uyarı |

## Admin — Yönetici paneli

| Dosya | Görevi |
|---|---|
| `Index.cshtml` | Başvurular, kullanıcı listesi ve firma adı |
| `Edit.cshtml` | Kullanıcı ekleme ve düzenleme |

## Musteri — Müşteri paneli

| Dosya | Görevi |
|---|---|
| `Index.cshtml` | Ürün takibi ve teklifi kabul veya reddetme |
| `Create.cshtml` | Yeni ürün kayıt formu |

## Depo — Depo paneli

| Dosya | Görevi |
|---|---|
| `Index.cshtml` | Ürün durumu, parça ekleme ve stok işlemleri |

## Teknisyen — Teknisyen paneli

| Dosya | Görevi |
|---|---|
| `Index.cshtml` | İşlem bekleyen ürünlerin listesi |
| `Details.cshtml` | Ürün bilgileri, teklif hazırlama ve tamir |
| `Gecmis_Islem.cshtml` | Durumunda “tamir edildi” yazan ürünler |

## Destek — Yardım talepleri

| Dosya | Görevi |
|---|---|
| `Index.cshtml` | Taleplerin listesi ve ayrıntıları |
| `Yeni.cshtml` | Yeni talep gönderme formu |

## Shared — Birden fazla ekranın kullandığı dosyalar

| Dosya | Görevi |
|---|---|
| `_Layout.cshtml` | Üst bölüm, yan menü, logo ve alt bilgi |
| `_Layout.cshtml.css` | Ortak sayfa düzeninin görünümü |
| `_ValidationScriptsPartial.cshtml` | Formdaki bilgileri tarayıcıda kontrol eden araçlar |

## Ortak sayfa ayarları

| Dosya | Görevi |
|---|---|
| `_ViewStart.cshtml` | Sayfaların kullanacağı ortak düzeni seçer. |
| `_ViewImports.cshtml` | Sayfalara ortak kodları ve ayarları tanıtır. |

**Yetkilendirme:** Menüden bir bağlantıyı gizlemek erişimi engellemez. İlgili Controller, kullanıcının işlem yapmaya yetkili olup olmadığını kontrol eder.

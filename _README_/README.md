# Teknik Servis Otomasyonu

Teknik Servis Otomasyonu, bir ürünün servise kaydından müşteriye teslimine kadar geçen süreci takip etmenizi sağlar. Müşteri onarım teklifini kendi panelinden yanıtlar. Teknisyen tamiri tamamladığında kullanılan parçalar stoktan düşer.

## Nereden başlamalıyım?

| Amacınız | Açacağınız rehber |
|---|---|
| Yönetici, müşteri, teknisyen ve depocunun görevlerini öğrenmek | [Proje.md](./Proje.md) |
| Gerekli programları kurmak, uygulamayı çalıştırmak ve ilk yönetici hesabını oluşturmak | [Kurulum.md](./Kurulum.md) |
| Firma bilgilerini, görselleri ve veritabanı bağlantısını değiştirmek | [Ayarlar.md](./Ayarlar.md) |

## Proje klasörlerinde neler var?

Her klasörün içindeki .md uzantılı açıklama belgesinde ilgili dosyaların ayrıntılı görevlerini bulabilirsiniz.

| Klasör | Ne işe yarar? |
|---|---|
| [Controllers](../Controllers/) | Giriş, ürün kaydı ve stok güncelleme gibi işlemleri yönetir. |
| [Data](../Data/) | Veritabanıyla iletişim kuran ve hesap işlemlerine yardımcı olan kodları içerir. |
| [Models](../Models/) | Kullanıcı, ürün ve parça gibi kayıtların hangi bilgileri içereceğini tanımlar. |
| [Properties](../Properties/) | Visual Studio’nun uygulamayı nasıl başlatacağını belirler. |
| [Views](../Views/) | Kullanıcıların gördüğü sayfaları, formları ve panelleri içerir. |
| [wwwroot](../wwwroot/) | Görselleri, tasarım dosyalarını ve arayüz kütüphanelerini içerir. |

## Ana dizindeki dosyalar ne işe yarar?

| Dosya | Görevi |
|---|---|
| [`.gitignore`](../.gitignore) | Git’in hangi dosyaları takip dışında bırakacağını belirler. |
| [`appsettings.json`](../appsettings.json) | Varsayılan firma bilgilerini ve SQL Server bağlantı ayarlarını içerir. |
| [`Program.cs`](../Program.cs) | Uygulamayı başlatır, veritabanı bağlantısını ve oturum ayarlarını hazırlar. |
| [`TeknikServisOtomasyonu.csproj`](../TeknikServisOtomasyonu.csproj) | Projenin kullandığı .NET sürümünü ve gerekli yazılım paketlerini belirtir. |
| [`TeknikServisOtomasyonu.sln`](../TeknikServisOtomasyonu.sln) | Projeyi bilgisayarınıza indirdikten sonra Visual Studio’da açmak için bu dosyaya çift tıklayın. |

Ana dizindeki dosyaların ayrıntılı açıklamaları için [`_README_` klasörüne](./) göz atabilirsiniz.


-----------
## Lisans

Projenin kullanım, paylaşım ve geliştiriciye atıf
koşulları için [LICENSE.md](./LICENSE.md) dosyasını inceleyebilirsiniz.
-----------

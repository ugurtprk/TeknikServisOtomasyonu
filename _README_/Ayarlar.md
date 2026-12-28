# Teknik Servis Otomasyonu — Ayarlar

| Neyi değiştirmek istiyorsunuz? | Nereden değiştirebilirsiniz? |
|---|---|
| Firma adı | Admin panelindeki **Firma adı** bölümü |
| Telefon, e-posta, logo ve giriş ekranı | [appsettings.json](../appsettings.json) içindeki `Firma` bölümü |
| Seri numarasına göre ürün tipi | [MusteriController.cs](../Controllers/MusteriController.cs) içindeki `first switch` bölümü |
| SQL Server bağlantısı | [appsettings.json](../appsettings.json) içindeki `DefaultConnection` satırı |

## 1. Firma adını değiştirme

Yönetici hesabınızla giriş yapın. **Admin** panelinin altındaki **Firma adı** bölümünü açın, yeni adı yazın ve **Kaydet** düğmesine basın.

İlk kurulumda kaydedilen firma adı, dosyadaki varsayılan adın önüne geçer. Bu yüzden kurulumdan sonra adı panelden değiştirin.

## 2. İletişim bilgilerini ve görselleri değiştirme

1. Uygulamayı kapatın.
2. Logo ve arka plan görsellerinizi proje klasöründeki `wwwroot/images` klasörüne kopyalayın.
3. `appsettings.json` dosyasını Not Defteri ile açın. `Firma` bölümündeki ilgili satırları aşağıdaki örneğe göre düzenleyin.

```json
"Telefon": "+90 000 000 00 00",
"Eposta": "servis@example.com",
"Logo": "logo.png",
"ArkaPlan": "giris.jpg"
```

4. Görsellerin gerçek dosya adlarını uzantılarıyla birlikte yazın. Kullanmadığınız alanları `""` olarak bırakın.
5. **Ctrl + S** ile kaydedip uygulamayı yeniden açın.

Arka plan giriş ekranında, logo girişten sonra yan menüde görünür. Telefon ve e-posta sayfanın altında yer alır. Buradaki e-postayı değiştirmek yönetici hesabının giriş adresini etkilemez.

## 3. Seri numarasına göre ürün tipini değiştirme

Müşteri yeni bir ürün eklediğinde uygulama, dokuz karakterli seri numarasının ilk karakterine bakar. Panelde ürün tipi olarak sağdaki çift tırnakların içindeki metni gösterir.

1. `Controllers` klasöründeki `MusteriController.cs` dosyasını açın.
2. **Ctrl + F** ile `first switch` ifadesini arayın.

```csharp
       '5' => "Ürün Tipi 1",
       '6' => "Ürün Tipi 2",
       '7' => "Ürün Tipi 3",
       '8' => "Ürün Tipi 4",
       '9' => "Ürün Tipi 5",
       _ => "Bilinmeyen"
```

3. Örneğin 9 ile başlayan ürünlerin tipi **Bilgisayar** olsun istiyorsanız yalnızca ilgili satırı değiştirin.

```csharp
'9' => "Bilgisayar",
```

4. Dosyayı kaydedin. Visual Studio’da **Ctrl + Shift + B** ile projeyi derleyin. Ardından **Ctrl + F5** ile çalıştırın.
Visual Studio kullanmıyorsanız uygulamayı durdurun.
Değişiklikleri kaydettikten sonra proje klasöründe
komut penceresini açarak `dotnet run` komutunu
yeniden çalıştırın.

5. Müşteri panelinde `912345678` seri numaralı yeni bir ürün ekleyin. **Tip** sütununda **Bilgisayar** görünmelidir.

Önceden kaydedilen ürünlerin tipi değişmez. İlk karakter hiçbir kuralla eşleşmezse ürün tipi **Bilinmeyen** olur.

## 4. Veritabanı bağlantısını değiştirme

Uygulama mevcut kayıtlarınızı gösteriyorsa bu ayarı değiştirmeniz gerekmez. Değişiklik yapmadan önce eski bağlantı satırını saklayın.

1. Uygulamayı kapatın. **Windows + R** tuşlarına basın, `services.msc` yazın ve **Enter** tuşuna basın.
2. Listede çalışan SQL Server hizmetinin adını bulun.
3. `appsettings.json` dosyasında `DefaultConnection` satırını bulun. Yalnızca `Server=` ile başlayan kısmı aşağıdaki tabloya göre düzenleyin.

| Hizmetler ekranındaki ad | Dosyaya yazılacak bölüm |
|---|---|
| SQL Server (SQLEXPRESS) | `Server=.\\SQLEXPRESS;` |
| SQL Server (MSSQLSERVER) | `Server=localhost;` |
| SQL Server (SQLEXPRESS01) | `Server=.\\SQLEXPRESS01;` |

4. Dosyayı kaydedip uygulamayı yeniden çalıştırın.

### Eski kayıtları silmeden ilk kurulumu deneme

Aynı bağlantı satırında `Database=TeknikServisYerel;` yerine `Database=TeknikServisTest;` yazın. Kaydedip uygulamayı yeniden başlatın. Bu ad daha önce kullanılmadıysa ve Windows hesabınızın yetkisi varsa uygulama boş bir veritabanı oluşturur ve ilk kurulum ekranını açar.

Eski kayıtlarınıza dönmek için önceki veritabanı adını geri yazıp uygulamayı yeniden başlatın. Veritabanı adını değiştirmek kayıtları silmez veya taşımaz.

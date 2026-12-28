# Properties klasörünün işlevi

Visual Studio’nun uygulamayı nasıl başlatacağını belirleyen ayarlar bu klasörde bulunur.

## `launchSettings.json`

| Ayar | Görevi |
|---|---|
| `profiles` | Uygulamayı başlatmak için kullanılabilecek profilleri içerir. |
| `commandName` | `Project` seçildiğinde doğrudan projeyi çalıştırır. |
| `launchBrowser` | `true` ise Visual Studio tarayıcıyı otomatik açar. |
| `environmentVariables` | Profil çalışırken kullanılacak ortam değişkenlerini içerir. |
| `ASPNETCORE_ENVIRONMENT` | `Development` değeri geliştirme ortamını seçer. |
| `applicationUrl` | Profilin kullanacağı adresi ve bağlantı noktasını belirtir. |

**Örnek:** Bu projede `Program.cs` içinde de adres tanımlanmıştır. Adresi değiştirirken her iki dosyada aynı değeri kullanın. Varsayılan adres `http://127.0.0.1:5259` olarak ayarlanmıştır.

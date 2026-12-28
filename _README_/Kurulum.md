# Teknik Servis Otomasyonu — Windows kurulum rehberi

Bu rehber, projeyi GitHub’dan indirip kendi bilgisayarında ilk kez çalıştıracak kişiler içindir. Kurulum tamamlandığında tarayıcıda kendi firma adınızla yönetici hesabınızı oluşturacaksınız.

**Başlamadan önce** Bu adımlar 64 bit Windows kullanan bilgisayarlar içindir.

| Gereken program | Neden gerekiyor? |
|---|---|
| .NET 10 SDK | İndirdiğiniz kaynak kodunu çalıştırır. |
| SQL Server Express | Kullanıcıları, ürünleri ve stokları bilgisayarınızda saklar. |

Visual Studio, SQL Server Management Studio (SSMS) veya
Azure hesabı gerekmez. Visual Studio kullanıyorsanız
4. adımda uygulamayı Visual Studio üzerinden çalıştırma
seçeneği de bulunmaktadır.

## 1. Projeyi GitHub’dan indirin

1. Projenin GitHub sayfasında dosya listesinin üstündeki yeşil **Code** düğmesine tıklayın.
2. **Download ZIP** seçeneğine tıklayın.
3. İndirme bitince **Windows + E** tuşlarına basın. Sol taraftan **İndirilenler** klasörünü açın.
4. İndirdiğiniz ZIP dosyasına sağ tıklayın. **Tümünü Ayıkla → Ayıkla** seçeneklerini kullanın.
5. Açılan klasörün içine girin. Gerekirse içteki proje klasörünü de açın.

**Doğru klasörde misiniz?** Aynı pencerede `Controllers`, `Models`, `Views`, `Program.cs` ve `TeknikServisOtomasyonu.csproj` görünmeli. Bu pencereyi açık bırakın. Dördüncü adımda buraya döneceksiniz.

## 2. .NET 10 SDK’yı kurun
> **Not:** Bilgisayarınızda Visual Studio 2026 ile birlikte
> ASP.NET ve web geliştirme iş yükü kuruluysa veya .NET 10 SDK
> zaten yüklüyse bu adımı atlayabilirsiniz.

1. [Microsoft’un .NET 10 indirme sayfasını açın](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).
2. **SDK** başlığını bulun. Windows satırında **x64** bağlantısına tıklayın. Yalnızca Runtime paketini kurmak kaynak kodunu çalıştırmak için yeterli olmaz.
3. İndirilen dosyayı açın. **Install (Yükle)** düğmesine basın. Windows izin isterse Microsoft yükleyicisini açtığınızı kontrol edip onaylayın.
4. İşlem bitince **Close (Kapat)** düğmesine basın.

**Kurulduğunu kontrol edin.** Windows + R tuşlarına basın, `cmd` yazıp Enter’a basın. Açılan pencereye aşağıdaki komutu yazıp Enter’a basın.

```bat
dotnet --list-sdks
```

Listede `10.0.` ile başlayan bir sürüm görüyorsanız bu adım tamamdır. Pencereyi kapatabilirsiniz. Bu sürüm zaten yüklüyse yeniden kurmanız gerekmez.

## 3. SQL Server Express’i kurun

Daha önce SQL Server kurduysanız önce aşağıdaki **Hizmeti kontrol edin** bölümüne bakın. Çalışan bir SQL Server’ınız varsa yeniden kurmanız gerekmez.

1. [SQL Server 2025 Express yükleyicisini Microsoft’tan indirin](https://aka.ms/sql2025express). Alternatif olarak [Microsoft indirme sayfasında](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) **SQL Server 2025 Express → Download now** seçeneğini kullanın.
2. Dosya adının sonunda **Expr.exe** yazdığını kontrol edin. **Eval.exe** deneme sürümüdür. Bir kayıt formu açılırsa Express bağlantısına dönün.
3. Yükleyiciyi açın ve **Basic (Temel)** seçeneğine tıklayın.
4. Lisans koşullarını okuyun. Kabul ediyorsanız **Accept** düğmesine basın. Varsayılan kurulum konumunu kullanıp **Install** düğmesine tıklayın.
5. Kurulumun başarıyla tamamlandığını belirten ekranı bekleyin. **Instance Name** alanındaki adı not alın. Genellikle `SQLEXPRESS` yazar.
6. **Close** ile kapatın. **Install SSMS** düğmesine basmanız gerekmez.

### Hizmeti kontrol edin

SQL Server arka planda çalışır. Masaüstünde açılacak bir uygulama simgesi aramanız gerekmez.

1. **Windows + R** tuşlarına basın.
2. `services.msc` yazıp **Enter** tuşuna basın.
3. Listede **SQL Server (SQLEXPRESS)** satırını bulun. Durumu **Çalışıyor** ise **4. Uygulamayı çalıştırın** bölümüne geçin.
4. Satır varsa ama hizmet durmuşsa sağ tıklayıp **Başlat** seçeneğini kullanın.

Parantez içinde başka bir ad yazıyorsa [sunucu adını ayarlama bölümüne](./Ayarlar.md) bakın. Örneğin **SQL Server (MSSQLSERVER)** için proje klasöründeki
`appsettings.json` dosyasını Not Defteri ile açın.
Yalnızca `Server=.\\SQLEXPRESS;` kısmını `Server=localhost;`
olarak değiştirin.
 `localhost` kullanıldığında uygulama aynı bilgisayardaki
varsayılan SQL Server'a bağlanmayı dener. **Ctrl + S** ile kaydedin.

## 4. Uygulamayı çalıştırın

Aşağıdaki iki yöntemden **yalnızca birini** kullanın.

### A. Visual Studio kurmadan çalıştırma

1. İlk adımda açık bıraktığınız, `Program.cs` dosyasının bulunduğu klasöre dönün.
2. Dosya Gezgini’nde **Alt + D** tuşlarına basın. Üstte klasörün adresi seçilecektir.
3. Adresin yerine `cmd` yazın ve **Enter** tuşuna basın. Komut penceresi doğrudan proje klasöründe açılır.
4. Aşağıdaki komutu kopyalayıp pencereye yapıştırın ve **Enter** tuşuna basın.

```bat
dotnet run
```

İlk çalıştırmada gerekli paketler internetten indirilir. Yazılar akarken bekleyin. **Bu pencereyi açık bırakın.** Bu yöntemi uyguladıysanız 5. adıma geçebilirsiniz.

### B. Visual Studio ile çalıştırma

.NET 10 destekleyen Visual Studio ve **ASP.NET ve web geliştirme** bileşeni yüklüyse bu yöntemi kullanabilirsiniz.

1. Proje klasöründeki `TeknikServisOtomasyonu.sln` dosyasına çift tıklayın.
2. Proje açılana ve gerekli paketler yüklenene kadar bekleyin.
3. **Ctrl + F5** tuşlarına basın.

## 5. İlk yönetici hesabınızı oluşturun

### Ekranda ne görmelisiniz?

Tarayıcı otomatik açılır. Açılmazsa uygulama çalışırken [http://127.0.0.1:5259](http://127.0.0.1:5259) adresine gidin.

İlk çalıştırmada uygulama, Windows hesabınızın yetkisi varsa **TeknikServisYerel** veritabanını ve tablolarını oluşturur. SQL komutu yazmanız gerekmez.

**İlk Kurulum** ekranında aşağıdaki alanları doldurun.

| Alan | Ne yazmalısınız? |
|---|---|
| Firma adı | Uygulamada görünmesini istediğiniz işletme adı |
| Yönetici adı soyadı | Hesabı yönetecek kişinin adı ve soyadı |
| E-posta | Bundan sonra girişte kullanacağınız adres |
| Yeni parola | En az 10, en fazla 128 karakterlik bir parola |
| Parolayı tekrarla | Yukarıda belirlediğiniz parolanın aynısı |

1. **Kaydet** düğmesine basın.
2. Ekranda çıkan **yönetici kurtarma kodunu** güvenli bir yere kaydedin. Parolanızı unutursanız bu kodla yenileyebilirsiniz. Kodu GitHub’a yüklemeyin veya ekran görüntülerinde paylaşmayın.
3. **Kaydettim, devam et** düğmesine basın.
4. **Giriş Yap** bölümüne kendi e-posta adresinizi ve parolanızı yazın. **Kayıt Talebi** bölümü yeni kullanıcıların yöneticiye başvurması içindir.

**Admin Paneli açıldıysa kurulum tamamlandı.** Yeni kurulumda ürün ve stok listelerinin boş olması normaldir.

>  Doğrudan giriş ekranı mı açıldı? Bağlanılan veritabanında
> zaten kullanıcı bulunuyor. Mevcut hesabınızla giriş yapın.
> Eski kayıtlarınızı silmeyin. Ayrı bir deneme yapmak için
> [Ayarlar.md](./Ayarlar.md) dosyasındaki
> **Eski kayıtları silmeden ilk kurulumu deneme**
> bölümüne bakın.

## 6. Uygulamayı kapatma ve tekrar açma

- Hesabınızdan ayrılmak için **Çıkış Yap** düğmesine basın.
- Uygulamayı durdurmak için komut penceresinde **Ctrl + C** tuşlarına basın. Yalnızca tarayıcı sekmesini kapatmak uygulamayı durdurmaz.
- Bir sonraki kullanımda yalnızca **4. adımı** tekrarlayın ve mevcut bilgilerinizle giriş yapın. Programları tekrar kurmanız gerekmez.

## Bir sorun çıkarsa

| Ekranda gördüğünüz durum | Yapılacak işlem |
|---|---|
| `dotnet` komutu tanınmıyor | Komut penceresini kapatıp yeniden açın. 2. adımdaki SDK kontrolünü tekrarlayın. |
| Proje bulunamadı veya `Couldn't find a project to run` | ZIP’i ayıkladığınızdan ve komut penceresini `.csproj` dosyasının bulunduğu klasörde açtığınızdan emin olun. |
| `NU1301` veya paket indirme hatası | İnternet bağlantınızı ve NuGet erişimini kontrol edin. Ardından `dotnet run` komutunu tekrar deneyin. |
| `Error 26` veya sunucu bulunamadı | 3. adımdaki hizmetin çalıştığını ve parantez içindeki adın bağlantı ayarıyla eşleştiğini kontrol edin. |
| `CREATE DATABASE permission denied` | Windows hesabınız veritabanı oluşturamıyor. SQL Server yöneticisinden veritabanını oluşturmasını ve hesabınıza gerekli erişimi vermesini isteyin. |
| `Address already in use` | Uygulama zaten açık olabilir. Önce tarayıcıdan yerel adresi deneyin. Önceki kopyayı durdurmadan ikinci kez başlatmayın. |
| Tarayıcıda “Bu siteye ulaşılamıyor” | Komut penceresinin açık olduğunu kontrol edin. Pencerede hata varsa önce o hatayı giderin. |

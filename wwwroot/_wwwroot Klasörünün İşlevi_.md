# wwwroot klasörünün işlevi

Tarayıcının sayfaları göstermek için kullandığı dosyalar burada bulunur.

## `css/site.css`

Yazı boyutu, renk ve boşluk gibi genel görünüm ayarlarını içerir.
Bazı sayfaların görünümleri özellikle değiştirilmedikçe bu ayarlar geçerli olur.

## `images`

Firma logosunu ve giriş ekranının arka planını buraya koyabilirsiniz.
OKU.txt klasörün ne için kullanıldığını anlatır.

### Firma logosunu değiştirme

1. Kullanmak istediğiniz logo dosyasını `wwwroot/images`
   klasörüne kopyalayın.
2. Projenin ana klasöründeki `appsettings.json` dosyasını açın.
3. `Logo` alanına görselin dosya adını uzantısıyla birlikte yazın.
4. Dosyayı kaydedip uygulamayı yeniden çalıştırın.
5. Giriş yaptıktan sonra logonuzu sol menüde görebilirsiniz.

**Örnek:** Logo dosyanızın adı `firma.png` ise ilgili
satırı aşağıdaki şekilde düzenleyin.

    "Logo": "firma.png",

Dosya adını istediğiniz şekilde belirleyebilirsiniz.
Görselin gerçek dosya adı ile `Logo` alanına yazdığınız
isim aynı olmalıdır.

Logo kullanmak istemiyorsanız `Logo` alanını boş bırakın.

    "Logo": "",

Eski görsel görünmeye devam ediyorsa tarayıcıda
**Ctrl + F5** tuşlarına basarak sayfayı yenileyin.

## `lib`

Hazır tasarım ve form araçları bu klasördedir.
- **Bootstrap** düğme, tablo ve kartların görünümünü düzenler.
- **jQuery** sayfadaki öğelerle işlem yapmaya yardımcı olur.
- **jQuery Validation** formdaki bilgileri kontrol eder.
- **Unobtrusive** adlı yardımcı araç, form kurallarını bu kontrole aktarır.
- **LICENSE** dosyaları bu araçların kullanım koşullarını içerir.

### İnternet üzerinden yüklenen kütüphaneler

- **Bootstrap Icons** destek ekranında kullanılan simgeleri sağlar.

## `favicon.ico`

Tarayıcı sekmesinde görülen küçük simgedir.

> **Gizlilik:** Bu klasöre koyduğunuz dosyalara tarayıcıdan ulaşılabilir. Burada parola, kurtarma kodu, kişisel belge veya SQL yedeği saklamayın.

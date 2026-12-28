# .gitignore — GitHub’a hangi dosyalar gönderilmeyecek?

Git, projedeki değişiklikleri takip eden araçtır. Bu dosya Git’e hangi
yeni dosyaları takip dışında bırakacağını söyler. Dosyaları silmez.

## Bu projede bazı örnekler

- `.vs`, `.vscode` ve `.idea`  Kod düzenleyicilerin yerel çalışma bilgileri
- `bin`, `obj` ve `publish`  Derleme sırasında veya yayına hazırlanırken oluşan dosyalar
- `*.user` ve `*.suo`  Bilgisayara ve kullanıcıya özel tercihler
- `*.bak`, `*.mdf` ve `*.ldf`  SQL yedekleri ve veritabanı dosyaları
- `*.log`  Uygulamanın çalışma günlükleri
- `wwwroot/images/*`  Sonradan eklediğiniz kişisel firma görselleri

Satırdaki `*` işareti birden fazla dosya adıyla eşleşebilir.
Başındaki `!` işareti bir istisna tanımlar. Örneğin images klasöründeki
`OKU.txt` açıklaması, diğer görseller dışarıda kalsa da paylaşılabilir.



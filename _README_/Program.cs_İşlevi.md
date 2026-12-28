# Program.cs — Uygulama açılırken neler olur?

Uygulama çalıştırıldığında başlangıç işlemlerini bu dosya yönetir.

1. Uygulamanın bilgisayarda hangi adreste açılacağını belirler.
2. `appsettings.json` içindeki bağlantı bilgisini kullanarak SQL Server’a bağlanır.
3. Gerekirse veritabanını ve ilk tabloları oluşturur. Eski sürümlerde eksik olan belirli kullanıcı alanlarını da ekler.
4. Giriş yapan kullanıcının oturumunu ve yetkilerini kontrol edecek araçları devreye alır. Geçici parolayla giren kişiyi parola değiştirmeye yönlendirir.
5. Ana adres açıldığında işlemi `AccountController`’a iletir. Bu bölüm, ilk kurulumun mu yoksa giriş ekranının mı gösterileceğine karar verir.
6. Windows’ta tarayıcıyı açmayı dener. Uygulama çalışırken komut penceresi açık kalır.

## Adres nasıl değiştirilir?

`Program.cs` içinde **Ctrl + F** ile `5259` sayısını bulun.

`http://127.0.0.1:5259` adresindeki son sayı bağlantı noktasıdır.
Örneğin `5260` seçerseniz adres `http://127.0.0.1:5260` olur.

`Properties/launchSettings.json` içindeki `applicationUrl` değerini de aynı adrese ayarlayın. Kaydedip yeniden derleyin.

> `127.0.0.1` kendi bilgisayarınızı ifade eder. Bu adresi değiştirmek veritabanı seçimini değiştirmez. Veritabanı ayarı `appsettings.json` içindedir.

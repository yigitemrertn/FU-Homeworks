# SocketChat

Basit bir **C# socket tabanlı chat uygulaması**.

## Proje Yapısı
- **ChatServer** → Console uygulaması, `TcpListener` ile client’ları dinler ve mesajları broadcast eder.
- **ChatClient** → Windows Forms uygulaması, kullanıcıların bağlanıp mesaj göndermesini sağlar.

## Çalıştırma

Öncelikle bu repoyu bilgisayarınıza clonelamanız gerekmektedir:
```bash
  git clone https://github.com/yigitemrertn/SocketChat.git
```

1. Server’ı başlat:
```bash
 dotnet run --project ChatServer
```

veya Visual Studio’dan `ChatServer` projesini çalıştır.

3. Client’i başlat:
```bash
 dotnet run --project ChatClient
```
veya Visual Studio’dan `ChatClient` projesini çalıştır.

Not: Eğer başka bir bilgisayarla uğraşmak istemezseniz ekstra bir Client projesi daha oluşturdum tek bilgisayar üzerinden chat'i kullanabilirsiniz

3. Form’da:
- Server IP: `127.0.0.1`
- Port: `5000`
- Kullanıcı adı: istediğin bir nick

4. `Connect` → sonra mesaj yazıp `Send` ile gönder.

## Notlar
- `.gitignore` dosyası Visual Studio çıktılarını ignore edecek şekilde ayarlanmıştır.
- Basit bir satır-bazlı (line-based) protokol kullanır.
- Geliştirme fikirleri: async/await kullanımı, kullanıcı listesi, özel mesaj, şifreleme (TLS).

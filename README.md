# YMH219-Chatbot

YMH 219 Nesne Tabanlı Programlama dersi için geliştirilen Windows Forms sohbet uygulaması. Yerel bir büyük dil modeliyle Türkçe ders sohbetleri yapılabilir.

## Teknolojiler

- C#, .NET 10 ve Windows Forms
- `HttpClient`, `async` / `await` ve `System.Text.Json`
- Yerel [Ollama Chat API'si](https://docs.ollama.com/api/chat)
- Harici NuGet paketi veya API anahtarı gerekmez.

## Kurulum ve çalıştırma

1. Windows üzerinde .NET 10 SDK'yı ve [Ollama](https://docs.ollama.com/windows)'yı kur.
2. Ollama'yı Başlat menüsünden aç. Yerel sunucu çalışmıyorsa ayrı bir terminalde `ollama serve` komutunu çalıştır.
3. Terminalde `ollama pull qwen2.5:0.5b` ile varsayılan modeli indir.
4. Depoyu klonla ve proje klasöründe `dotnet run --project YMH219-Chatbot.csproj` komutunu çalıştır. Visual Studio'da .NET masaüstü geliştirme iş yüküyle proje dosyasını açıp F5'e de basabilirsin.
5. Mesaj yaz ve **Gönder** düğmesine veya Enter'a bas. Uygulamayı denemek için önce “C#’ta kapsülleme nedir?” ardından “Bunu bir sınıf örneğiyle açıklar mısın?” yazabilirsin.

## Temel özellikler

- `ChatServisi`, önceki konuşma turlarını modelin yeni isteğine ekler ve son kullanıcı mesajını işler.
- Varsayılan model `qwen2.5:0.5b`. Menüdeki diğer modelleri kullanmak için önce `ollama pull qwen2.5:1.5b` veya `ollama pull llama3.2:1b` çalıştır.
- **Sohbeti temizle** konuşmayı sıfırlar. Model değiştirildiğinde yeni bir sohbet başlar.
- Yanıt hazırlanırken durum bilgisi görünür. Bağlantı hatasında yazılan mesaj korunur ve tekrar gönderilebilir.

## Ekran görüntüleri

![Önceki soruya dayanan takip konuşması](docs/screenshots/baglamli-sohbet.png)

![Ollama bağlantı hatası](docs/screenshots/baglanti-hatasi.png)

İlk görüntü yerel `qwen2.5:0.5b` modeliyle alınan gerçek takip yanıtını gösterir. İkinci görüntüde Ollama bağlantı hatası kontrollü olarak canlandırıldı.

## Bilinen sınırlamalar

Ollama'nın `127.0.0.1:11434` üzerinde çalışması gerekir. İlk model indirmesi internet gerektirir. Sohbet geçmişi uygulama kapanana kadar bellekte tutulur. Arayüz konuşmayı gösterir ve model son sekiz tamamlanmış konuşma turunu bağlam olarak alır. Yanıt kalitesi ve süresi seçilen modele ve donanıma bağlıdır.

## Öğrenci

Yunus Çataltaş · 250541035

# YMH219-Chatbot – LLM ile Sohbet Botu

## 1. Proje Adı ve Kısa Açıklama

**YMH219-Chatbot**, Windows Forms ile yazılmış bir sohbet botu uygulamasıdır. Kullanıcı bir mesaj yazar, uygulama mesajı bilgisayarda yerel çalışan bir büyük dil modeline (LLM) gönderir ve modelin cevabını sohbet alanında gösterir. Uygulama konuşma geçmişini tuttuğu için bot önceki mesajların bağlamını korur.

**Model tercihi:** Bulut tabanlı bir API yerine **yerel model** kullanıldı: **Ollama** üzerinden çalışan **gemma3:1b** modeli. Ollama ücretsizdir ve API anahtarı gerektirmez, bu yüzden repoda anahtar veya şifre yoktur.

Ders: Nesne Tabanlı Programlama (YMH 219) – Ek Ödev 9

## 2. Kullanılan Teknolojiler ve NuGet Paketleri

- C#, .NET 10, Windows Forms, Visual Studio 2026
- `HttpClient` ile POST isteği ve JSON gövde hazırlama
- Asenkron programlama (`async/await`)
- `System.Text.Json` ile JSON serileştirme ve çözümleme
- Konuşma geçmişi için `List<Mesaj>` koleksiyonu
- **LLM aracı:** Ollama (yerel, ücretsiz) – model: `gemma3:1b`
- **NuGet paketi:** Ek bir NuGet paketi kullanılmadı, yalnızca .NET'in kendi kütüphaneleri kullanıldı.

## 3. Kurulum ve Çalıştırma Adımları

1. Gereksinimler: Windows, Visual Studio (".NET masaüstü geliştirme" iş yükü), .NET 10 SDK.
2. **Ollama'yı kur:** `ollama.com/download` adresinden Windows kurucusunu (`OllamaSetup.exe`) indirip çalıştır.
3. **Modeli indir:** PowerShell'i açıp şu komutu çalıştır (yaklaşık 800 MB): `ollama pull gemma3:1b`
4. **Kontrol et:** Tarayıcıda `http://localhost:11434` adresini aç. "Ollama is running" yazısı görünmelidir.
5. **Repoyu indir:** `git clone https://github.com/ZehraOzdmr/YMH219-Chatbot.git` komutuyla ya da GitHub'da yeşil **Code** → **Download ZIP** ile.
6. Çözüm dosyasını (`.slnx`) Visual Studio ile aç ve `F5` tuşuna bas.
7. Uygulama çalışırken Ollama'nın açık olması gerekir (saatin yanında simgesi görünür).

## 4. Ana Özellikler

- Mesaj yazıp **Gönder** düğmesiyle (ya da Enter ile) gönderme, botun cevabını sohbet alanında görme.
- **Konuşma geçmişi:** Önceki mesajlar her istekle modele gönderilir, böylece bot bağlamı korur (son 20 mesaj tutulur).
- **Sistem talimatı:** Bot "ders asistanı" rolüyle, kısa ve Türkçe cevap vermesi için yönlendirilir.
- **Geçmişi Temizle** düğmesiyle konuşmayı sıfırlama.
- Asenkron istek (`async/await`): Bot cevap hazırlarken pencere donmaz, ilerleme çubuğu döner.
- Hata yönetimi: Ollama kapalıysa, model indirilmemişse, cevap gelmezse (zaman aşımı) ya da mesaj boşsa anlaşılır Türkçe uyarı gösterilir. Uygulama çökmez.
- Kod yapısı:
  - `ChatServisi.cs`: Ollama ile konuşan ayrı servis sınıfı (istek, JSON, geçmiş, hata yönetimi)
  - `ChatModelleri.cs`: `Mesaj`, `Roller` ve `ChatHatasi` sınıfları
  - `Form1.cs`: arayüz

## 5. Ekran Görüntüleri

### Ekran 1

<img width="891" height="682" alt="Ekran görüntüsü 2026-12-18 090208" src="https://github.com/user-attachments/assets/1b8669e7-182a-4d8a-901d-5d50b6f54734" />

### Ekran 2 – Bağlam testi (bot önceki mesajdan adı hatırlıyor)

<img width="898" height="681" alt="Ekran görüntüsü 2026-12-18 090505" src="https://github.com/user-attachments/assets/2ba13d60-c360-45a8-93d5-452f588c1826" />


### Ekran 3 – Ollama kapalıyken hata mesajı

<img width="888" height="672" alt="Ekran görüntüsü 2026-12-18 090844" src="https://github.com/user-attachments/assets/60cc0fc5-71ec-44ee-86cf-b91e94318208" />


## 6. Bilinen Sınırlamalar ve Geliştirme Notları

- Kullanılan model küçüktür (1 milyar parametre). Türkçe'de ve bağlamı hatırlamada zayıf kalabilir. Bağlam testi bu yüzden İngilizce yapıldı (Ekran 2). Daha büyük bir model (örneğin `gemma3:4b`) daha iyi sonuç verir ama daha yavaş çalışır.
- Model bilgisayarın işlemcisinde çalıştığı için ilk cevap gecikebilir (model belleğe yükleniyor).
- Cevap tamamen hazır olunca görünür, yazı yazar gibi akmaz.
- Konuşma geçmişi uygulama kapanınca silinir ve en fazla son 20 mesajla sınırlıdır.
- Çalışması için bilgisayarda Ollama kurulu ve açık olmalı, model indirilmiş olmalıdır.
- Model adı kodda sabittir (`ChatServisi.Model`).
- Geliştirme fikirleri: model seçme menüsü, sohbet geçmişini dosyaya kaydetme, cevabı akış (stream) olarak gösterme.

## 7. Öğrenci Bilgileri

- **Ad Soyad:** Zehra Özdemir
- **Öğrenci No:** 250541082
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
- **GitHub:** https://github.com/ZehraOzdmr

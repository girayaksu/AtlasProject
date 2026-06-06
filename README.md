# Teknik Değerlendirme Çalışması

Bu proje, .NET 8 kullanılarak geliştirilmiş Web API uygulamasıdır. Uygulama, kullanıcıdan alınan mesajları `/api/chat` endpointi üzerinden kabul eder ve Ollama ortamında
çalışan Llama 3 modeli aracılığıyla yanıt üretir.

Proje kapsamında;

* .NET 8 Web API geliştirilmiştir.
* Ollama ve Llama 3 entegrasyonu kullanılmıştır
* Swagger ile API dokümantasyonu ve test imkanı sağlanmıştır.
* Asterisk, STT ve TTS entegrasyon senaryoları dokümante edilmiştir.

## Kullanılan Teknolojiler

* .NET 8
* ASP.NET Core Web API
* Swagger (OpenAPI)
* Ollama
* Llama 3


## Mimari

Kullanıcı
   ↓
POST /api/chat
   ↓
ConversationController
   ↓
MessageProcessor
   ↓
Ollama
   ↓
Llama 3
   ↓
API Yanıtı


## Kurulum

### Gereksinimler

Projeyi çalıştırabilmek için aşağıdaki bileşenlerin kurulu olması gerekmektedir:

* .NET 8 SDK
* Ollama
* Llama 3 modeli
* Visual Studio 2022 (veya Visual Studio Code)

### Projenin Çalıştırılması

Projeyi klonladıktan sonra aşağıdaki adımları uygulayınız:

```bash
git clone <repository-url>
cd AtlasProject
dotnet restore
dotnet run
```

### Ollama Kurulumu

Öncelikle Ollama'nın sistemde kurulu olması gerekmektedir.

Llama 3 modelini indirmek için:

```bash
ollama run llama3
```

Kurulumun başarılı olduğunu doğrulamak için:

```bash
ollama list
```

### Yapılandırma

`appsettings.json` dosyasında Ollama ayarları bulunmaktadır:

```json
"Ollama": {
  "BaseUrl": "http://localhost:11434",
  "Model": "llama3"
}
```

Varsayılan olarak Ollama servisi `http://localhost:11434` adresinde çalışmaktadır.


## Asterisk Entegrasyonu

Bu API, Asterisk tabanlı bir IVR sistemi ile entegre edilebilir.

### Çağrı Nasıl Karşılanır?

* Gelen çağrı Asterisk tarafından Answer() fonksiyonu ile karşılanır.
* IVR akışı başlatılır.
* Kullanıcının sesi kayıt altına alınır veya gerçek zamanlı olarak işlenir.

### API Nasıl Çağrılır?

* Kullanıcıdan alınan ses verisi STT (Speech To Text) servisi ile metne dönüştürülür.
* Elde edilen metin HTTP POST isteği ile `/api/chat` endpoint'ine gönderilir.
* API tarafından üretilen yanıt alınır.

### Ses Nasıl Oynatılır?

* API tarafından üretilen metin TTS (Text To Speech) servisine gönderilir.
* Üretilen ses dosyası Asterisk Playback() fonksiyonu ile kullanıcıya dinletilir.

### Örnek Akış

```text
Kullanıcı
   ↓
Asterisk
   ↓
STT
   ↓
POST /api/chat
   ↓
Ollama + Llama 3
   ↓
TTS
   ↓
Playback()
```

---

## STT (Speech To Text)

Kullanıcı sesinin, metne dönüştürülmesi gereken bir senaryoda OpenAI Whisper tercih edilirdi.

### Tercih Sebepleri

* Türkçe dil desteğinin güçlü olması
* Yüksek doğruluk oranı sunması
* Açık kaynak olması
* Lokal ortamda çalışabilmesi
* İnternet bağlantısına ihtiyaç duymaması

---

## TTS (Text To Speech)

API tarafından üretilen yanıtların sesli olarak iletilmesi gereken bir senaryoda Piper TTS tercih edilirdi.

### Tercih Sebepleri

* Açık kaynak olması
* Düşük sistem kaynağı kullanması
* Lokal olarak çalışabilmesi
* Gerçek zamanlı IVR uygulamaları için uygun olması

---

## Yapay Zeka

Yapay zeka entegrasyonu için Ollama üzerinde çalışan Llama 3 modeli kullanılmıştır.

### Tercih Sebepleri

* Ücretsiz olması
* Lokal ortamda çalışabilmesi
* Veri gizliliği sağlaması
* REST API üzerinden kolay entegrasyon sunması

---

## Test Süreci

### Proje Nasıl Çalıştırılır?

```bash
git clone <repository-url>
cd AtlasProject
dotnet restore
dotnet run
```

Ollama servisi çalıştırılır:

```bash
ollama run llama3
```

### API Nasıl Test Edilir?

Swagger arayüzü üzerinden:

```http
POST /api/chat
```

Örnek istek:

```json
{
  "message": "Türkiye'deki en yüksek dağ kaç metredir ?"
}
```

Örnek cevap:
```json
{
  "response": "Türkiye'deki en yüksek dağ, Mount Ağrı (Ağrı Dağı) veya Ararat dağıdır. Yüksekliği 5,137 metre (16,854 feet) dir."
}
```

Alternatif olarak Postman veya cURL kullanılabilir.


### Kullanılan Araçlar

* Visual Studio 2022
* .NET 8 SDK
* Swagger UI
* Postman
* Ollama
* Llama 3



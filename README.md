# 🌐 YMH219 - Translator

**Nesne Tabanlı Programlama (YMH 219)** dersi kapsamında **C#** ve **.NET 10 Windows Forms** kullanılarak geliştirilen, harici bir çeviri web servisine (API) bağlanarak metinleri farklı diller arasında çeviren masaüstü sözlük ve çeviri uygulamasıdır.

---

## 📸 Ekran Görüntüleri

### Çeviri İşlemi (Ana Ekran)
![Çeviri Ekran Görüntüsü](images/mainnn.png)

### Diller 
![Hata Yönetimi Ekran Görüntüsü](images/languages.png)

---

Bu proje, `HttpClient` sınıfı ile dış bir web servisine istek gönderme, asenkron programlama (`async`/`await`) kullanarak kullanıcı arayüzünü (UI) dondurmadan ağ işlemlerini yürütme, dönen JSON yanıtlarını `System.Text.Json` ile çözümleme ve çeviri mantığını ayrı bir servis sınıfında (`CeviriServisi`) kapsülleme kavramlarını uygulamalı olarak göstermek amacıyla geliştirilmiştir.

---

## 🛠️ Kullanılan Teknolojiler ve NuGet Paketleri

* **Programlama Dili:** C#
* **Platform & Framework:** .NET 10 / Windows Forms (WinForms)
* **Ağ İletişimi (HTTP):** `System.Net.Http` (`HttpClient`)
* **JSON Çözümleme:** `System.Text.Json` (API'den dönen JSON yanıtlarını ayrıştırmak için)
* **Asenkron Programlama:** `async` / `await` yapısı
* **Çeviri Servisi (API):** Ücretsiz ve API anahtarı gerektirmeyen **MyMemory Translation API** kullanılmıştır *(farklı bir API kullanıldıysa bu alanı güncelleyiniz)*.
* **Geliştirme Ortamı (IDE):** Visual Studio 2026
* **Sürüm Kontrolü:** Git & GitHub
* **NuGet Paketleri:** Harici bir NuGet paketi kullanılmamıştır. Proje tamamen standart .NET 10 ve Windows Forms kütüphaneleri ile geliştirilmiştir.

---

## 🚀 Kurulum ve Çalıştırma Adımları

Projeyi yerel bilgisayarınızda çalıştırmak için aşağıdaki adımları izleyebilirsiniz:

1. **Gereksinimler:** Bilgisayarınızda **Windows 10/11** işletim sistemi, **.NET 10 SDK**, **Visual Studio 2026** (veya uyumlu bir sürüm) ve aktif bir **internet bağlantısı** bulunmalıdır.
2. **Depoyu Klonlayın:**
   ```bash
   git clone [https://github.com/azekra/YMH219-Translator.git](https://github.com/azekra/YMH219-Translator.git)
   ```
3. **Projeyi Açın:**
   İndirdiğiniz klasör içerisindeki `.sln` veya `.slnx` çözüm dosyasını **Visual Studio** ile açın.
4. **Derleyin ve Çalıştırın:**
   Üst menüden **Başlat (Start)** butonuna tıklayın veya klavyeden `F5` tuşuna basarak uygulamayı başlatın.

---

## ✨ Uygulamanın Temel Özellikleri

* **Çok Dilli Çeviri Desteği:** Kullanıcı kaynak dili ve hedef dili açılır listelerden (`ComboBox`) seçerek girdiği metni hızlıca çevirebilir.
* **Asenkron ve Akıcı Arayüz:** API istekleri `async`/`await` ile arka planda yürütülür; çeviri işlemi sürerken uygulama penceresi donmaz ve kullanıcıya işlem durumu bildirilir.
* **Nesne Tabanlı Servis Mimarisi:** Tüm HTTP istekleri ve JSON ayrıştırma işlemleri arayüz kodundan ayrıştırılarak `CeviriServisi` sınıfı içerisinde kapsüllenmiştir.
* **Kapsamlı Hata Yönetimi:** İnternet bağlantısının kesik olması (çevrimdışı durum), boş metin girilmesi veya API servisinin yanıt vermemesi gibi durumlarda uygulama çökmeden kullanıcıya anlaşılır hata mesajları gösterir.

### 🧱 Proje Yapısı

| Dosya | Açıklama |
|---|---|
| `Program.cs` | Uygulamanın başlangıç noktasıdır. |
| `Form1.cs` | Kullanıcı arayüzü kontrollerini (`TextBox`, `ComboBox`, `Button`) ve kullanıcı etkileşimlerini yönetir. |
| `CeviriServisi.cs` | `HttpClient` ile API bağlantısını kurar, JSON yanıtını çözümler ve çeviri sonucunu döndürür. |

---

## 📝 Bilinen Sınırlamalar ve Geliştirme Notları

* **İnternet Bağımlılığı:** Uygulama harici bir web API'sine bağlandığı için çeviri işlemlerinde aktif internet bağlantısı gerektirir.
* **API Kullanım Limitleri:** Ücretsiz sürümde kullanılan çeviri API'sinin günlük karakter veya istek sınırı bulunabilir.
* **Güvenlik ve API Anahtarı:** Anahtar gerektiren bir API tercih edilmesi durumunda API anahtarı kaynak koda gömülmemeli, yerel yapılandırma dosyasında tutulmalı ve `.gitignore` ile sürüm kontrolü dışında bırakılmalıdır.
* **Gelecek Geliştirmeler:** İlerleyen sürümlerde çeviri geçmişini listeleme, geçmişi dosyaya kaydetme ve çevrilen metni sesli okutma (Text-to-Speech) özellikleri eklenebilir.
* **Depo Notları:** Derleme çıktıları ve Visual Studio geçici dosyaları (`bin/`, `obj/`, `.vs/`) `.gitignore` dosyası aracılığıyla sürüm kontrolü dışında tutulmaktadır.

---

## 👨‍💻 Geliştirici Bilgileri

* **Ad Soyad:** [Enes Zukra]
* **Öğrenci Numarası:** [250541616]

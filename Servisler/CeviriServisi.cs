using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using YMH219_Translator.Modeller;

namespace YMH219_Translator.Servisler
{
    /// <summary>
    /// Çeviri işlemini kapsülleyen servis sınıfı.
    /// HttpClient ile MyMemory (anahtarsız/ücretsiz) servisine asenkron istek atar,
    /// dönen JSON cevabını System.Text.Json ile çözümler.
    /// Oluşan tüm ağ, servis ve girdi hataları <see cref="CeviriHatasi"/> olarak fırlatılır;
    /// böylece arayüz katmanı ham (raw) istisnalarla uğraşmak zorunda kalmaz.
    /// </summary>
    public class CeviriServisi : IDisposable
    {
        private const string ServisAdresi = "https://api.mymemory.translated.net/get";

        private readonly HttpClient _httpClient;

        public CeviriServisi()
        {
            _httpClient = new HttpClient
            {
                // Kullanıcıyı sonsuza kadar bekletmemek için makul bir zaman aşımı.
                Timeout = TimeSpan.FromSeconds(15)
            };
        }

        /// <summary>
        /// Verilen metni kaynak dilden hedef dile asenkron olarak çevirir.
        /// Çağıran taraf (arayüz) bu metodu await ile beklediği için UI donmaz.
        /// </summary>
        /// <param name="metin">Çevrilecek metin.</param>
        /// <param name="kaynakKod">Kaynak dil kodu (ör. "tr").</param>
        /// <param name="hedefKod">Hedef dil kodu (ör. "en").</param>
        /// <param name="iptalToken">İsteği iptal etmek için kullanılabilir.</param>
        /// <returns>Çeviri sonucu.</returns>
        /// <exception cref="CeviriHatasi">Girdi, ağ veya servis kaynaklı hatalarda.</exception>
        public async Task<CeviriSonucu> CevirAsync(
            string metin,
            string kaynakKod,
            string hedefKod,
            CancellationToken iptalToken = default)
        {
            // --- Girdi denetimi ---
            if (string.IsNullOrWhiteSpace(metin))
            {
                throw new CeviriHatasi("Çevrilecek metin boş olamaz.");
            }

            if (string.IsNullOrWhiteSpace(kaynakKod) || string.IsNullOrWhiteSpace(hedefKod))
            {
                throw new CeviriHatasi("Lütfen kaynak ve hedef dili seçiniz.");
            }

            if (string.Equals(kaynakKod, hedefKod, StringComparison.OrdinalIgnoreCase))
            {
                throw new CeviriHatasi("Kaynak ve hedef dil aynı olamaz. Lütfen farklı bir dil seçiniz.");
            }

            string istekAdresi =
                $"{ServisAdresi}?q={Uri.EscapeDataString(metin)}" +
                $"&langpair={Uri.EscapeDataString(kaynakKod)}%7C{Uri.EscapeDataString(hedefKod)}";

            // --- Ağ isteği ---
            string icerik;
            try
            {
                using HttpResponseMessage yanit = await _httpClient
                    .GetAsync(istekAdresi, iptalToken)
                    .ConfigureAwait(false);

                if (!yanit.IsSuccessStatusCode)
                {
                    throw new CeviriHatasi(
                        $"Çeviri servisine ulaşılamadı (HTTP {(int)yanit.StatusCode} - {yanit.ReasonPhrase}). " +
                        "Lütfen daha sonra tekrar deneyiniz.");
                }

                icerik = await yanit.Content.ReadAsStringAsync(iptalToken).ConfigureAwait(false);
            }
            catch (CeviriHatasi)
            {
                throw;
            }
            catch (TaskCanceledException) when (!iptalToken.IsCancellationRequested)
            {
                // İptal edilmediyse bu bir zaman aşımıdır.
                throw new CeviriHatasi(
                    "İstek zaman aşımına uğradı. İnternet bağlantınız yavaş olabilir, lütfen tekrar deneyiniz.");
            }
            catch (HttpRequestException ağHatasi)
            {
                // İnternet yoksa veya servise ulaşılamıyorsa buraya düşer (çevrimdışı senaryo).
                throw new CeviriHatasi(
                    "İnternet bağlantısı kurulamadı. Lütfen bağlantınızı kontrol edip tekrar deneyiniz.",
                    ağHatasi);
            }

            // --- JSON çözümleme ---
            MyMemoryYanit? servisYaniti;
            try
            {
                servisYaniti = JsonSerializer.Deserialize<MyMemoryYanit>(icerik);
            }
            catch (JsonException jsonHatasi)
            {
                throw new CeviriHatasi("Çeviri servisinden beklenmeyen bir cevap alındı.", jsonHatasi);
            }

            if (servisYaniti is null)
            {
                throw new CeviriHatasi("Çeviri servisinden boş bir cevap alındı.");
            }

            if (servisYaniti.DurumKodu != 200)
            {
                throw new CeviriHatasi(
                    string.IsNullOrWhiteSpace(servisYaniti.ResponseDetails)
                        ? "Çeviri servisi isteği reddetti."
                        : $"Çeviri servisi hatası: {servisYaniti.ResponseDetails}");
            }

            string? cevrilmisMetin = servisYaniti.ResponseData?.TranslatedText;
            if (string.IsNullOrWhiteSpace(cevrilmisMetin))
            {
                throw new CeviriHatasi("Servisten geçerli bir çeviri sonucu alınamadı.");
            }

            return new CeviriSonucu
            {
                KaynakMetin = metin,
                // Servis bazen HTML varlıkları (ör. &#39;) döndürebildiği için çözümlüyoruz.
                CevrilmisMetin = WebUtility.HtmlDecode(cevrilmisMetin).Trim(),
                KaynakDil = kaynakKod,
                HedefDil = hedefKod,
                EslesmeOrani = servisYaniti.ResponseData?.Match ?? 0
            };
        }

        public void Dispose()
        {
            _httpClient.Dispose();
            GC.SuppressFinalize(this);
        }

        // --- MyMemory JSON cevabının eşlendiği iç (private) model sınıfları ---

        private sealed class MyMemoryYanit
        {
            [JsonPropertyName("responseData")]
            public MyMemoryVeri? ResponseData { get; set; }

            [JsonPropertyName("responseStatus")]
            public JsonElement ResponseStatus { get; set; }

            [JsonPropertyName("responseDetails")]
            public string? ResponseDetails { get; set; }

            /// <summary>
            /// responseStatus alanı servise göre sayı ("200") ya da metin ("200")
            /// olarak dönebildiği için güvenli şekilde int'e çevrilir.
            /// </summary>
            public int DurumKodu =>
                ResponseStatus.ValueKind switch
                {
                    JsonValueKind.Number => ResponseStatus.GetInt32(),
                    JsonValueKind.String => int.TryParse(ResponseStatus.GetString(), out int kod) ? kod : 0,
                    _ => 0
                };
        }

        private sealed class MyMemoryVeri
        {
            [JsonPropertyName("translatedText")]
            public string? TranslatedText { get; set; }

            [JsonPropertyName("match")]
            public double Match { get; set; }
        }
    }
}

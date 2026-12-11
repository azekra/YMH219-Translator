using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using YMH219_Translator.Modeller;

namespace YMH219_Translator.Servisler
{
    /// <summary>
    /// Çeviri işlemini kapsülleyen servis sınıfı.
    /// HttpClient ile anahtarsız/ücretsiz çeviri servislerine asenkron istek atar ve
    /// dönen JSON cevabını System.Text.Json ile çözümler.
    ///
    /// Doğruluk için iki motor birlikte kullanılır:
    ///   1) Google (anahtarsız uç nokta) — yüksek kaliteli makine çevirisi, birincil motor.
    ///   2) MyMemory (anahtarsız)          — birincil motor yanıt vermezse yedek motor.
    ///
    /// Her iki servis de tek istekte sınırlı uzunluk kabul ettiğinden uzun metinler
    /// otomatik olarak parçalara bölünüp sırayla çevrilir.
    /// Oluşan tüm ağ, servis ve girdi hataları <see cref="CeviriHatasi"/> olarak fırlatılır.
    /// </summary>
    public class CeviriServisi : IDisposable
    {
        // Birincil motor: Google anahtarsız çeviri uç noktası (metin çevirisi).
        private const string GoogleAdresi = "https://translate.googleapis.com/translate_a/single";

        // Yedek motor: MyMemory anahtarsız servisi.
        private const string MyMemoryAdresi = "https://api.mymemory.translated.net/get";

        // Tek istekte gönderilecek en fazla karakter (her iki servis için güvenli pay).
        private const int MaksParcaUzunlugu = 450;

        private readonly HttpClient _httpClient;

        public CeviriServisi()
        {
            _httpClient = new HttpClient
            {
                // Kullanıcıyı sonsuza kadar bekletmemek için makul bir zaman aşımı.
                Timeout = TimeSpan.FromSeconds(20)
            };

            // Google uç noktası tarayıcı benzeri istek başlığı bekleyebilir.
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko)");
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

            // --- Uzun metni servis sınırına göre parçala ---
            List<string> parcalar = ParcalaraAyir(metin);

            var cevrilenParcalar = new List<string>(parcalar.Count);
            double toplamEslesme = 0;

            foreach (string parca in parcalar)
            {
                iptalToken.ThrowIfCancellationRequested();

                (string ceviri, double eslesme) = await TekParcaCevirAsync(parca, kaynakKod, hedefKod, iptalToken)
                    .ConfigureAwait(false);

                cevrilenParcalar.Add(ceviri);
                toplamEslesme += eslesme;
            }

            return new CeviriSonucu
            {
                KaynakMetin = metin,
                CevrilmisMetin = string.Join(" ", cevrilenParcalar),
                KaynakDil = kaynakKod,
                HedefDil = hedefKod,
                EslesmeOrani = parcalar.Count > 0 ? toplamEslesme / parcalar.Count : 0
            };
        }

        /// <summary>
        /// Tek bir metin parçasını çevirir. Önce birincil motor (Google) denenir;
        /// başarısız olursa yedek motor (MyMemory) devreye girer. Böylece çeviri
        /// kalitesi yüksek tutulurken tek bir servisin kesintisinden etkilenilmez.
        /// </summary>
        private async Task<(string Ceviri, double Eslesme)> TekParcaCevirAsync(
            string metin,
            string kaynakKod,
            string hedefKod,
            CancellationToken iptalToken)
        {
            try
            {
                string ceviri = await GoogleCevirAsync(metin, kaynakKod, hedefKod, iptalToken).ConfigureAwait(false);
                return (ceviri, 1.0);
            }
            catch (CeviriHatasi)
            {
                // Birincil motor başarısız oldu (ör. kota/erişim) → yedeğe geç.
            }

            return await MyMemoryCevirAsync(metin, kaynakKod, hedefKod, iptalToken).ConfigureAwait(false);
        }

        // ---------------------------------------------------------------
        //  Birincil motor: Google (anahtarsız)
        // ---------------------------------------------------------------

        /// <summary>Metni Google anahtarsız uç noktasıyla çevirir.</summary>
        private async Task<string> GoogleCevirAsync(
            string metin,
            string kaynakKod,
            string hedefKod,
            CancellationToken iptalToken)
        {
            string istekAdresi =
                $"{GoogleAdresi}?client=gtx&sl={Uri.EscapeDataString(kaynakKod)}" +
                $"&tl={Uri.EscapeDataString(hedefKod)}&dt=t" +
                $"&q={Uri.EscapeDataString(metin)}";

            string icerik = await IcerikAlAsync(istekAdresi, iptalToken).ConfigureAwait(false);

            // Google cevabı iç içe dizilerden oluşur:
            // [ [ ["çevrilmiş parça", "özgün parça", ...], ["parça2", ...] ], null, "tr", ... ]
            // Tüm çeviri parçaları sırayla birleştirilir.
            try
            {
                using JsonDocument belge = JsonDocument.Parse(icerik);
                JsonElement kok = belge.RootElement;

                if (kok.ValueKind != JsonValueKind.Array || kok.GetArrayLength() == 0 ||
                    kok[0].ValueKind != JsonValueKind.Array)
                {
                    throw new CeviriHatasi("Çeviri servisinden beklenmeyen bir cevap alındı.");
                }

                var birlestirici = new StringBuilder();
                foreach (JsonElement parca in kok[0].EnumerateArray())
                {
                    if (parca.ValueKind == JsonValueKind.Array && parca.GetArrayLength() > 0 &&
                        parca[0].ValueKind == JsonValueKind.String)
                    {
                        birlestirici.Append(parca[0].GetString());
                    }
                }

                string ceviri = SonucuTemizle(birlestirici.ToString());
                if (string.IsNullOrWhiteSpace(ceviri))
                {
                    throw new CeviriHatasi("Servisten geçerli bir çeviri sonucu alınamadı.");
                }

                return ceviri;
            }
            catch (JsonException jsonHatasi)
            {
                throw new CeviriHatasi("Çeviri servisinden beklenmeyen bir cevap alındı.", jsonHatasi);
            }
        }

        // ---------------------------------------------------------------
        //  Yedek motor: MyMemory (anahtarsız)
        // ---------------------------------------------------------------

        /// <summary>Metni MyMemory anahtarsız servisiyle çevirir ve eşleşme oranını döndürür.</summary>
        private async Task<(string Ceviri, double Eslesme)> MyMemoryCevirAsync(
            string metin,
            string kaynakKod,
            string hedefKod,
            CancellationToken iptalToken)
        {
            string istekAdresi =
                $"{MyMemoryAdresi}?q={Uri.EscapeDataString(metin)}" +
                $"&langpair={Uri.EscapeDataString(kaynakKod)}%7C{Uri.EscapeDataString(hedefKod)}";

            string icerik = await IcerikAlAsync(istekAdresi, iptalToken).ConfigureAwait(false);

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

            string? hamCeviri = servisYaniti.ResponseData?.TranslatedText;
            if (string.IsNullOrWhiteSpace(hamCeviri))
            {
                throw new CeviriHatasi("Servisten geçerli bir çeviri sonucu alınamadı.");
            }

            return (SonucuTemizle(hamCeviri), servisYaniti.ResponseData?.Match ?? 0);
        }

        // ---------------------------------------------------------------
        //  Ortak yardımcılar
        // ---------------------------------------------------------------

        /// <summary>
        /// Verilen adrese asenkron GET isteği atar ve gövdeyi döndürür.
        /// Ağ ve HTTP hatalarını kullanıcıya anlaşılır <see cref="CeviriHatasi"/> mesajlarına dönüştürür.
        /// </summary>
        private async Task<string> IcerikAlAsync(string istekAdresi, CancellationToken iptalToken)
        {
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

                return await yanit.Content.ReadAsStringAsync(iptalToken).ConfigureAwait(false);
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
        }

        /// <summary>
        /// Metni servis sınırına uygun parçalara böler. Öncelik kelime sınırlarından,
        /// gerekirse tek bir uzun kelime zorla bölünür.
        /// </summary>
        private static List<string> ParcalaraAyir(string metin)
        {
            var parcalar = new List<string>();

            if (metin.Length <= MaksParcaUzunlugu)
            {
                parcalar.Add(metin);
                return parcalar;
            }

            var sb = new StringBuilder();
            foreach (string kelime in metin.Split(' '))
            {
                // Tek başına sınırdan uzun bir kelime (nadir): zorla böl.
                if (kelime.Length > MaksParcaUzunlugu)
                {
                    if (sb.Length > 0)
                    {
                        parcalar.Add(sb.ToString());
                        sb.Clear();
                    }

                    for (int i = 0; i < kelime.Length; i += MaksParcaUzunlugu)
                    {
                        int uzunluk = Math.Min(MaksParcaUzunlugu, kelime.Length - i);
                        parcalar.Add(kelime.Substring(i, uzunluk));
                    }

                    continue;
                }

                if (sb.Length > 0 && sb.Length + 1 + kelime.Length > MaksParcaUzunlugu)
                {
                    parcalar.Add(sb.ToString());
                    sb.Clear();
                }

                if (sb.Length > 0)
                {
                    sb.Append(' ');
                }

                sb.Append(kelime);
            }

            if (sb.Length > 0)
            {
                parcalar.Add(sb.ToString());
            }

            return parcalar;
        }

        /// <summary>
        /// Servisten dönen metni kullanıma hazırlar: HTML varlıklarını çözer,
        /// baştaki madde işaretlerini (bazen çeviri belleğinden gelen "- ", "• ") temizler
        /// ve fazla boşlukları sadeleştirir.
        /// </summary>
        private static string SonucuTemizle(string metin)
        {
            string sonuc = WebUtility.HtmlDecode(metin).Trim();

            // Çeviri belleğinden gelebilen baştaki madde işaretlerini kaldır.
            sonuc = Regex.Replace(sonuc, @"^[-*\u2022\u00B7]\s+", string.Empty);

            // Ardışık boşluk/sekme karakterlerini tek boşluğa indir.
            sonuc = Regex.Replace(sonuc, @"[ \t]{2,}", " ");

            return sonuc.Trim();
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
            /// responseStatus alanı servise göre sayı ya da metin olarak dönebildiği için
            /// güvenli şekilde int'e çevrilir.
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

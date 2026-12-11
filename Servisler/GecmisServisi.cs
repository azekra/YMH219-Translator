using System.Text.Json;
using YMH219_Translator.Modeller;

namespace YMH219_Translator.Servisler
{
    /// <summary>
    /// Çeviri geçmişini bellekte tutan ve JSON dosyasına kaydedip yükleyen servis.
    /// Dosya işlemleri sırasında oluşan hatalar uygulamayı çökertmemek için yutulur;
    /// geçmiş yalnızca bellekte güncel kalır.
    /// (İsteğe bağlı geliştirme: çeviri geçmişini dosyaya kaydetme.)
    /// </summary>
    public class GecmisServisi
    {
        private const int MaksKayitSayisi = 100;
        private const string DosyaAdi = "ceviri_gecmisi.json";

        private static readonly JsonSerializerOptions JsonAyarlari = new() { WriteIndented = true };

        private readonly string _dosyaYolu;
        private readonly List<GecmisKaydi> _kayitlar = new();

        public GecmisServisi()
        {
            // Geçmiş dosyası uygulamanın çalıştığı klasörde tutulur.
            _dosyaYolu = Path.Combine(AppContext.BaseDirectory, DosyaAdi);
        }

        /// <summary>Bellekteki geçmiş kayıtları (en yeni kayıt ilk sırada).</summary>
        public IReadOnlyList<GecmisKaydi> Kayitlar => _kayitlar;

        /// <summary>Yeni bir kayıt ekler, en fazla <see cref="MaksKayitSayisi"/> kayıt tutar ve dosyaya yazar.</summary>
        public void Ekle(GecmisKaydi kayit)
        {
            _kayitlar.Insert(0, kayit);

            if (_kayitlar.Count > MaksKayitSayisi)
            {
                _kayitlar.RemoveRange(MaksKayitSayisi, _kayitlar.Count - MaksKayitSayisi);
            }

            Kaydet();
        }

        /// <summary>Tüm geçmişi siler ve dosyayı günceller.</summary>
        public void Temizle()
        {
            _kayitlar.Clear();
            Kaydet();
        }

        /// <summary>Geçmişi dosyadan yükler; dosya yoksa veya bozuksa sessizce boş kalır.</summary>
        public void Yukle()
        {
            _kayitlar.Clear();

            if (!File.Exists(_dosyaYolu))
            {
                return;
            }

            try
            {
                string json = File.ReadAllText(_dosyaYolu);
                List<GecmisKaydi>? yuklenen = JsonSerializer.Deserialize<List<GecmisKaydi>>(json);

                if (yuklenen is not null)
                {
                    _kayitlar.AddRange(yuklenen);
                }
            }
            catch (Exception)
            {
                // Bozuk/erişilemez dosya durumunda uygulama çalışmaya devam eder.
                _kayitlar.Clear();
            }
        }

        private void Kaydet()
        {
            try
            {
                string json = JsonSerializer.Serialize(_kayitlar, JsonAyarlari);
                File.WriteAllText(_dosyaYolu, json);
            }
            catch (Exception)
            {
                // Yazma başarısız olsa bile bellek içi geçmiş korunur.
            }
        }
    }
}

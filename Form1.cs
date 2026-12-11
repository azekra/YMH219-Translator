using System.Speech.Synthesis;
using YMH219_Translator.Modeller;
using YMH219_Translator.Servisler;

namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        // Çeviri işini kapsülleyen servis nesnesi (bkz. Servisler/CeviriServisi.cs).
        private readonly CeviriServisi _ceviriServisi = new();

        // Geçmişi bellekte tutup dosyaya kaydeden servis (bkz. Servisler/GecmisServisi.cs).
        private readonly GecmisServisi _gecmisServisi = new();

        // Çeviriyi sesli okumak için kullanılan sentezleyici.
        private readonly SpeechSynthesizer _sesliOkuyucu = new();

        public Form1()
        {
            InitializeComponent();

            DilleriYukle();
            GecmisiYukle();

            // Form kapanınca kaynakları serbest bırak.
            FormClosed += (_, _) =>
            {
                _sesliOkuyucu.Dispose();
                _ceviriServisi.Dispose();
            };
        }

        // ---------------------------------------------------------------
        //  Başlangıç / hazırlık
        // ---------------------------------------------------------------

        /// <summary>ComboBox'lara hazır dil listesini doldurur ve varsayılan seçimleri yapar.</summary>
        private void DilleriYukle()
        {
            cmbKaynakDil.DisplayMember = nameof(Dil.Ad);
            cmbKaynakDil.DataSource = Diller.Tumu.ToList();
            cmbKaynakDil.SelectedIndex = 0; // Türkçe

            cmbHedefDil.DisplayMember = nameof(Dil.Ad);
            cmbHedefDil.DataSource = Diller.Tumu.ToList();
            cmbHedefDil.SelectedIndex = 1; // İngilizce
        }

        /// <summary>Kaydedilmiş çeviri geçmişini dosyadan yükler.</summary>
        private void GecmisiYukle()
        {
            _gecmisServisi.Yukle();
            GecmisListesiniYenile();
        }

        /// <summary>Geçmiş listesini servisteki güncel kayıtlarla yeniler.</summary>
        private void GecmisListesiniYenile()
        {
            lstGecmis.BeginUpdate();
            lstGecmis.Items.Clear();

            foreach (GecmisKaydi kayit in _gecmisServisi.Kayitlar)
            {
                lstGecmis.Items.Add(kayit);
            }

            lstGecmis.EndUpdate();
        }

        // ---------------------------------------------------------------
        //  Çeviri işlemleri
        // ---------------------------------------------------------------

        /// <summary>Çevir butonuna basıldığında çalışır. İstek asenkron atıldığı için arayüz donmaz.</summary>
        private async void btnCevir_Click(object sender, EventArgs e)
        {
            if (cmbKaynakDil.SelectedItem is not Dil kaynakDil || cmbHedefDil.SelectedItem is not Dil hedefDil)
            {
                DurumGoster("Lütfen kaynak ve hedef dili seçiniz.", hata: true);
                return;
            }

            string metin = txtKaynakMetin.Text;
            if (string.IsNullOrWhiteSpace(metin))
            {
                DurumGoster("Lütfen çevrilecek metni giriniz.", hata: true);
                txtKaynakMetin.Focus();
                return;
            }

            MesgulAyarla(true);
            try
            {
                CeviriSonucu sonuc = await _ceviriServisi.CevirAsync(metin, kaynakDil.Kod, hedefDil.Kod);

                txtCeviriSonucu.Text = sonuc.CevrilmisMetin;

                GecmiseEkle(kaynakDil, hedefDil, metin, sonuc.CevrilmisMetin);

                // Eşleşme oranı yalnızca yedek motor (MyMemory) kullanıldığında 1'den küçük olur.
                int oran = (int)Math.Round(sonuc.EslesmeOrani * 100);
                string ekBilgi = oran < 100 ? $"  •  eşleşme oranı: %{oran}" : string.Empty;
                DurumGoster($"Çeviri tamamlandı ({kaynakDil.Ad} → {hedefDil.Ad}){ekBilgi}", hata: false);
            }
            catch (CeviriHatasi hata)
            {
                // Beklenen (ağ / servis / girdi) hataları: kullanıcıya anlaşılır mesaj göster, uygulama kapanmasın.
                txtCeviriSonucu.Clear();
                DurumGoster(hata.Message, hata: true);
            }
            catch (Exception beklenmeyenHata)
            {
                // Öngörülmeyen durumlarda da uygulamanın çökmemesi için güvenlik ağı.
                txtCeviriSonucu.Clear();
                DurumGoster($"Beklenmeyen bir hata oluştu: {beklenmeyenHata.Message}", hata: true);
            }
            finally
            {
                MesgulAyarla(false);
            }
        }

        /// <summary>Başarılı çeviriyi geçmişe ekler ve listeyi günceller.</summary>
        private void GecmiseEkle(Dil kaynakDil, Dil hedefDil, string kaynakMetin, string cevrilmisMetin)
        {
            _gecmisServisi.Ekle(new GecmisKaydi
            {
                Tarih = DateTime.Now,
                KaynakDil = kaynakDil.Ad,
                HedefDil = hedefDil.Ad,
                KaynakMetin = kaynakMetin,
                CevrilmisMetin = cevrilmisMetin
            });

            GecmisListesiniYenile();
        }

        // ---------------------------------------------------------------
        //  Diğer butonlar
        // ---------------------------------------------------------------

        /// <summary>Kaynak ve hedef dili karşılıklı değiştirir.</summary>
        private void btnDegistir_Click(object sender, EventArgs e)
        {
            int kaynakIndeks = cmbKaynakDil.SelectedIndex;
            cmbKaynakDil.SelectedIndex = cmbHedefDil.SelectedIndex;
            cmbHedefDil.SelectedIndex = kaynakIndeks;
        }

        /// <summary>Giriş ve çeviri alanlarını temizler.</summary>
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtKaynakMetin.Clear();
            txtCeviriSonucu.Clear();
            DurumGoster(string.Empty, hata: false);
            txtKaynakMetin.Focus();
        }

        /// <summary>Çevrilen metni sesli okur.</summary>
        private void btnSesliOku_Click(object sender, EventArgs e)
        {
            string metin = txtCeviriSonucu.Text;

            if (string.IsNullOrWhiteSpace(metin))
            {
                DurumGoster("Sesli okunacak bir çeviri yok. Önce bir metin çevirin.", hata: true);
                return;
            }

            try
            {
                SeslendiriciDilSec();

                _sesliOkuyucu.SpeakAsyncCancelAll();
                _sesliOkuyucu.SpeakAsync(metin);

                DurumGoster("Çeviri sesli okunuyor...", hata: false);
            }
            catch (Exception hata)
            {
                DurumGoster($"Sesli okuma başlatılamadı: {hata.Message}", hata: true);
            }
        }

        /// <summary>Hedef dile uygun bir ses yüklüyse onu seçer; yoksa mevcut sesi kullanır.</summary>
        private void SeslendiriciDilSec()
        {
            if (cmbHedefDil.SelectedItem is not Dil hedefDil)
            {
                return;
            }

            string hedefKisa = hedefDil.Kod.Split('-')[0];

            foreach (InstalledVoice ses in _sesliOkuyucu.GetInstalledVoices())
            {
                if (!ses.Enabled)
                {
                    continue;
                }

                var kultur = ses.VoiceInfo?.Culture;
                string? sesAdi = ses.VoiceInfo?.Name;

                if (kultur is null || string.IsNullOrWhiteSpace(sesAdi))
                {
                    continue;
                }

                if (kultur.TwoLetterISOLanguageName.Equals(hedefKisa, StringComparison.OrdinalIgnoreCase))
                {
                    _sesliOkuyucu.SelectVoice(sesAdi);
                    return;
                }
            }
        }

        // ---------------------------------------------------------------
        //  Geçmiş işlemleri
        // ---------------------------------------------------------------

        /// <summary>Geçmişteki bir kayda çift tıklanınca o çeviriyi ekrana yükler.</summary>
        private void lstGecmis_DoubleClick(object sender, EventArgs e)
        {
            if (lstGecmis.SelectedItem is not GecmisKaydi kayit)
            {
                return;
            }

            txtKaynakMetin.Text = kayit.KaynakMetin;
            txtCeviriSonucu.Text = kayit.CevrilmisMetin;

            DiliSec(cmbKaynakDil, kayit.KaynakDil);
            DiliSec(cmbHedefDil, kayit.HedefDil);

            DurumGoster("Geçmişten bir kayıt yüklendi.", hata: false);
        }

        /// <summary>ComboBox'ta verilen ada sahip dili seçer.</summary>
        private static void DiliSec(ComboBox combo, string dilAdi)
        {
            Dil? dil = Diller.Tumu.FirstOrDefault(d => d.Ad == dilAdi);
            if (dil is not null)
            {
                combo.SelectedItem = dil;
            }
        }

        /// <summary>Tüm çeviri geçmişini siler (onay alarak).</summary>
        private void btnGecmisTemizle_Click(object sender, EventArgs e)
        {
            if (_gecmisServisi.Kayitlar.Count == 0)
            {
                DurumGoster("Geçmiş zaten boş.", hata: false);
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Tüm çeviri geçmişi silinsin mi?",
                "Geçmişi Temizle",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                _gecmisServisi.Temizle();
                GecmisListesiniYenile();
                DurumGoster("Çeviri geçmişi temizlendi.", hata: false);
            }
        }

        // ---------------------------------------------------------------
        //  Yardımcılar
        // ---------------------------------------------------------------

        /// <summary>İstek sürerken arayüzü "meşgul" durumuna alır; kullanıcıyı bilgilendirir.</summary>
        private void MesgulAyarla(bool mesgul)
        {
            btnCevir.Enabled = !mesgul;
            btnDegistir.Enabled = !mesgul;
            btnTemizle.Enabled = !mesgul;
            btnSesliOku.Enabled = !mesgul;
            cmbKaynakDil.Enabled = !mesgul;
            cmbHedefDil.Enabled = !mesgul;
            txtKaynakMetin.Enabled = !mesgul;

            btnCevir.Text = mesgul ? "Çevriliyor..." : "Çevir";
            Cursor = mesgul ? Cursors.WaitCursor : Cursors.Default;

            if (mesgul)
            {
                DurumGoster("Çeviri yapılıyor, lütfen bekleyin...", hata: false);
            }
        }

        /// <summary>Alt durum çubuğuna mesaj yazar (hata durumunda kırmızı).</summary>
        private void DurumGoster(string mesaj, bool hata)
        {
            lblDurum.Text = mesaj;
            lblDurum.ForeColor = hata ? Color.FromArgb(220, 38, 38) : Color.FromArgb(100, 116, 139);
        }
    }
}

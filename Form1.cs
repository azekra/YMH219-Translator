using YMH219_Translator.Modeller;
using YMH219_Translator.Servisler;

namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        // Çeviri işini kapsülleyen servis nesnesi (bkz. Servisler/CeviriServisi.cs).
        private readonly CeviriServisi _ceviriServisi = new();

        public Form1()
        {
            InitializeComponent();

            DilleriYukle();

            // Form kapanınca HttpClient kaynağını serbest bırak.
            FormClosed += (_, _) => _ceviriServisi.Dispose();
        }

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
                DurumGoster($"Çeviri tamamlandı ({kaynakDil.Ad} → {hedefDil.Ad}).", hata: false);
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

        /// <summary>İstek sürerken formu "meşgul" durumuna alır; kullanıcıyı bilgilendirir.</summary>
        private void MesgulAyarla(bool mesgul)
        {
            btnCevir.Enabled = !mesgul;
            btnDegistir.Enabled = !mesgul;
            cmbKaynakDil.Enabled = !mesgul;
            cmbHedefDil.Enabled = !mesgul;
            txtKaynakMetin.Enabled = !mesgul;
            btnTemizle.Enabled = !mesgul;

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
            lblDurum.ForeColor = hata ? Color.Firebrick : Color.DimGray;
        }
    }
}

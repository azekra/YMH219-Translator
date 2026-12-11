namespace YMH219_Translator.Modeller
{
    /// <summary>
    /// Çeviri geçmişinde tutulan tek bir kayıt.
    /// (İsteğe bağlı geliştirme: çeviri geçmişini tutma ve listeleme.)
    /// </summary>
    public class GecmisKaydi
    {
        /// <summary>Kaydın oluşturulma zamanı.</summary>
        public DateTime Tarih { get; set; } = DateTime.Now;

        /// <summary>Kaynak dilin görünen adı (ör. "Türkçe").</summary>
        public string KaynakDil { get; set; } = string.Empty;

        /// <summary>Hedef dilin görünen adı (ör. "İngilizce").</summary>
        public string HedefDil { get; set; } = string.Empty;

        /// <summary>Çevrilen özgün metin.</summary>
        public string KaynakMetin { get; set; } = string.Empty;

        /// <summary>Elde edilen çeviri.</summary>
        public string CevrilmisMetin { get; set; } = string.Empty;

        /// <summary>ListBox gibi kontrollerde tek satırda okunabilir gösterim.</summary>
        public override string ToString()
        {
            string kisaMetin = KaynakMetin.Length > 32 ? KaynakMetin[..32] + "…" : KaynakMetin;
            return $"{Tarih:dd.MM HH:mm}  •  {KaynakDil} → {HedefDil}  •  {kisaMetin}";
        }
    }
}

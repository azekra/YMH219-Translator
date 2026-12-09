namespace YMH219_Translator.Modeller
{
    /// <summary>
    /// Çeviri servisinden dönen başarılı bir çeviri işleminin sonucunu temsil eder.
    /// </summary>
    public class CeviriSonucu
    {
        /// <summary>Çevrilmek üzere gönderilen özgün metin.</summary>
        public string KaynakMetin { get; init; } = string.Empty;

        /// <summary>Servisten dönen çevrilmiş metin.</summary>
        public string CevrilmisMetin { get; init; } = string.Empty;

        /// <summary>Kaynak dil kodu.</summary>
        public string KaynakDil { get; init; } = string.Empty;

        /// <summary>Hedef dil kodu.</summary>
        public string HedefDil { get; init; } = string.Empty;

        /// <summary>Servisin bildirdiği eşleşme oranı (0.0 - 1.0 arası).</summary>
        public double EslesmeOrani { get; init; }
    }
}

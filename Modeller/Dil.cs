namespace YMH219_Translator.Modeller
{
    /// <summary>
    /// Çeviri servisinde kullanılan bir dili temsil eder.
    /// <see cref="Kod"/> servise gönderilen dil kodudur (ör. "tr", "en", "zh-CN"),
    /// <see cref="Ad"/> ise kullanıcıya gösterilen okunabilir addır.
    /// </summary>
    public class Dil
    {
        public Dil(string kod, string ad)
        {
            Kod = kod;
            Ad = ad;
        }

        /// <summary>Servise gönderilen dil kodu.</summary>
        public string Kod { get; }

        /// <summary>Kullanıcıya gösterilen dil adı.</summary>
        public string Ad { get; }

        /// <summary>ComboBox gibi kontrollerde okunabilir metnin gösterilmesini sağlar.</summary>
        public override string ToString() => Ad;
    }
}

namespace YMH219_Translator.Modeller
{
    /// <summary>
    /// Uygulamada kaynak/hedef dil seçimi için sunulan hazır dil listesi.
    /// (İsteğe bağlı geliştirme: menüden kolay seçim.)
    /// </summary>
    public static class Diller
    {
        /// <summary>Desteklenen tüm diller.</summary>
        public static IReadOnlyList<Dil> Tumu { get; } = new List<Dil>
        {
            new Dil("tr", "Türkçe"),
            new Dil("en", "İngilizce"),
            new Dil("de", "Almanca"),
            new Dil("fr", "Fransızca"),
            new Dil("es", "İspanyolca"),
            new Dil("it", "İtalyanca"),
            new Dil("pt", "Portekizce"),
            new Dil("ru", "Rusça"),
            new Dil("ar", "Arapça"),
            new Dil("fa", "Farsça"),
            new Dil("zh-CN", "Çince (Basitleştirilmiş)"),
            new Dil("ja", "Japonca"),
            new Dil("ko", "Korece"),
            new Dil("nl", "Hollandaca"),
            new Dil("el", "Yunanca"),
        };

        /// <summary>Verilen koda karşılık gelen dili bulur; bulunamazsa null döner.</summary>
        public static Dil? KodIleBul(string kod)
        {
            return Tumu.FirstOrDefault(d => string.Equals(d.Kod, kod, StringComparison.OrdinalIgnoreCase));
        }
    }
}

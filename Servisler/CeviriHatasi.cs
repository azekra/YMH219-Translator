namespace YMH219_Translator.Servisler
{
    /// <summary>
    /// Çeviri işlemi sırasında oluşan, kullanıcıya doğrudan gösterilebilecek
    /// anlaşılır mesaj taşıyan hata türü. (Ağ, servis ve girdi hataları.)
    /// </summary>
    public class CeviriHatasi : Exception
    {
        public CeviriHatasi(string mesaj) : base(mesaj)
        {
        }

        public CeviriHatasi(string mesaj, Exception icHata) : base(mesaj, icHata)
        {
        }
    }
}

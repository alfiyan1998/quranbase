namespace Quran_Kemenag_for_Windows.Models
{
    public class Ayat
    {
        // ID Surah
        public int SurahId { get; set; }

        // Nomor ayat dalam surah
        public int NomorAyat { get; set; }

        // Teks Al-Qur'an
        public string TeksArab { get; set; } = string.Empty;

        // Transliterasi Latin
        public string Transliterasi { get; set; } = string.Empty;

        // Terjemahan
        public string Terjemahan { get; set; } = string.Empty;

        // Catatan kaki jika tersedia
        public string? CatatanKaki { get; set; }

        // Untuk pengaturan tampilan
        public double UkuranFontArab { get; set; } = 34;
    }
}
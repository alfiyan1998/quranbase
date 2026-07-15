namespace Quran_Kemenag_for_Windows.Models
{
    public class Surah
    {
        public int SurahId { get; set; }

        public string? NamaLatin { get; set; }

        public string? NamaArab { get; set; }

        public string? Kategori { get; set; }

        public int JumlahAyat { get; set; }
    }
}
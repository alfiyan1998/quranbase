namespace Quran_Kemenag_for_Windows.Models
{

    public enum QuranReadingSource
    {
        Surah,
        Juz
    }
    public class QuranReadingParameter
    {
        public QuranReadingSource Source { get; set; }

        public int Number { get; set; }
    }
}

namespace Quran_Kemenag_for_Windows.Models
{
    public class Juz
    {
        public int Number { get; set; }

        public string Title => $"Juz {Number}";
    }
}
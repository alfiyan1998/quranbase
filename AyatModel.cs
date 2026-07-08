namespace Quran_Kemenag_For_Windows
{
    public class AyatModel
    {
        public int AyatNumber { get; set; }
        public string Teks_Arab { get; set; } = string.Empty;
        public string Teks_Latin { get; set; } = string.Empty;
        public string Terjemahan { get; set; } = string.Empty;

        public string Teks_NoAyat => $"{Teks_Arab} - {AyatNumber}";
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quran_Kemenag_for_Windows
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

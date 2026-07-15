using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quran_Kemenag_for_Windows
{
    public class AyatResult
    {
        public int Surah { get; set; }
        public string? SurahName { get; set; }
        public int Ayat { get; set; }
        public string? Text { get; set; }
        public string? Highlighted { get; set; }
        public override string ToString()
        {
            return $"[{Surah}. {SurahName}: {Ayat}]";
        }
    }
}

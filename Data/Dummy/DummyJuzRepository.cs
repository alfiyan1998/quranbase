using Quran_Kemenag_for_Windows.Models;
using System.Collections.Generic;
using System.Linq;

namespace Quran_Kemenag_for_Windows.Data.Dummy
{
    public class DummyJuzRepository
    {
        private readonly List<Juz> _juzList;

        public DummyJuzRepository()
        {
            _juzList = Enumerable
                .Range(1, 30)
                .Select(number => new Juz
                {
                    Number = number
                })
                .ToList();
        }


        // Mengambil semua Juz
        public List<Juz> GetAll()
        {
            return _juzList.ToList();
        }


        // Mengambil Juz berdasarkan nomor
        public Juz? GetByNumber(int number)
        {
            return _juzList
                .FirstOrDefault(j => j.Number == number);
        }
    }
}
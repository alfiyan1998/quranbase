using Quran_Kemenag_for_Windows.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Quran_Kemenag_for_Windows.Data.Dummy
{
    public class DummySurahRepository
    {
        private readonly List<Surah> _surahs = new()
        {
            new Surah
            {
                SurahId = 1,
                NamaLatin = "Al-Fatihah",
                NamaArab = "الفاتحة",
                Kategori = "Makkiyah",
                JumlahAyat = 7
            },

            new Surah
            {
                SurahId = 2,
                NamaLatin = "Al-Baqarah",
                NamaArab = "البقرة",
                Kategori = "Madaniyah",
                JumlahAyat = 286
            },

            new Surah
            {
                SurahId = 3,
                NamaLatin = "Ali 'Imran",
                NamaArab = "آل عمران",
                Kategori = "Madaniyah",
                JumlahAyat = 200
            },

            new Surah
            {
                SurahId = 4,
                NamaLatin = "An-Nisa'",
                NamaArab = "النساء",
                Kategori = "Madaniyah",
                JumlahAyat = 176
            },

            new Surah
            {
                SurahId = 5,
                NamaLatin = "Al-Ma'idah",
                NamaArab = "المائدة",
                Kategori = "Madaniyah",
                JumlahAyat = 120
            },

            new Surah
            {
                SurahId = 6,
                NamaLatin = "Al-An'am",
                NamaArab = "الأنعام",
                Kategori = "Makkiyah",
                JumlahAyat = 165
            },

            new Surah
            {
                SurahId = 7,
                NamaLatin = "Al-A'raf",
                NamaArab = "الأعراف",
                Kategori = "Makkiyah",
                JumlahAyat = 206
            },

            new Surah
            {
                SurahId = 8,
                NamaLatin = "Al-Anfal",
                NamaArab = "الأنفال",
                Kategori = "Madaniyah",
                JumlahAyat = 75
            },

            new Surah
            {
                SurahId = 9,
                NamaLatin = "At-Taubah",
                NamaArab = "التوبة",
                Kategori = "Madaniyah",
                JumlahAyat = 129
            },

            new Surah
            {
                SurahId = 10,
                NamaLatin = "Yunus",
                NamaArab = "يونس",
                Kategori = "Makkiyah",
                JumlahAyat = 109
            }
        };


        // Mengambil semua surah
        public List<Surah> GetAll()
        {
            return _surahs.ToList();
        }


        // Mengambil surah berdasarkan ID
        public Surah? GetById(int id)
        {
            return _surahs
                .FirstOrDefault(s => s.SurahId == id);
        }


        // Mencari surah berdasarkan nama
        public List<Surah> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return GetAll();
            }

            return _surahs
                .Where(s =>
                    s.NamaLatin != null &&
                    s.NamaLatin.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase
                    )
                )
                .ToList();
        }
    }
}
using Quran_Kemenag_for_Windows.Models;
using System.Collections.Generic;
using System.Linq;

namespace Quran_Kemenag_for_Windows.Data.Dummy
{
    public class DummyAyatRepository
    {
        private readonly List<Ayat> _ayats = new()
        {
            // =================================================
            // SURAH 1 - AL-FATIHAH
            // =================================================

            new Ayat
            {
                SurahId = 1,
                NomorAyat = 1,

                TeksArab =
                    "بِسْمِ اللّٰهِ الرَّحْمٰنِ الرَّحِيْمِ",

                Transliterasi =
                    "Bismillāhir-raḥmānir-raḥīm(i).",

                Terjemahan =
                    "Dengan nama Allah Yang Maha Pengasih, Maha Penyayang."
            },

            new Ayat
            {
                SurahId = 1,
                NomorAyat = 2,

                TeksArab =
                    "اَلْحَمْدُ لِلّٰهِ رَبِّ الْعٰلَمِيْنَ",

                Transliterasi =
                    "Al-ḥamdu lillāhi rabbil-‘ālamīn(a).",

                Terjemahan =
                    "Segala puji bagi Allah, Tuhan semesta alam.",

                CatatanKaki =
                    "Allah Swt. disebut rabb (Tuhan) seluruh alam karena Dialah yang telah menciptakan, memelihara, mendidik, mengatur, mengurus, memberi rezeki, dan sebagainya kepada semua makhluk-Nya."
            },

            new Ayat
            {
                SurahId = 1,
                NomorAyat = 3,

                TeksArab =
                    "الرَّحْمٰنِ الرَّحِيْمِ",

                Transliterasi =
                    "Ar-raḥmānir-raḥīm(i).",

                Terjemahan =
                    "Yang Maha Pengasih, Maha Penyayang."
            },

            new Ayat
            {
                SurahId = 1,
                NomorAyat = 4,

                TeksArab =
                    "مٰلِكِ يَوْمِ الدِّيْنِ",

                Transliterasi =
                    "Māliki yaumid-dīn(i).",

                Terjemahan =
                    "Pemilik hari Pembalasan."
            },

            new Ayat
            {
                SurahId = 1,
                NomorAyat = 5,

                TeksArab =
                    "اِيَّاكَ نَعْبُدُ وَاِيَّاكَ نَسْتَعِيْنُ",

                Transliterasi =
                    "Iyyāka na‘budu wa iyyāka nasta‘īn(u).",

                Terjemahan =
                    "Hanya kepada Engkaulah kami menyembah dan hanya kepada Engkaulah kami memohon pertolongan."
            },

            new Ayat
            {
                SurahId = 1,
                NomorAyat = 6,

                TeksArab =
                    "اِهْدِنَا الصِّرَاطَ الْمُسْتَقِيْمَ",

                Transliterasi =
                    "Ihdinaṣ-ṣirāṭal-mustaqīm(a).",

                Terjemahan =
                    "Bimbinglah kami ke jalan yang lurus."
            },

            new Ayat
            {
                SurahId = 1,
                NomorAyat = 7,

                TeksArab =
                    "صِرَاطَ الَّذِيْنَ اَنْعَمْتَ عَلَيْهِمْ غَيْرِ الْمَغْضُوْبِ عَلَيْهِمْ وَلَا الضَّاۤلِّيْنَ",

                Transliterasi =
                    "Ṣirāṭallażīna an‘amta ‘alaihim gairil-magḍūbi ‘alaihim wa laḍ-ḍāllīn(a).",

                Terjemahan =
                    "Yaitu jalan orang-orang yang telah Engkau beri nikmat, bukan jalan mereka yang dimurkai dan bukan pula jalan orang-orang yang sesat."
            }
        };


        // =====================================================
        // GET SEMUA AYAT
        // =====================================================

        public List<Ayat> GetAll()
        {
            return _ayats.ToList();
        }


        // =====================================================
        // GET AYAT BERDASARKAN SURAH
        // =====================================================

        public List<Ayat> GetBySurah(int surahId)
        {
            return _ayats
                .Where(a => a.SurahId == surahId)
                .OrderBy(a => a.NomorAyat)
                .ToList();
        }


        // =====================================================
        // GET SATU AYAT
        // =====================================================

        public Ayat? GetBySurahAndAyat(
            int surahId,
            int nomorAyat)
        {
            return _ayats
                .FirstOrDefault(a =>
                    a.SurahId == surahId &&
                    a.NomorAyat == nomorAyat
                );
        }


        // =====================================================
        // GET RENTANG AYAT
        // =====================================================

        public List<Ayat> GetByRange(
            int surahId,
            int dariAyat,
            int keAyat)
        {
            return _ayats
                .Where(a =>
                    a.SurahId == surahId &&
                    a.NomorAyat >= dariAyat &&
                    a.NomorAyat <= keAyat
                )
                .OrderBy(a => a.NomorAyat)
                .ToList();
        }
    }
}
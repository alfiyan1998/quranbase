using Microsoft.UI.Xaml.Controls;
using Quran_Kemenag_for_Windows.Data.Dummy;
using Quran_Kemenag_for_Windows.Models;
using System.Collections.Generic;
using System.Linq;

namespace Quran_Kemenag_for_Windows.Views
{
    public sealed partial class SurahPage : Page
    {
        // =====================================================
        // REPOSITORY
        // =====================================================

        private readonly DummySurahRepository _repository;


        // =====================================================
        // DATA SURAH
        // =====================================================

        private List<Surah> _surahs = new();


        // =====================================================
        // CONSTRUCTOR
        // =====================================================

        public SurahPage()
        {
            InitializeComponent();

            // Buat repository dummy
            _repository = new DummySurahRepository();

            // Ambil data surah
            LoadSurah();
        }


        // =====================================================
        // LOAD DATA SURAH
        // =====================================================

        private void LoadSurah()
        {
            _surahs = _repository.GetAll();

            SurahList.ItemsSource = _surahs;
        }


        // =====================================================
        // SORTING
        // =====================================================

        private void CmbSort_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            // Event ini dapat dipanggil saat XAML
            // masih melakukan InitializeComponent().
            //
            // Karena itu cek dahulu apakah data tersedia.

            if (_surahs == null ||
                _surahs.Count == 0)
            {
                return;
            }


            // ASCENDING

            if (CmbSort.SelectedIndex == 0)
            {
                SurahList.ItemsSource =
                    _surahs
                        .OrderBy(s => s.SurahId)
                        .ToList();
            }


            // DESCENDING

            else
            {
                SurahList.ItemsSource =
                    _surahs
                        .OrderByDescending(s => s.SurahId)
                        .ToList();
            }
        }


        // =====================================================
        // KLIK SURAH
        // =====================================================

        private void SurahList_ItemClick(
            object sender,
            ItemClickEventArgs e)
        {
            if (e.ClickedItem is Surah selectedSurah)
            {
                var parameter = new QuranReadingParameter
                {
                    Source = QuranReadingSource.Surah,
                    Number = selectedSurah.SurahId
                };

                Frame.Navigate(
                    typeof(QuranReadingPage),
                    parameter
                );

                // Nanti navigasi ke halaman membaca surah:
                //
                // Frame.Navigate(
                //     typeof(SurahReadingPage),
                //     selectedSurah.SurahId
                // );
            }
        }
    }
}
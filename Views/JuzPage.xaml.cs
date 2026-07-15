using Microsoft.UI.Xaml.Controls;
using Quran_Kemenag_for_Windows.Data.Dummy;
using Quran_Kemenag_for_Windows.Models;
using System.Collections.Generic;
using System.Linq;

namespace Quran_Kemenag_for_Windows.Views
{
    public sealed partial class JuzPage : Page
    {
        // Repository dummy
        private readonly DummyJuzRepository _repository;

        // Menyimpan daftar Juz
        private List<Juz> _juzList = new();


        public JuzPage()
        {
            InitializeComponent();

            _repository =
                new DummyJuzRepository();

            LoadJuz();
        }


        // =====================================================
        // LOAD DATA JUZ
        // =====================================================

        private void LoadJuz()
        {
            _juzList =
                _repository.GetAll();

            JuzList.ItemsSource =
                _juzList;
        }


        // =====================================================
        // SORTING
        // =====================================================

        private void CmbSort_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (_juzList == null ||
                _juzList.Count == 0)
            {
                return;
            }


            // ASCENDING

            if (CmbSort.SelectedIndex == 0)
            {
                JuzList.ItemsSource =
                    _juzList
                        .OrderBy(j => j.Number)
                        .ToList();
            }


            // DESCENDING

            else
            {
                JuzList.ItemsSource =
                    _juzList
                        .OrderByDescending(j => j.Number)
                        .ToList();
            }
        }


        // =====================================================
        // KLIK JUZ
        // =====================================================

        private void JuzList_ItemClick(
            object sender,
            ItemClickEventArgs e)
        {
            if (e.ClickedItem is Juz selectedJuz)
            {
                var parameter = new QuranReadingParameter
                {
                    Source = QuranReadingSource.Juz,
                    Number = selectedJuz.Number
                };

                Frame.Navigate(
                        typeof(QuranReadingPage),
                        parameter
                    );

                // Nanti navigasi ke halaman membaca:
                //
                // Frame.Navigate(
                //     typeof(JuzReadingPage),
                //     selectedJuz.Number
                // );
            }
        }
    }
}
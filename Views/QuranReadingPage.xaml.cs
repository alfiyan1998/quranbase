using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Quran_Kemenag_for_Windows.Data.Dummy;
using Quran_Kemenag_for_Windows.Models;
using System.Collections.Generic;
using System.Linq;

namespace Quran_Kemenag_for_Windows.Views
{
    public sealed partial class QuranReadingPage : Page
    {
        private readonly DummySurahRepository _surahRepository;
        private readonly DummyAyatRepository _ayatRepository;

        private List<Ayat> _currentAyats = new();

        private int _currentSurahId = 1;

        private int _arabicFontSize = 34;

        private bool _isSyncingDisplayMode;
        private bool _isSettingsOpen = false;


        public QuranReadingPage()
        {
            InitializeComponent();

            _surahRepository =
                new DummySurahRepository();

            _ayatRepository =
               new DummyAyatRepository();

            LoadSurahList();

            UpdateDisplayMode();
        }

        // =====================================================
        // SETTINGS SIDEBAR
        // =====================================================

        private void BtnSettings_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_isSettingsOpen)
            {
                CloseSettingsSidebar();
            }
            else
            {
                OpenSettingsSidebar();
            }
        }


        private void OpenSettingsSidebar()
        {
            SettingsSidebar.Visibility =
                Visibility.Visible;

            SettingsColumn.Width =
                new GridLength(340);

            _isSettingsOpen =
                true;
        }


        private void CloseSettingsSidebar()
        {
            SettingsColumn.Width =
                new GridLength(0);

            SettingsSidebar.Visibility =
                Visibility.Collapsed;

            _isSettingsOpen =
                false;
        }


        private void CloseSettings_Click(
            object sender,
            RoutedEventArgs e)
        {
            CloseSettingsSidebar();
        }


        // =====================================================
        // MENERIMA NAVIGASI
        // =====================================================

        protected override void OnNavigatedTo(
            NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is not QuranReadingParameter parameter)
            {
                return;
            }


            if (parameter.Source ==
                QuranReadingSource.Surah)
            {
                SelectSurah(parameter.Number);
            }


            else if (parameter.Source ==
                     QuranReadingSource.Juz)
            {
                LoadJuz(parameter.Number);
            }
        }


        // =====================================================
        // LOAD DAFTAR SURAH
        // =====================================================

        private void LoadSurahList()
        {
            var surahs =
                _surahRepository.GetAll();

            CmbSurah.ItemsSource =
                surahs;

            CmbSurah.DisplayMemberPath =
                "NamaLatin";
        }


        // =====================================================
        // PILIH SURAH
        // =====================================================

        private void SelectSurah(int surahId)
        {
            var surah =
                _surahRepository.GetById(surahId);

            if (surah == null)
                return;

            _currentSurahId = surahId;

            CmbSurah.SelectedItem =
                CmbSurah.Items
                    .Cast<Surah>()
                    .FirstOrDefault(
                        s => s.SurahId == surahId
                    );

            LoadAyahNumbers(
                surah.JumlahAyat
            );

            LoadAyat(
                surahId,
                1,
                surah.JumlahAyat
            );
        }

        private void LoadAyat(
    int surahId,
    int dariAyat,
    int keAyat)
        {
            _currentAyats =
                _ayatRepository.GetByRange(
                    surahId,
                    dariAyat,
                    keAyat
                );

            AyatList.ItemsSource =
                _currentAyats;
        }


        // =====================================================
        // LOAD NOMOR AYAT
        // =====================================================

        private void LoadAyahNumbers(
            int ayahCount)
        {
            var ayahNumbers =
                Enumerable
                    .Range(1, ayahCount)
                    .ToList();


            CmbAyatFrom.ItemsSource =
                ayahNumbers;


            CmbAyatTo.ItemsSource =
                ayahNumbers;


            CmbAyatFrom.SelectedIndex =
                0;


            CmbAyatTo.SelectedIndex =
                ayahCount - 1;
        }


        // =====================================================
        // LOAD JUZ
        // =====================================================

        private void LoadJuz(int juzNumber)
        {
            /*
             * Untuk sementara dummy.
             *
             * Nanti repository Juz akan menentukan:
             *
             * Juz 1:
             * Al-Fatihah 1
             * sampai
             * Al-Baqarah 141
             *
             * Karena Juz dapat melewati beberapa surah,
             * mekanismenya berbeda dengan memilih satu Surah.
             */

            System.Diagnostics.Debug.WriteLine(
                $"Membuka Juz {juzNumber}"
            );
        }


        // =====================================================
        // DISPLAY MODE DARI TOOLBAR
        // =====================================================

        private void CmbDisplayMode_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (_isSyncingDisplayMode)
                return;

            _isSyncingDisplayMode = true;

            if (CmbDisplayModeSettings != null)
            {
                CmbDisplayModeSettings.SelectedIndex =
                    CmbDisplayMode.SelectedIndex;
            }

            _isSyncingDisplayMode = false;

            UpdateDisplayMode();
        }


        // =====================================================
        // DISPLAY MODE DARI SETTINGS
        // =====================================================

        private void CmbDisplayModeSettings_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (_isSyncingDisplayMode)
                return;

            _isSyncingDisplayMode = true;

            if (CmbDisplayMode != null)
            {
                CmbDisplayMode.SelectedIndex =
                    CmbDisplayModeSettings.SelectedIndex;
            }

            _isSyncingDisplayMode = false;

            UpdateDisplayMode();
        }


        // =====================================================
        // UPDATE KONDISI DISPLAY MODE
        // =====================================================

        private void UpdateDisplayMode()
        {
            if (CmbDisplayMode == null ||
         ChkTranslation == null ||
         ChkTransliteration == null)
            {
                return;
            }

            bool isPerAyat =
                CmbDisplayMode.SelectedIndex == 0;

            ChkTranslation.IsEnabled =
                isPerAyat;

            ChkTransliteration.IsEnabled =
                isPerAyat;
        }


        // =====================================================
        // KURANGI FONT
        // =====================================================

        private void DecreaseFont_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_arabicFontSize <= 18)
                return;


            _arabicFontSize -= 2;


            ApplyArabicFontSize();
        }


        // =====================================================
        // TAMBAH FONT
        // =====================================================

        private void IncreaseFont_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_arabicFontSize >= 72)
                return;


            _arabicFontSize += 2;


            ApplyArabicFontSize();
        }


        // =====================================================
        // APPLY FONT SIZE
        // =====================================================

        private void ApplyArabicFontSize()
        {
            // Update angka pada pengaturan
            TxtArabicFontSize.Text =
                _arabicFontSize.ToString();

            // Update ukuran font semua ayat
            foreach (var ayat in _currentAyats)
            {
                ayat.UkuranFontArab =
                    _arabicFontSize;
            }

            // Refresh ListView
            AyatList.ItemsSource = null;
            AyatList.ItemsSource = _currentAyats;
        }


    }
}
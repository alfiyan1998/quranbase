using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Quran_Kemenag_For_Windows;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using Windows.UI;
using WinRT.Interop;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Quran_Kemenag_for_Windows
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public ObservableCollection<AyatModel> ListAyat { get; set; }
        private DatabaseService _dbService;
        private AppWindow? _appWindow;
        public MainWindow()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            ListAyat = [];
            ExtendsContentIntoTitleBar = true;

            SetTitleBar(AppTitleBar);
            _appWindow = GetAppWindow();

            if (_appWindow != null)
            {
                // Make system titlebar area extend into our content (we already did ExtendsContentIntoTitleBar)
                _appWindow.TitleBar.ExtendsContentIntoTitleBar = true;

                // Set button/background colors. Use FromArgb(a,r,g,b)
                _appWindow.TitleBar.ButtonBackgroundColor = Color.FromArgb(255, 173, 216, 230); // LightBlue background for buttons
                _appWindow.TitleBar.ButtonForegroundColor = Colors.Black;
                _appWindow.TitleBar.ButtonHoverBackgroundColor = Color.FromArgb(255, 153, 204, 229);
                _appWindow.TitleBar.ButtonHoverForegroundColor = Colors.Black;
                _appWindow.TitleBar.ButtonPressedBackgroundColor = Color.FromArgb(255, 128, 179, 204);
                _appWindow.TitleBar.ButtonPressedForegroundColor = Colors.Black;

                // Make caption buttons transparent so our AppTitleBar background shows through if desired
                _appWindow.TitleBar.ButtonInactiveBackgroundColor = Color.FromArgb(255, 173, 216, 230);
            }

            LoadSurahList();
        }

        private void LoadSurahList()
        {
            var surahList = _dbService.GetSurahs(); // returns List<Surah>
            NavView.MenuItems.Clear();

            foreach (var s in surahList)
            {
                var item = new NavigationViewItem
                {
                    Content = s.NamaArab,
                    Tag = s.SurahId
                };
                NavView.MenuItems.Add(item);
            }

            // pilih surah pertama jika ada
            if (NavView.MenuItems.Count > 0)
            {
                var first = NavView.MenuItems[0] as NavigationViewItem;
                NavView.SelectedItem = first;
                if (first?.Tag is int id) LoadAyatForSurah(id);
            }
        }

        private void NavView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            if (args.IsSettingsInvoked) return;

            var container = args.InvokedItemContainer as NavigationViewItem;
            if (container?.Tag is int surahId)
            {
                LoadAyatForSurah(surahId);
            }
        }

        private AppWindow GetAppWindow()
        {
            var hwnd = WindowNative.GetWindowHandle(this);
            var id = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hwnd);
            return AppWindow.GetFromWindowId(id);
        }

        private void LoadAyatForSurah(int surahId)
        {
            var max = _dbService.GetJumlahAyatBySurah(surahId);
            var data = _dbService.GetAyat(surahId, 1, max); // Ganti 1 dengan ID Surah yang diinginkan
            ListAyat.Clear();
            foreach (var item in data)
            {
                // Ensure 'item' is of type AyatModel, not char or string
                ListAyat.Add(item);
            }

            // update title to follow clicked surah
            var surah = _dbService.GetSurahs().FirstOrDefault(s => s.SurahId == surahId);
            if (surah != null)
            {
                SurahTitle.Text = $"{surah.NamaLatin} - ({surah.NamaArab})";
                JumlahAyat.Text = $"{surah.Kategori}, {surah.JumlahAyat} ayat";
            }
            else
            {
                SurahTitle.Text = $"Surah {surahId}";
            }

            // optional: ensure the clicked item is selected in NavView
            var navItem = NavView.MenuItems.OfType<NavigationViewItem>().FirstOrDefault(i => i.Tag is int id && id == surahId);
            if (navItem != null) NavView.SelectedItem = navItem;
        }
    }
}

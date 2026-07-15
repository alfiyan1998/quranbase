using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Quran_Kemenag_for_Windows;
using Quran_Kemenag_for_Windows.Views;
using System;
using Windows.UI;
using WinRT.Interop;

namespace Quran_Kemenag_for_Windows
{
    public sealed partial class MainWindow : Window
    {
        private AppWindow? _appWindow;

        public MainWindow()
        {
            InitializeComponent();
            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);
            _appWindow = GetAppWindow();

            if (_appWindow != null)
            {
                _appWindow.TitleBar.ExtendsContentIntoTitleBar = true;
                _appWindow.TitleBar.ButtonBackgroundColor = Color.FromArgb(255, 255, 255, 255);
                _appWindow.TitleBar.ButtonForegroundColor = Colors.Black;
                _appWindow.TitleBar.ButtonHoverBackgroundColor = Color.FromArgb(255, 230, 230, 230);
                _appWindow.TitleBar.ButtonHoverForegroundColor = Colors.Black;
                _appWindow.TitleBar.ButtonPressedBackgroundColor = Color.FromArgb(255, 210, 210, 210);
                _appWindow.TitleBar.ButtonPressedForegroundColor = Colors.Black;
                _appWindow.TitleBar.ButtonInactiveBackgroundColor = Color.FromArgb(255, 255, 255, 255);
                
            }

            // Halaman default saat aplikasi dibuka
            NavView.SelectedItem = NavView.MenuItems[0];
            ContentFrame.Navigate(typeof(DashboardPage));

            // Apply visual selection to menu items
            UpdateNavSelection("Dashboard");
        }

        private void ToggleSidebarButton_Click(object sender, RoutedEventArgs e)
        {
            NavView.PaneDisplayMode = NavView.PaneDisplayMode == NavigationViewPaneDisplayMode.LeftCompact
                ? NavigationViewPaneDisplayMode.Left
                : NavigationViewPaneDisplayMode.LeftCompact;
        }

        private void NavView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            var container = args.InvokedItemContainer as NavigationViewItem;
            if (container?.Tag is not string tag) return;

            switch (tag)
            {
                case "Dashboard":
                    ContentFrame.Navigate(typeof(DashboardPage));
                    break;
                case "SurahReading":
                    ContentFrame.Navigate(typeof(SurahReadingPage));
                    break;
                case "JuzReading":
                    ContentFrame.Navigate(typeof(JuzReadingPage));
                    break;
                case "Settings":
                    ContentFrame.Navigate(typeof(SettingsPage));
                    break;
                case "About":
                    ContentFrame.Navigate(typeof(AboutPage));
                    break;
            }

            // Update visual selection for menu
            UpdateNavSelection(tag);
        }

        // Sets simple selected/unselected brushes on NavigationViewItems
        private void UpdateNavSelection(string selectedTag)
        {
            // light green background for selected, dark green text
            var selectedBg = new SolidColorBrush(Color.FromArgb(255, 229, 247, 241));
            var selectedFg = new SolidColorBrush(Color.FromArgb(255, 0, 117, 94));

            var normalBg = new SolidColorBrush(Colors.Transparent);
            var normalFg = new SolidColorBrush(Colors.Black);

            foreach (var item in NavView.MenuItems)
            {
                if (item is NavigationViewItem nvi)
                {
                    if (nvi.Tag is string t && t == selectedTag)
                    {
                        nvi.Background = selectedBg;
                        nvi.Foreground = selectedFg;
                    }
                    else
                    {
                        nvi.Background = normalBg;
                        nvi.Foreground = normalFg;
                    }
                }
            }
        }

        private AppWindow GetAppWindow()
        {
            var hwnd = WindowNative.GetWindowHandle(this);
            var id = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hwnd);
            return AppWindow.GetFromWindowId(id);
        }
    }
}
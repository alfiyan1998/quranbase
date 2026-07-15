using Microsoft.UI.Xaml.Controls;
using Quran_Kemenag_for_Windows.Data.Dummy;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Quran_Kemenag_for_Windows.Views;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class SurahReadingPage : Page
{
    private readonly DummySurahRepository _repository;
    public SurahReadingPage()
    {
        InitializeComponent();



    }
}

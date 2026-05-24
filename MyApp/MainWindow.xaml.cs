using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MyApp;
/// <summary>
/// An empty window that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void MyButton_Click(object sender, RoutedEventArgs e)
    {
        SetText(null);

        var p = MyCon.NavigationRequest?.Parameters;

        if (p is null)
        {
            SetText("Parameters is null");
            return;
        }

        if (p.TryGetValue("UserId", out var rawValue))
        {
            SetText($"{rawValue?.GetType().FullName ?? "<null>"} : {rawValue}");
            return;
        }

        SetText("UserId is not found");
    }

    private void SetText(string? value)
    {
        MyText.Text = value;
    }
}

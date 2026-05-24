using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MyLibrary.Navigation;

namespace MyApp;

public sealed partial class MyControl : Control
{
    public MyControl()
    {
        DefaultStyleKey = typeof(MyControl);
    }

    public NavigationRequest? NavigationRequest
    {
        get { return (NavigationRequest?)GetValue(NavigationRequestProperty); }
        set { SetValue(NavigationRequestProperty, value); }
    }

    public static readonly DependencyProperty NavigationRequestProperty =
        DependencyProperty.Register(
            nameof(NavigationRequest),
            typeof(NavigationRequest),
            typeof(MyControl),
            new PropertyMetadata(null));
}

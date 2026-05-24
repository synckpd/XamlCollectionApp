namespace MyLibrary.Navigation;

public sealed class NavigationRequest
{
    public string Route { get; set; } = string.Empty;

    public INavigationParameters? Parameters { get; set; }
}

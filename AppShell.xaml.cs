using HS.Services;

namespace HS;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
    }

    protected override async void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        var sp = Handler?.MauiContext?.Services;
        if (sp != null && sp.GetService<IAuthService>() is { IsLoggedIn: true })
            await GoToAsync("//MainTabs");
    }
}

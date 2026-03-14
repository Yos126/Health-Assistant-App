namespace HS.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        if (BindingContext == null && Handler?.MauiContext?.Services is { } sp)
            BindingContext = sp.GetRequiredService<ViewModels.LoginViewModel>();
    }

    private async void OnCreateAccountTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("//Register");
}

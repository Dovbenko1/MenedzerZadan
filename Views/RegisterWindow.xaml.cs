using System.Windows;
using MenedzerZadan.Services;

namespace MenedzerZadan.Views;

public partial class RegisterWindow : Window
{
    private readonly UserService _userService;

    public string RegisteredLogin { get; private set; } = "";

    public RegisterWindow(UserService userService)
    {
        InitializeComponent();
        _userService = userService;
    }

    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginTextBox.Text.Trim();
        string password = PasswordInput.Password;
        string confirmPassword = ConfirmPasswordInput.Password;

        if (password != confirmPassword)
        {
            ShowError("Podane hasła nie są takie same.");
            ConfirmPasswordInput.Clear();
            ConfirmPasswordInput.Focus();
            return;
        }

        string error;
        try
        {
            error = _userService.Register(login, password);
        }
        catch (Exception ex)
        {
            ShowError("Nie udało się zapisać konta na dysku: " + ex.Message);
            return;
        }

        if (error != "")
        {
            ShowError(error);
            return;
        }

        RegisteredLogin = login;
        DialogResult = true;
    }

    private void ShowError(string message)
    {
        ErrorTextBlock.Text = message;
        ErrorTextBlock.Visibility = Visibility.Visible;
    }
}

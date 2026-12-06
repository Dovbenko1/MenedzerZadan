using System.Windows;
using System.Windows.Media;
using MenedzerZadan.Models;
using MenedzerZadan.Services;

namespace MenedzerZadan.Views;

public partial class LoginWindow : Window
{
    private readonly UserService _userService = new UserService();

    public LoginWindow()
    {
        InitializeComponent();

        try
        {
            _userService.LoadUsers();
        }
        catch (Exception)
        {
            MessageBox.Show(
                "Nie udało się wczytać pliku z kontami użytkowników (users.json).\n" +
                "Jeśli plik był uszkodzony, jego kopię zapisano jako users.json.uszkodzony.",
                "Problem z plikiem", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginTextBox.Text.Trim();
        string password = PasswordInput.Password;

        if (login == "" || password == "")
        {
            ShowMessage("Podaj login i hasło.", true);
            return;
        }

        User? user = _userService.Login(login, password);
        if (user == null)
        {
            ShowMessage("Nieprawidłowy login lub hasło.", true);
            PasswordInput.Clear();
            PasswordInput.Focus();
            return;
        }

        MainWindow mainWindow = new MainWindow(user);
        mainWindow.Show();
        Close();
    }

    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        RegisterWindow registerWindow = new RegisterWindow(_userService);
        registerWindow.Owner = this;

        if (registerWindow.ShowDialog() == true)
        {
            LoginTextBox.Text = registerWindow.RegisteredLogin;
            PasswordInput.Clear();
            PasswordInput.Focus();
            ShowMessage("Konto zostało utworzone. Możesz się zalogować.", false);
        }
    }

    private void ShowMessage(string text, bool isError)
    {
        MessageTextBlock.Text = text;

        if (isError)
            MessageTextBlock.Foreground = Brushes.Firebrick;
        else
            MessageTextBlock.Foreground = Brushes.SeaGreen;

        MessageTextBlock.Visibility = Visibility.Visible;
    }
}

using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using MenedzerZadan.Models;

namespace MenedzerZadan.Services;

public class UserService
{
    private const int MinLoginLength = 3;
    private const int MaxLoginLength = 20;
    private const int MinPasswordLength = 6;

    private readonly string _dataFolder;
    private readonly string _filePath;

    private List<User> _users = new List<User>();

    private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public UserService()
    {
        _dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");
        _filePath = Path.Combine(_dataFolder, "users.json");
    }

    public void LoadUsers()
    {
        if (!File.Exists(_filePath))
            return;

        string json = File.ReadAllText(_filePath);

        try
        {
            List<User>? loadedUsers = JsonSerializer.Deserialize<List<User>>(json);
            if (loadedUsers != null)
                _users = loadedUsers;
        }
        catch (JsonException)
        {
            File.Copy(_filePath, _filePath + ".uszkodzony", true);
            throw;
        }
    }

    public string Register(string login, string password)
    {
        string loginError = ValidateLogin(login);
        if (loginError != "")
            return loginError;

        if (password.Length < MinPasswordLength)
            return "Hasło musi mieć co najmniej " + MinPasswordLength + " znaków.";

        if (FindUser(login) != null)
            return "Użytkownik o takim loginie już istnieje.";

        User newUser = new User();
        newUser.Login = login;
        newUser.PasswordHash = PasswordHasher.Hash(password);
        _users.Add(newUser);

        try
        {
            SaveUsers();
        }
        catch
        {
            _users.Remove(newUser);
            throw;
        }

        return "";
    }

    public User? Login(string login, string password)
    {
        User? user = FindUser(login);
        if (user == null)
            return null;

        if (user.PasswordHash != PasswordHasher.Hash(password))
            return null;

        return user;
    }

    private string ValidateLogin(string login)
    {
        if (login.Length < MinLoginLength || login.Length > MaxLoginLength)
            return "Login musi mieć od " + MinLoginLength + " do " + MaxLoginLength + " znaków.";

        foreach (char character in login)
        {
            if (!char.IsLetterOrDigit(character) && character != '_')
                return "Login może zawierać tylko litery, cyfry i znak podkreślenia (_).";
        }

        return "";
    }

    private User? FindUser(string login)
    {
        foreach (User user in _users)
        {
            if (user.Login.ToLower() == login.ToLower())
                return user;
        }
        return null;
    }

    private void SaveUsers()
    {
        Directory.CreateDirectory(_dataFolder);
        string json = JsonSerializer.Serialize(_users, _jsonOptions);
        File.WriteAllText(_filePath, json);
    }
}

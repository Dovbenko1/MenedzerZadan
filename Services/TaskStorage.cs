using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using MenedzerZadan.Models;

namespace MenedzerZadan.Services;

public class TaskStorage
{
    private readonly string _dataFolder;

    private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public TaskStorage()
    {
        _dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");
    }

    public List<TaskItem> Load(string login)
    {
        string filePath = GetFilePath(login);
        if (!File.Exists(filePath))
            return new List<TaskItem>();

        string json = File.ReadAllText(filePath);

        try
        {
            List<TaskItem>? tasks = JsonSerializer.Deserialize<List<TaskItem>>(json);
            if (tasks == null)
                return new List<TaskItem>();
            return tasks;
        }
        catch (JsonException)
        {
            File.Copy(filePath, filePath + ".uszkodzony", true);
            throw;
        }
    }

    public void Save(string login, List<TaskItem> tasks)
    {
        Directory.CreateDirectory(_dataFolder);
        string json = JsonSerializer.Serialize(tasks, _jsonOptions);
        File.WriteAllText(GetFilePath(login), json);
    }

    private string GetFilePath(string login)
    {
        return Path.Combine(_dataFolder, "tasks_" + login.ToLower() + ".json");
    }
}

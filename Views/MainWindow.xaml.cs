using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using MenedzerZadan.Models;
using MenedzerZadan.Services;

namespace MenedzerZadan.Views;

public partial class MainWindow : Window
{
    private readonly User _currentUser;
    private readonly TaskStorage _storage = new TaskStorage();

    private List<TaskItem> _tasks = new List<TaskItem>();

    public MainWindow(User user)
    {
        InitializeComponent();
        _currentUser = user;

        Title = "Menedżer zadań – " + user.Login;
        WelcomeTextBlock.Text = "Witaj, " + user.Login + "!";
        TodayTextBlock.Text = "Dziś jest " + DateTime.Today.ToString("dddd, d MMMM yyyy");

        LoadTasks();

        FilterComboBox.SelectedIndex = (int)TaskFilter.Wszystkie;
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        TaskWindow taskWindow = new TaskWindow(null);
        taskWindow.Owner = this;

        if (taskWindow.ShowDialog() == true && taskWindow.Result != null)
        {
            _tasks.Add(taskWindow.Result);
            SaveTasks();
            RefreshView(taskWindow.Result);
        }
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        EditSelectedTask();
    }

    private void TaskRow_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        EditSelectedTask();
    }

    private void ToggleDoneButton_Click(object sender, RoutedEventArgs e)
    {
        TaskItem? task = GetSelectedTask();
        if (task == null)
            return;

        task.IsDone = !task.IsDone;
        SaveTasks();
        RefreshView(task);
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        TaskItem? task = GetSelectedTask();
        if (task == null)
            return;

        MessageBoxResult answer = MessageBox.Show(
            "Czy na pewno usunąć zadanie „" + task.Title + "”?\nTej operacji nie można cofnąć.",
            "Potwierdź usunięcie",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (answer != MessageBoxResult.Yes)
            return;

        _tasks.Remove(task);
        SaveTasks();
        RefreshView(null);
    }

    private void TasksDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        UpdateButtons();
    }

    private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        RefreshView(null);
    }

    private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        RefreshView(null);
    }

    private void ExportButton_Click(object sender, RoutedEventArgs e)
    {
        List<TaskItem> visibleTasks = GetVisibleTasks();
        if (visibleTasks.Count == 0)
        {
            MessageBox.Show("Brak zadań do wyeksportowania (sprawdź filtr i wyszukiwanie).",
                "Eksport", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        SaveFileDialog dialog = new SaveFileDialog();
        dialog.Title = "Zapisz listę zadań";
        dialog.Filter = "Plik tekstowy (*.txt)|*.txt";
        dialog.FileName = "zadania_" + _currentUser.Login + ".txt";

        if (dialog.ShowDialog() != true)
            return;

        try
        {
            File.WriteAllText(dialog.FileName, BuildExportText(visibleTasks));
            MessageBox.Show("Liczba zapisanych zadań: " + visibleTasks.Count + "\nPlik: " + dialog.FileName,
                "Eksport zakończony", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Nie udało się zapisać pliku:\n" + ex.Message,
                "Błąd zapisu", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        LoginWindow loginWindow = new LoginWindow();
        loginWindow.Show();
        Close();
    }

    private void EditSelectedTask()
    {
        TaskItem? task = GetSelectedTask();
        if (task == null)
            return;

        TaskWindow taskWindow = new TaskWindow(task);
        taskWindow.Owner = this;

        if (taskWindow.ShowDialog() == true)
        {
            SaveTasks();
            RefreshView(task);
        }
    }

    private TaskItem? GetSelectedTask()
    {
        TaskItem? task = TasksDataGrid.SelectedItem as TaskItem;

        if (task == null)
        {
            MessageBox.Show("Najpierw zaznacz zadanie na liście.",
                "Brak zaznaczenia", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        return task;
    }

    private void LoadTasks()
    {
        try
        {
            _tasks = _storage.Load(_currentUser.Login);
        }
        catch (Exception)
        {
            _tasks = new List<TaskItem>();
            MessageBox.Show(
                "Nie udało się wczytać zadań z pliku.\n" +
                "Jeśli plik był uszkodzony, jego kopię zapisano z końcówką .uszkodzony.\n" +
                "Program rozpocznie pracę z pustą listą.",
                "Problem z plikiem zadań", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void SaveTasks()
    {
        try
        {
            _storage.Save(_currentUser.Login, _tasks);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Nie udało się zapisać zadań na dysku:\n" + ex.Message,
                "Błąd zapisu", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private List<TaskItem> GetVisibleTasks()
    {
        TaskFilter filter = (TaskFilter)FilterComboBox.SelectedIndex;
        string searchText = SearchTextBox.Text.Trim().ToLower();

        List<TaskItem> result = new List<TaskItem>();
        foreach (TaskItem task in _tasks)
        {
            bool matchesFilter = MatchesFilter(task, filter);
            bool matchesSearch = searchText == "" || task.Title.ToLower().Contains(searchText);

            if (matchesFilter && matchesSearch)
                result.Add(task);
        }

        return result.OrderBy(task => task.IsDone).ThenBy(task => task.DueDate).ToList();
    }

    private bool MatchesFilter(TaskItem task, TaskFilter filter)
    {
        switch (filter)
        {
            case TaskFilter.DoZrobienia:
                return !task.IsDone;
            case TaskFilter.Zalegle:
                return task.IsOverdue;
            case TaskFilter.Wykonane:
                return task.IsDone;
            default:
                return true;
        }
    }

    private void RefreshView(TaskItem? taskToSelect)
    {
        List<TaskItem> visibleTasks = GetVisibleTasks();
        TasksDataGrid.ItemsSource = visibleTasks;

        if (taskToSelect != null && visibleTasks.Contains(taskToSelect))
        {
            TasksDataGrid.SelectedItem = taskToSelect;
            TasksDataGrid.ScrollIntoView(taskToSelect);
        }

        if (visibleTasks.Count > 0)
        {
            EmptyListTextBlock.Visibility = Visibility.Collapsed;
        }
        else
        {
            if (_tasks.Count == 0)
                EmptyListTextBlock.Text = "Nie masz jeszcze żadnych zadań.\nKliknij „Dodaj zadanie”, aby utworzyć pierwsze.";
            else
                EmptyListTextBlock.Text = "Żadne zadanie nie pasuje do filtra lub wyszukiwania.";

            EmptyListTextBlock.Visibility = Visibility.Visible;
        }

        UpdateStatistics();
        UpdateButtons();
    }

    private void UpdateStatistics()
    {
        TaskStatistics stats = new TaskStatistics(_tasks);

        TotalTextBlock.Text = "Wszystkie: " + stats.Total;
        DoneTextBlock.Text = "Wykonane: " + stats.Done;
        TodoTextBlock.Text = "Do zrobienia: " + stats.Todo;
        OverdueTextBlock.Text = "Zaległe: " + stats.Overdue;
        HoursTextBlock.Text = "Pozostało pracy: " + Math.Round(stats.RemainingHours, 2) + " h";
        ProgressTextBlock.Text = "Postęp: " + Math.Round(stats.PercentDone) + "%";
        DoneProgressBar.Value = stats.PercentDone;
    }

    private void UpdateButtons()
    {
        TaskItem? selectedTask = TasksDataGrid.SelectedItem as TaskItem;
        bool hasSelection = selectedTask != null;

        EditButton.IsEnabled = hasSelection;
        DeleteButton.IsEnabled = hasSelection;
        ToggleDoneButton.IsEnabled = hasSelection;

        if (selectedTask != null && selectedTask.IsDone)
            ToggleDoneButton.Content = "Przywróć do zrobienia";
        else
            ToggleDoneButton.Content = "Oznacz jako wykonane";
    }

    private string BuildExportText(List<TaskItem> tasks)
    {
        StringBuilder text = new StringBuilder();
        text.AppendLine("Lista zadań użytkownika: " + _currentUser.Login);
        text.AppendLine("Data eksportu: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
        text.AppendLine("--------------------------------------------------");

        for (int i = 0; i < tasks.Count; i++)
        {
            TaskItem task = tasks[i];

            string checkbox = "[ ]";
            if (task.IsDone)
                checkbox = "[x]";

            text.AppendLine((i + 1) + ". " + checkbox + " " + task.Title);
            text.AppendLine("   Priorytet: " + task.PriorityText
                + " | Termin: " + task.DueDate.ToString("dd.MM.yyyy") + " (" + task.DaysLeftText + ")"
                + " | Status: " + task.StatusText);

            if (task.EstimatedHours > 0)
                text.AppendLine("   Szacowany czas: " + task.EstimatedHours + " h");

            if (task.Description != "")
                text.AppendLine("   Opis: " + task.Description);

            text.AppendLine();
        }

        TaskStatistics stats = new TaskStatistics(tasks);
        text.AppendLine("--------------------------------------------------");
        text.AppendLine("Razem: " + stats.Total + " | Wykonane: " + stats.Done
            + " | Zaległe: " + stats.Overdue + " | Postęp: " + Math.Round(stats.PercentDone) + "%");

        return text.ToString();
    }
}

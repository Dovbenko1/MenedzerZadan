using System.Windows;
using MenedzerZadan.Models;

namespace MenedzerZadan.Views;

public partial class TaskWindow : Window
{
    private const double MaxHours = 1000;

    private readonly TaskItem? _editedTask;

    public TaskItem? Result { get; private set; }

    public TaskWindow(TaskItem? taskToEdit)
    {
        InitializeComponent();
        _editedTask = taskToEdit;

        if (taskToEdit == null)
        {
            Title = "Nowe zadanie";
            HeaderTextBlock.Text = "Nowe zadanie";
            PriorityComboBox.SelectedIndex = (int)Priority.Sredni;
            DueDatePicker.SelectedDate = DateTime.Today.AddDays(7);
        }
        else
        {
            Title = "Edycja zadania";
            HeaderTextBlock.Text = "Edycja zadania";
            TitleTextBox.Text = taskToEdit.Title;
            DescriptionTextBox.Text = taskToEdit.Description;
            PriorityComboBox.SelectedIndex = (int)taskToEdit.Priority;
            DueDatePicker.SelectedDate = taskToEdit.DueDate;
            if (taskToEdit.EstimatedHours > 0)
                HoursTextBox.Text = taskToEdit.EstimatedHours.ToString();
            IsDoneCheckBox.IsChecked = taskToEdit.IsDone;
            IsDoneCheckBox.Visibility = Visibility.Visible;
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        string title = TitleTextBox.Text.Trim();
        if (title == "")
        {
            ShowError("Podaj tytuł zadania.");
            TitleTextBox.Focus();
            return;
        }

        if (DueDatePicker.SelectedDate == null)
        {
            ShowError("Wybierz poprawny termin z kalendarza.");
            DueDatePicker.Focus();
            return;
        }
        DateTime dueDate = DueDatePicker.SelectedDate.Value.Date;

        bool dateChanged = _editedTask == null || _editedTask.DueDate.Date != dueDate;
        if (dateChanged && dueDate < DateTime.Today)
        {
            ShowError("Termin nie może być w przeszłości.");
            DueDatePicker.Focus();
            return;
        }

        double hours = 0;
        string hoursText = HoursTextBox.Text.Trim().Replace('.', ',');
        if (hoursText != "")
        {
            bool isNumber = double.TryParse(hoursText, out hours);

            if (!isNumber || double.IsNaN(hours) || hours < 0 || hours > MaxHours)
            {
                ShowError("Szacowany czas musi być liczbą od 0 do " + MaxHours + " (np. 1,5). Pole można zostawić puste.");
                HoursTextBox.Focus();
                HoursTextBox.SelectAll();
                return;
            }
        }

        TaskItem task;
        if (_editedTask == null)
            task = new TaskItem();
        else
            task = _editedTask;

        task.Title = title;
        task.Description = DescriptionTextBox.Text.Trim();
        task.Priority = (Priority)PriorityComboBox.SelectedIndex;
        task.DueDate = dueDate;
        task.EstimatedHours = hours;
        if (_editedTask != null)
            task.IsDone = IsDoneCheckBox.IsChecked == true;

        Result = task;
        DialogResult = true;
    }

    private void ShowError(string message)
    {
        ErrorTextBlock.Text = message;
        ErrorTextBlock.Visibility = Visibility.Visible;
    }
}

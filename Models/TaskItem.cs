using System.Text.Json.Serialization;

namespace MenedzerZadan.Models;

public class TaskItem
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public Priority Priority { get; set; } = Priority.Sredni;
    public DateTime DueDate { get; set; } = DateTime.Today;
    public double EstimatedHours { get; set; }
    public bool IsDone { get; set; }

    [JsonIgnore]
    public int DaysLeft
    {
        get { return (DueDate.Date - DateTime.Today).Days; }
    }

    [JsonIgnore]
    public bool IsOverdue
    {
        get { return IsDone == false && DaysLeft < 0; }
    }

    [JsonIgnore]
    public string PriorityText
    {
        get
        {
            if (Priority == Priority.Wysoki) return "Wysoki";
            if (Priority == Priority.Sredni) return "Średni";
            return "Niski";
        }
    }

    [JsonIgnore]
    public string StatusText
    {
        get
        {
            if (IsDone) return "Wykonane";
            if (IsOverdue) return "Zaległe";
            return "Do zrobienia";
        }
    }

    [JsonIgnore]
    public string DaysLeftText
    {
        get
        {
            if (IsDone) return "—";

            int days = DaysLeft;
            if (days == 0) return "dziś";
            if (days == 1) return "jutro";
            if (days < 0) return DaysToText(-days) + " po terminie";
            return DaysToText(days);
        }
    }

    [JsonIgnore]
    public string EstimatedHoursText
    {
        get
        {
            if (EstimatedHours == 0) return "—";
            return EstimatedHours.ToString();
        }
    }

    private string DaysToText(int days)
    {
        if (days == 1) return "1 dzień";
        return days + " dni";
    }
}

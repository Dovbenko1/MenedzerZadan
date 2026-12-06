using MenedzerZadan.Models;

namespace MenedzerZadan.Services;

public class TaskStatistics
{
    public int Total { get; }
    public int Done { get; }
    public int Todo { get; }
    public int Overdue { get; }

    public double RemainingHours { get; }

    public double PercentDone { get; }

    public TaskStatistics(List<TaskItem> tasks)
    {
        Total = tasks.Count;

        for (int i = 0; i < tasks.Count; i++)
        {
            TaskItem task = tasks[i];

            if (task.IsDone)
            {
                Done++;
            }
            else
            {
                Todo++;
                RemainingHours += task.EstimatedHours;

                if (task.IsOverdue)
                    Overdue++;
            }
        }

        if (Total > 0)
            PercentDone = Done * 100.0 / Total;
        else
            PercentDone = 0;
    }
}

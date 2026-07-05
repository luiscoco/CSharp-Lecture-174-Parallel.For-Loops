namespace ParallelForDemoCore;

public static class ScoreCalculator
{
    public static int CalculateTaskScore(TaskItem task)
    {
        ValidateTask(task);

        var score = task.Priority * 100 + task.EstimatedHours * 17;

        for (var step = 0; step < 650; step++)
        {
            score = ((score * 31) + task.Id + step) % 100_000;
        }

        return task.IsCompleted ? score / 2 : score;
    }

    public static int CalculateComplexityScore(TaskItem task)
    {
        ValidateTask(task);

        var score = task.Priority * task.EstimatedHours;

        for (var step = 0; step < 500; step++)
        {
            score = ((score + task.Id + step) * 17) % 75_000;
        }

        return score;
    }

    public static int CalculateTinyScore(TaskItem task)
    {
        ValidateTask(task);
        return task.Priority + task.EstimatedHours;
    }

    public static async Task<string> LoadTaskDetailsAsync(TaskItem task)
    {
        ValidateTask(task);
        await Task.Delay(25);
        return $"Loaded details for {task.Title}";
    }

    public static void ValidateTask(TaskItem task)
    {
        if (string.IsNullOrWhiteSpace(task.Title))
        {
            throw new InvalidOperationException($"Task {task.Id} has no title.");
        }

        if (task.Priority < 1)
        {
            throw new InvalidOperationException($"Task {task.Id} has an invalid priority.");
        }

        if (task.EstimatedHours < 0)
        {
            throw new InvalidOperationException($"Task {task.Id} has invalid estimated hours.");
        }
    }
}

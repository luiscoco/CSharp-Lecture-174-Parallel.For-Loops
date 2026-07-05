namespace ParallelForDemoCore;

public static class DemoData
{
    public static TaskItem[] CreateTasks(int count, int invalidEvery = 0)
    {
        var tasks = new TaskItem[count];

        for (var i = 0; i < count; i++)
        {
            var isInvalid = invalidEvery > 0 && i > 0 && i % invalidEvery == 0;

            tasks[i] = new TaskItem
            {
                Id = i,
                Title = isInvalid ? "" : $"Task #{i:000000}",
                Priority = isInvalid ? 0 : (i % 5) + 1,
                EstimatedHours = isInvalid ? -1 : (i % 13) + 1,
                IsCompleted = i % 3 == 0
            };
        }

        return tasks;
    }

    public static TaskItem[] CreateSearchTasks(int count, int firstCompletedIndex)
    {
        var tasks = new TaskItem[count];

        for (var i = 0; i < count; i++)
        {
            tasks[i] = new TaskItem
            {
                Id = i,
                Title = $"Search task {i}",
                Priority = (i % 5) + 1,
                EstimatedHours = (i % 7) + 1,
                IsCompleted = i == firstCompletedIndex
            };
        }

        return tasks;
    }
}

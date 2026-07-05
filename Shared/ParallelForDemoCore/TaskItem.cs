namespace ParallelForDemoCore;

public sealed class TaskItem
{
    public int Id { get; init; }
    public string Title { get; init; } = "";
    public int Priority { get; init; }
    public int EstimatedHours { get; init; }
    public bool IsCompleted { get; init; }
}

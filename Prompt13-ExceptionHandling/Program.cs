using ParallelForDemoCore;

var tasks = DemoData.CreateTasks(count: 100, invalidEvery: 17);

Console.WriteLine("Parallel.For exception handling");

// Throwing from inside Parallel.For can stop the whole batch and surface exceptions
// through the parallel loop call. AggregateException may appear in TPL scenarios.
try
{
    Parallel.For(0, tasks.Length, i =>
    {
        ScoreCalculator.CalculateTaskScore(tasks[i]);
    });
}
catch (AggregateException ex)
{
    Console.WriteLine($"Loop failed with AggregateException containing {ex.InnerExceptions.Count} error(s).");
}
catch (Exception ex)
{
    Console.WriteLine($"Loop failed with {ex.GetType().Name}: {ex.Message}");
}

Console.WriteLine();

// Batch processing often needs per-item error collection instead of failing the entire job.
var summary = ParallelForExamples.CollectPerItemExceptions(tasks);
Console.WriteLine($"Successful records: {summary.SuccessfulCount}");
Console.WriteLine($"Failed records: {summary.FailedCount}");
foreach (var failedItem in summary.FailedItems.OrderBy(static message => message))
{
    Console.WriteLine(failedItem);
}

// Error strategy depends on business requirements.

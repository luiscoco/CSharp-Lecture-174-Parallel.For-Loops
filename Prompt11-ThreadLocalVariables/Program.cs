using ParallelForDemoCore;

var tasks = DemoData.CreateTasks(75_000);

// Thread-local state avoids updating shared state on every iteration.
// Each worker keeps its own subtotal.
// localFinally merges subtotals safely after each worker finishes.
var summary = ParallelForExamples.CalculateWorkloadTotals(tasks);

Console.WriteLine("Thread-local variables in Parallel.For");
Console.WriteLine($"Sequential total: {summary.SequentialTotal:N0}");
Console.WriteLine($"Naive shared parallel total (unsafe): {summary.NaiveParallelTotal:N0}");
Console.WriteLine($"Safe thread-local parallel total: {summary.SafeParallelTotal:N0}");
Console.WriteLine($"Safe total matches sequential: {summary.SequentialTotal == summary.SafeParallelTotal}");

// The naive version updates a shared total from multiple threads and can lose updates.
// The thread-local version reduces contention and synchronizes only when merging local totals.
// This pattern is more advanced than simple Parallel.For with results[i].

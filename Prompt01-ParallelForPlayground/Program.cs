using ParallelForDemoCore;

// Parallel.For is useful for index-based data parallelism, where each iteration
// can work on a separate array or list index independently.
var tasks = DemoData.CreateTasks(80_000);
var result = ParallelForExamples.CompareSequentialAndParallel(tasks);

Console.WriteLine("Parallel.For Playground");
Console.WriteLine($"Total records processed: {result.Count:N0}");
Console.WriteLine($"Sequential elapsed time: {result.SequentialElapsedMilliseconds} ms");
Console.WriteLine($"Parallel elapsed time: {result.ParallelElapsedMilliseconds} ms");
Console.WriteLine($"Sequential total: {result.SequentialTotal:N0}");
Console.WriteLine($"Parallel total: {result.ParallelTotal:N0}");
Console.WriteLine($"Distinct parallel thread IDs: {string.Join(", ", result.ParallelThreadIds)}");

// Iterations may run in parallel and not in source order.
// The loop body should be independent: this example reads tasks[i] and writes results[i].
// Shared mutable state must be avoided or protected.
// Parallelism has overhead and is not always faster, especially for small workloads.

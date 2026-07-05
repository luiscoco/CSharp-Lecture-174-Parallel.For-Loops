using System.Diagnostics;
using ParallelForDemoCore;

var tasks = DemoData.CreateTasks(50_000);

// A normal for loop runs sequentially: index 0, then 1, then 2, until i < tasks.Length is false.
var sequentialWatch = Stopwatch.StartNew();
var sequentialScores = ParallelForExamples.CalculateScoresSequential(tasks);
sequentialWatch.Stop();

// Parallel.For can split iterations across worker threads.
// The fromInclusive value is included, and the toExclusive value is not included.
var parallelWatch = Stopwatch.StartNew();
var parallelScores = ParallelForExamples.CalculateScoresParallel(tasks);
parallelWatch.Stop();

var sequentialTotal = sequentialScores.Sum(static score => (long)score);
var parallelTotal = parallelScores.Sum(static score => (long)score);

Console.WriteLine("Normal for loop vs Parallel.For");
Console.WriteLine($"Records: {tasks.Length:N0}");
Console.WriteLine($"Sequential total: {sequentialTotal:N0}");
Console.WriteLine($"Parallel total: {parallelTotal:N0}");
Console.WriteLine($"Results match: {sequentialTotal == parallelTotal}");
Console.WriteLine($"Sequential elapsed: {sequentialWatch.ElapsedMilliseconds} ms");
Console.WriteLine($"Parallel elapsed: {parallelWatch.ElapsedMilliseconds} ms");

// Timing results vary by CPU, workload, and build configuration.
// Small workloads may be slower in parallel because Parallel.For has scheduling overhead.

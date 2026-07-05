using System.Collections.Concurrent;
using ParallelForDemoCore;

public static class ParallelForMistakes
{
    public static void Run()
    {
        var tasks = DemoData.CreateTasks(10_000);

        Console.WriteLine("Parallel.For mistakes and corrected versions");
        TinyWorkload(tasks);
        SafeResultStorage(tasks);
        SharedCounter();
        OutputOrder();
        AsyncIoChoice(tasks.Take(10).ToArray()).GetAwaiter().GetResult();
        Cancellation();
        Exceptions();
        MaxDegree(tasks);
        HiddenDependencies();
        VerifyCorrectness(tasks);
    }

    private static void TinyWorkload(TaskItem[] tasks)
    {
        // Mistake: using Parallel.For for tiny workloads before measuring.
        // Parallel overhead may dominate the useful work.
        var sequentialTotal = 0;
        for (var i = 0; i < 100; i++)
        {
            sequentialTotal += ScoreCalculator.CalculateTinyScore(tasks[i]);
        }

        // Corrected: keep tiny code sequential unless measurement proves otherwise.
        Console.WriteLine($"1. Tiny workload kept simple. Sample total: {sequentialTotal}");
    }

    private static void SafeResultStorage(TaskItem[] tasks)
    {
        // Mistake:
        //
        // var scores = new List<int>();
        // Parallel.For(0, tasks.Length, i => scores.Add(ScoreCalculator.CalculateTaskScore(tasks[i])));
        //
        // List<T>.Add mutates shared state and is unsafe from multiple iterations.

        // Corrected: preallocate and write to the unique index owned by each iteration.
        var scores = new int[tasks.Length];
        Parallel.For(0, tasks.Length, i =>
        {
            scores[i] = ScoreCalculator.CalculateTaskScore(tasks[i]);
        });

        Console.WriteLine($"2. Preallocated results count: {scores.Length:N0}");
    }

    private static void SharedCounter()
    {
        var expected = 20_000;

        // Mistake: counter++ is not atomic.
        var broken = ParallelForExamples.BrokenSharedCounter(expected);

        // Corrected: use Interlocked.Increment or avoid the shared counter.
        var fixedCount = ParallelForExamples.InterlockedCounter(expected);

        Console.WriteLine($"3. Broken counter: {broken:N0}; fixed counter: {fixedCount:N0}");
    }

    private static void OutputOrder()
    {
        // Mistake: assuming console output order is deterministic.
        var processed = ParallelForExamples.CollectParallelIndexes(0, 10);

        // Corrected: collect results and sort for presentation.
        var ordered = processed.OrderBy(static item => item.Index).Select(static item => item.Index);

        Console.WriteLine($"4. Ordered presentation: {string.Join(", ", ordered)}");
    }

    private static async Task AsyncIoChoice(TaskItem[] tasks)
    {
        // Mistake:
        //
        // Parallel.For(0, tasks.Length, async i => await ScoreCalculator.LoadTaskDetailsAsync(tasks[i]));
        //
        // Parallel.For is not the right tool for async I/O.

        // Corrected: use async/await and Task.WhenAll for I/O-style work.
        var details = await Task.WhenAll(tasks.Select(ScoreCalculator.LoadTaskDetailsAsync));

        Console.WriteLine($"5. Loaded details with Task.WhenAll: {details.Length}");
    }

    private static void Cancellation()
    {
        // Mistake: ignoring cancellation in a long-running batch.
        // Corrected: pass a CancellationToken through ParallelOptions.
        var summary = ParallelForExamples.RunCancelableLoop(2_000, 20, 1);

        Console.WriteLine($"6. Cancellation observed: {summary.WasCanceled}");
    }

    private static void Exceptions()
    {
        // Mistake: ignoring per-item failures and losing useful batch information.
        var tasks = DemoData.CreateTasks(100, invalidEvery: 20);

        // Corrected: collect per-item failures in a thread-safe collection.
        var summary = ParallelForExamples.CollectPerItemExceptions(tasks);

        Console.WriteLine($"7. Per-item failures captured: {summary.FailedCount}");
    }

    private static void MaxDegree(TaskItem[] tasks)
    {
        // Mistake: using too much parallelism without measurement.
        // Corrected: use ParallelOptions when a workload should be limited.
        var result = ParallelForExamples.RunWithMaxDegree(tasks, maxDegreeOfParallelism: 2);

        Console.WriteLine($"8. Max observed concurrency with limit 2: {result.MaxObservedConcurrency}");
    }

    private static void HiddenDependencies()
    {
        // Mistake:
        //
        // var runningTotals = new int[10];
        // Parallel.For(1, runningTotals.Length, i => runningTotals[i] = runningTotals[i - 1] + 1);
        //
        // This has a hidden dependency between indexes. Iteration i depends on i - 1.

        // Corrected: use a sequential loop when each index depends on the previous index.
        var runningTotals = new int[10];
        for (var i = 1; i < runningTotals.Length; i++)
        {
            runningTotals[i] = runningTotals[i - 1] + 1;
        }

        Console.WriteLine($"9. Sequential dependency result: {runningTotals[^1]}");
    }

    private static void VerifyCorrectness(TaskItem[] tasks)
    {
        // Mistake: making performance claims without verifying correctness.
        var sequential = ParallelForExamples.CalculateScoresSequential(tasks);
        var parallel = ParallelForExamples.CalculateScoresParallel(tasks);

        Console.WriteLine($"10. Correctness verified before timing claims: {sequential.SequenceEqual(parallel)}");
    }
}

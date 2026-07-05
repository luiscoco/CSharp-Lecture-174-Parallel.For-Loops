using System.Collections.Concurrent;
using ParallelForDemoCore;

public static class ParallelForCodeQualityReview
{
    public static void Run()
    {
        var tasks = DemoData.CreateTasks(25_000);

        Console.WriteLine("Prompt 19 - Parallel.For Code Quality Review");
        Console.WriteLine();

        ReviewIndexBasedDataParallelism(tasks);
        ReviewSafeResultStorage(tasks);
        ReviewSharedMutableState();
        ReviewOutputOrdering();
        ReviewCancellation();
        ReviewStopAndBreak();
        ReviewThreadLocalAggregation(tasks);
        ReviewExceptionHandling();
        ReviewCorrectnessBeforeTiming(tasks);
    }

    private static void ReviewIndexBasedDataParallelism(TaskItem[] tasks)
    {
        var results = new int[tasks.Length];

        // Correct: Parallel.For is index-based data parallelism.
        // The start value is fromInclusive, so 0 is included.
        // The end value is toExclusive, so tasks.Length is excluded.
        Parallel.For(0, tasks.Length, i =>
        {
            // Correct: each iteration is independent.
            results[i] = ScoreCalculator.CalculateTaskScore(tasks[i]);
        });

        Console.WriteLine($"1. Index-based data parallelism reviewed: {results.Length:N0} scores calculated.");
    }

    private static void ReviewSafeResultStorage(TaskItem[] tasks)
    {
        // Wrong:
        //
        // var unsafeResults = new List<int>();
        // Parallel.For(0, tasks.Length, i =>
        // {
        //     unsafeResults.Add(ScoreCalculator.CalculateTaskScore(tasks[i]));
        // });
        //
        // List<T>.Add changes shared internal state and is unsafe from multiple threads.

        // Correct: preallocate the result array and write by index.
        var safeResults = new int[tasks.Length];
        Parallel.For(0, tasks.Length, i =>
        {
            safeResults[i] = ScoreCalculator.CalculateTaskScore(tasks[i]);
        });

        Console.WriteLine($"2. Safe preallocated array reviewed: {safeResults.Length:N0} slots written.");
    }

    private static void ReviewSharedMutableState()
    {
        const int expectedCount = 50_000;

        // Wrong:
        //
        // var counter = 0;
        // Parallel.For(0, expectedCount, _ => counter++);
        //
        // counter++ is not atomic. It reads, increments, and writes as separate steps.

        // Correct: use Interlocked for a simple atomic counter.
        var interlockedCounter = 0;
        Parallel.For(0, expectedCount, _ =>
        {
            Interlocked.Increment(ref interlockedCounter);
        });

        // Also correct: avoid a shared counter by deriving the count from per-index data.
        var processedFlags = new int[expectedCount];
        Parallel.For(0, expectedCount, i =>
        {
            processedFlags[i] = 1;
        });

        Console.WriteLine($"3. Shared state reviewed: Interlocked={interlockedCounter:N0}, derived={processedFlags.Sum():N0}.");
    }

    private static void ReviewOutputOrdering()
    {
        var processedIndexes = new ConcurrentBag<int>();

        Parallel.For(0, 10, i =>
        {
            // Console output from parallel iterations is not a reliable logical order.
            processedIndexes.Add(i);
        });

        var orderedIndexes = processedIndexes.OrderBy(static i => i).ToArray();

        Console.WriteLine($"4. Output ordering reviewed: {string.Join(", ", orderedIndexes)}.");
    }

    private static void ReviewCancellation()
    {
        // Correct: cancellation flows through ParallelOptions.
        using var cts = new CancellationTokenSource();
        var options = new ParallelOptions { CancellationToken = cts.Token };
        var completed = 0;

        cts.CancelAfter(20);

        try
        {
            Parallel.For(0, 10_000, options, i =>
            {
                options.CancellationToken.ThrowIfCancellationRequested();
                Thread.Sleep(1);
                Interlocked.Increment(ref completed);
            });
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine($"5. Cancellation reviewed: completed {completed:N0} iterations before cancellation.");
            return;
        }

        Console.WriteLine($"5. Cancellation reviewed: loop completed before cancellation, completed {completed:N0}.");
    }

    private static void ReviewStopAndBreak()
    {
        // Correct: Stop requests that no more iterations start when further work is unnecessary.
        var stopResult = Parallel.For(0, 100, (i, loopState) =>
        {
            if (i == 10)
            {
                loopState.Stop();
            }
        });

        var tasks = DemoData.CreateSearchTasks(count: 100, firstCompletedIndex: 7);

        // Correct: Break is useful when the lowest matching index matters.
        var breakResult = Parallel.For(0, tasks.Length, (i, loopState) =>
        {
            if (tasks[i].IsCompleted)
            {
                loopState.Break();
            }
        });

        Console.WriteLine(
            "6. Stop/Break reviewed: " +
            $"Stop completed={stopResult.IsCompleted}, " +
            $"Break lowest={breakResult.LowestBreakIteration?.ToString() ?? "not set"}.");
    }

    private static void ReviewThreadLocalAggregation(TaskItem[] tasks)
    {
        var sequentialTotal = tasks.Sum(static task => (long)task.EstimatedHours);
        var parallelTotal = 0L;

        // Correct: each worker accumulates a local subtotal and merges once.
        Parallel.For<long>(
            0,
            tasks.Length,
            () => 0L,
            (i, _, localTotal) => localTotal + tasks[i].EstimatedHours,
            localTotal => Interlocked.Add(ref parallelTotal, localTotal));

        Console.WriteLine($"7. Thread-local aggregation reviewed: totals match={sequentialTotal == parallelTotal}.");
    }

    private static void ReviewExceptionHandling()
    {
        var tasks = DemoData.CreateTasks(count: 100, invalidEvery: 25);
        var failures = new ConcurrentBag<string>();
        var successes = 0;

        // Correct for batch processing: collect per-item errors instead of losing the whole batch.
        Parallel.For(0, tasks.Length, i =>
        {
            try
            {
                ScoreCalculator.CalculateTaskScore(tasks[i]);
                Interlocked.Increment(ref successes);
            }
            catch (Exception ex)
            {
                failures.Add($"Task {tasks[i].Id}: {ex.Message}");
            }
        });

        Console.WriteLine($"8. Exception handling reviewed: successes={successes}, failures={failures.Count}.");
    }

    private static void ReviewCorrectnessBeforeTiming(TaskItem[] tasks)
    {
        var sequentialScores = ParallelForExamples.CalculateScoresSequential(tasks);
        var parallelScores = ParallelForExamples.CalculateScoresParallel(tasks);

        // Correct: verify the result before discussing speed.
        var resultsMatch = sequentialScores.SequenceEqual(parallelScores);

        Console.WriteLine($"9. Correctness before timing reviewed: results match={resultsMatch}.");

        // Teaching note: one timing run is not enough. Debug builds, JIT warm-up,
        // machine load, and parallel overhead can all distort performance results.
    }
}

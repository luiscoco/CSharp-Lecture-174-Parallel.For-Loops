using System.Collections.Concurrent;
using System.Diagnostics;

namespace ParallelForDemoCore;

public static class ParallelForExamples
{
    public static ScoreRunResult CompareSequentialAndParallel(TaskItem[] tasks)
    {
        var sequentialResults = new int[tasks.Length];
        var parallelResults = new int[tasks.Length];
        var threadIds = new ConcurrentDictionary<int, byte>();

        var sequentialWatch = Stopwatch.StartNew();
        for (var i = 0; i < tasks.Length; i++)
        {
            sequentialResults[i] = ScoreCalculator.CalculateTaskScore(tasks[i]);
        }

        sequentialWatch.Stop();

        var parallelWatch = Stopwatch.StartNew();
        Parallel.For(0, tasks.Length, i =>
        {
            threadIds.TryAdd(Environment.CurrentManagedThreadId, 0);
            parallelResults[i] = ScoreCalculator.CalculateTaskScore(tasks[i]);
        });
        parallelWatch.Stop();

        return new ScoreRunResult(
            tasks.Length,
            sequentialWatch.ElapsedMilliseconds,
            parallelWatch.ElapsedMilliseconds,
            sequentialResults.Sum(static score => (long)score),
            parallelResults.Sum(static score => (long)score),
            threadIds.Keys.OrderBy(static id => id).ToArray());
    }

    public static int[] CalculateScoresSequential(TaskItem[] tasks)
    {
        var results = new int[tasks.Length];

        for (var i = 0; i < tasks.Length; i++)
        {
            results[i] = ScoreCalculator.CalculateComplexityScore(tasks[i]);
        }

        return results;
    }

    public static int[] CalculateScoresParallel(TaskItem[] tasks)
    {
        var results = new int[tasks.Length];

        Parallel.For(0, tasks.Length, i =>
        {
            results[i] = ScoreCalculator.CalculateComplexityScore(tasks[i]);
        });

        return results;
    }

    public static IReadOnlyCollection<ProcessedIndex> CollectParallelIndexes(int startInclusive, int endExclusive)
    {
        var indexes = new ConcurrentBag<ProcessedIndex>();

        Parallel.For(startInclusive, endExclusive, i =>
        {
            indexes.Add(new ProcessedIndex(i, Environment.CurrentManagedThreadId));
        });

        return indexes;
    }

    public static IReadOnlyCollection<StartFinishMessage> ProcessSectionsWithUnorderedOutput(int count)
    {
        var messages = new ConcurrentBag<StartFinishMessage>();

        Parallel.For(0, count, i =>
        {
            messages.Add(new StartFinishMessage(i, "start", Environment.CurrentManagedThreadId));

            var spinIterations = 20_000 + ((count - i) * 4_000);
            Thread.SpinWait(spinIterations);

            messages.Add(new StartFinishMessage(i, "finish", Environment.CurrentManagedThreadId));
        });

        return messages;
    }

    public static int[] FillPreallocatedResults(TaskItem[] tasks)
    {
        var results = new int[tasks.Length];

        Parallel.For(0, tasks.Length, i =>
        {
            results[i] = ScoreCalculator.CalculateTaskScore(tasks[i]);
        });

        return results;
    }

    public static int BrokenSharedCounter(int count)
    {
        var counter = 0;

        Parallel.For(0, count, _ =>
        {
            counter++;
        });

        return counter;
    }

    public static int InterlockedCounter(int count)
    {
        var counter = 0;

        Parallel.For(0, count, _ =>
        {
            Interlocked.Increment(ref counter);
        });

        return counter;
    }

    public static int LockedCounter(int count)
    {
        var counter = 0;
        var gate = new object();

        Parallel.For(0, count, _ =>
        {
            lock (gate)
            {
                counter++;
            }
        });

        return counter;
    }

    public static int AvoidSharedCounter(TaskItem[] tasks)
    {
        var results = new int[tasks.Length];

        Parallel.For(0, tasks.Length, i =>
        {
            results[i] = 1;
        });

        return results.Sum();
    }

    public static MaxDegreeResult RunWithMaxDegree(TaskItem[] tasks, int maxDegreeOfParallelism)
    {
        var options = new ParallelOptions { MaxDegreeOfParallelism = maxDegreeOfParallelism };
        var results = new int[tasks.Length];
        var activeWorkers = 0;
        var maxObservedConcurrency = 0;

        var watch = Stopwatch.StartNew();
        Parallel.For(0, tasks.Length, options, i =>
        {
            var nowActive = Interlocked.Increment(ref activeWorkers);
            UpdateMax(ref maxObservedConcurrency, nowActive);

            try
            {
                results[i] = ScoreCalculator.CalculateTaskScore(tasks[i]);
            }
            finally
            {
                Interlocked.Decrement(ref activeWorkers);
            }
        });
        watch.Stop();

        return new MaxDegreeResult(
            maxDegreeOfParallelism,
            maxObservedConcurrency,
            watch.ElapsedMilliseconds,
            results.Sum(static score => (long)score));
    }

    public static CancellationSummary RunCancelableLoop(int totalIterations, int cancelAfterMilliseconds, int iterationDelayMilliseconds)
    {
        using var cts = new CancellationTokenSource();
        var options = new ParallelOptions { CancellationToken = cts.Token };
        var completed = 0;
        var cancelTask = Task.Run(async () =>
        {
            await Task.Delay(cancelAfterMilliseconds);
            cts.Cancel();
        });

        try
        {
            Parallel.For(0, totalIterations, options, i =>
            {
                options.CancellationToken.ThrowIfCancellationRequested();
                Thread.Sleep(iterationDelayMilliseconds);
                Thread.SpinWait(10_000 + (i % 5_000));
                Interlocked.Increment(ref completed);
            });

            cancelTask.GetAwaiter().GetResult();
            return new CancellationSummary(false, completed, totalIterations);
        }
        catch (OperationCanceledException)
        {
            cancelTask.GetAwaiter().GetResult();
            return new CancellationSummary(true, completed, totalIterations);
        }
    }

    public static ParallelLoopResult RunStopDemo(int count, int stopAtIndex)
    {
        return Parallel.For(0, count, (i, loopState) =>
        {
            if (i == stopAtIndex)
            {
                loopState.Stop();
            }

            Thread.SpinWait(20_000);
        });
    }

    public static ParallelLoopResult RunBreakDemo(TaskItem[] tasks)
    {
        return Parallel.For(0, tasks.Length, (i, loopState) =>
        {
            if (tasks[i].IsCompleted)
            {
                loopState.Break();
            }

            Thread.SpinWait(15_000);
        });
    }

    public static ThreadLocalSummary CalculateWorkloadTotals(TaskItem[] tasks)
    {
        var sequentialTotal = 0L;
        for (var i = 0; i < tasks.Length; i++)
        {
            sequentialTotal += tasks[i].EstimatedHours;
        }

        var naiveParallelTotal = 0L;
        Parallel.For(0, tasks.Length, i =>
        {
            naiveParallelTotal += tasks[i].EstimatedHours;
        });

        var safeParallelTotal = 0L;
        Parallel.For<long>(
            0,
            tasks.Length,
            () => 0L,
            (i, _, localTotal) => localTotal + tasks[i].EstimatedHours,
            localTotal => Interlocked.Add(ref safeParallelTotal, localTotal));

        return new ThreadLocalSummary(sequentialTotal, naiveParallelTotal, safeParallelTotal);
    }

    public static ExceptionSummary CollectPerItemExceptions(TaskItem[] tasks)
    {
        var failedItems = new ConcurrentBag<string>();
        var successfulCount = 0;

        Parallel.For(0, tasks.Length, i =>
        {
            try
            {
                ScoreCalculator.CalculateTaskScore(tasks[i]);
                Interlocked.Increment(ref successfulCount);
            }
            catch (Exception ex)
            {
                failedItems.Add($"Task {tasks[i].Id}: {ex.Message}");
            }
        });

        return new ExceptionSummary(successfulCount, failedItems.Count, failedItems.ToArray());
    }

    public static ChunkingSummary CompareTinyLoopBodies(TaskItem[] tasks, int chunkSize)
    {
        var sequentialResults = new int[tasks.Length];
        var parallelResults = new int[tasks.Length];
        var chunkedResults = new int[tasks.Length];

        var sequentialWatch = Stopwatch.StartNew();
        for (var i = 0; i < tasks.Length; i++)
        {
            sequentialResults[i] = ScoreCalculator.CalculateTinyScore(tasks[i]);
        }

        sequentialWatch.Stop();

        var parallelWatch = Stopwatch.StartNew();
        Parallel.For(0, tasks.Length, i =>
        {
            parallelResults[i] = ScoreCalculator.CalculateTinyScore(tasks[i]);
        });
        parallelWatch.Stop();

        var chunkCount = (tasks.Length + chunkSize - 1) / chunkSize;
        var chunkedWatch = Stopwatch.StartNew();
        Parallel.For(0, chunkCount, chunkIndex =>
        {
            var start = chunkIndex * chunkSize;
            var end = Math.Min(start + chunkSize, tasks.Length);

            for (var i = start; i < end; i++)
            {
                chunkedResults[i] = ScoreCalculator.CalculateTinyScore(tasks[i]);
            }
        });
        chunkedWatch.Stop();

        return new ChunkingSummary(
            sequentialResults.Sum(static score => (long)score),
            parallelResults.Sum(static score => (long)score),
            chunkedResults.Sum(static score => (long)score),
            sequentialWatch.ElapsedMilliseconds,
            parallelWatch.ElapsedMilliseconds,
            chunkedWatch.ElapsedMilliseconds);
    }

    public static long AverageElapsedMilliseconds(Action action, int runs)
    {
        var elapsed = 0L;

        for (var run = 0; run < runs; run++)
        {
            var watch = Stopwatch.StartNew();
            action();
            watch.Stop();
            elapsed += watch.ElapsedMilliseconds;
        }

        return elapsed / runs;
    }

    public static bool CpuBoundWorkUsesSynchronousParallelForBody => true;

    private static void UpdateMax(ref int currentMax, int observedValue)
    {
        while (true)
        {
            var snapshot = Volatile.Read(ref currentMax);
            if (observedValue <= snapshot)
            {
                return;
            }

            if (Interlocked.CompareExchange(ref currentMax, observedValue, snapshot) == snapshot)
            {
                return;
            }
        }
    }
}

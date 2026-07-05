using System.Collections.Concurrent;

namespace ParallelForDemoCore;

public sealed record ScoreRunResult(
    int Count,
    long SequentialElapsedMilliseconds,
    long ParallelElapsedMilliseconds,
    long SequentialTotal,
    long ParallelTotal,
    int[] ParallelThreadIds);

public sealed record MaxDegreeResult(
    int MaxDegreeOfParallelism,
    int MaxObservedConcurrency,
    long ElapsedMilliseconds,
    long ResultTotal);

public sealed record CancellationSummary(
    bool WasCanceled,
    int CompletedIterations,
    int TotalIterations);

public sealed record ThreadLocalSummary(
    long SequentialTotal,
    long NaiveParallelTotal,
    long SafeParallelTotal);

public sealed record ExceptionSummary(
    int SuccessfulCount,
    int FailedCount,
    IReadOnlyCollection<string> FailedItems);

public sealed record ProcessedIndex(int Index, int ThreadId);

public sealed record StartFinishMessage(int Index, string Phase, int ThreadId);

public sealed record ChunkingSummary(
    long SequentialTotal,
    long ParallelTotal,
    long ChunkedTotal,
    long SequentialElapsedMilliseconds,
    long ParallelElapsedMilliseconds,
    long ChunkedElapsedMilliseconds);

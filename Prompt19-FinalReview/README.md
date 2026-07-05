# Prompt 19 - Final Review

## Concise Review

The examples explain `Parallel.For` as index-based data parallelism and consistently use `fromInclusive` and `toExclusive` boundaries. The safest beginner pattern is used throughout: input data is read by index and results are written to a preallocated array at the same index. Shared mutable state is either avoided or protected with `Interlocked`, `lock`, thread-safe collections, or thread-local aggregation.

The demos avoid relying on console output order, exact timing, exact thread IDs, or exact scheduling behavior. Performance claims are intentionally softened because results depend on CPU, workload size, build configuration, and current machine load.

## Corrected Code

This folder now includes a runnable review project:

```powershell
dotnet run --project .\Prompt19-FinalReview\Prompt19-FinalReview.csproj
```

The code is in `ParallelForCodeQualityReview.cs`. It includes commented wrong examples and corrected versions for safe result storage, shared counters, output ordering, cancellation, Stop/Break, thread-local aggregation, exception handling, and correctness-before-timing checks.

## Correctness Notes

- `Parallel.For(0, tasks.Length, i => ...)` includes `0` and excludes `tasks.Length`.
- Iterations must be independent. If index `i` depends on index `i - 1`, use a sequential loop or redesign the algorithm.
- Writing to `results[i]` is safe when each iteration owns a unique index.
- Writing to `List<T>.Add` from many iterations is unsafe unless protected by synchronization, and synchronization can remove much of the benefit.
- `counter++` is not atomic. Use `Interlocked.Increment`, `lock`, or avoid the shared counter.
- `MaxDegreeOfParallelism` is a limit, not a performance guarantee.
- Cancellation is cooperative through `ParallelOptions.CancellationToken`.
- `Stop` and `Break` are coordination requests. Already-running iterations may still complete.
- `LowestBreakIteration` is meaningful for `Break`, not `Stop`.
- Thread-local variables reduce contention by accumulating local subtotals and merging them safely.
- Per-item exception collection is usually better for batch jobs than losing the whole batch on one invalid record.

## Naming Improvements

- Use names like `CalculateTaskScore`, `CalculateComplexityScore`, `results`, `tasks`, and `maxObservedConcurrency`.
- Avoid vague names such as `data`, `items2`, `doWork`, or `parallelStuff`.
- Name demos by the teaching point: `SafeWrites`, `StopVsBreak`, `CarefulTiming`, and `ThreadLocalVariables`.

## Teaching Notes

- Start with the mental model: many independent indexes can be processed concurrently.
- Then teach boundaries: `fromInclusive` is included, `toExclusive` is excluded.
- Show safe result storage before showing shared-state bugs.
- Show race conditions with `counter++`, then fix them with `Interlocked` and `lock`.
- Treat timing demos as observations, not promises.
- Keep reminding students that parallel code should first be correct, then measured.

## Plain-English Explanation

`Parallel.For` is a .NET loop for synchronous CPU-bound work where many independent indexes can be processed at the same time. Instead of one thread handling index `0`, then `1`, then `2`, the runtime may split the range across worker threads. The loop starts at `fromInclusive` and stops before `toExclusive`, just like a normal `for` loop that uses `i < end`.

Use it when each iteration can run independently. Prefer writing each result to a preallocated array slot such as `results[i]`. Be careful with shared variables, console output order, exceptions, cancellation, and performance claims. Parallelism adds overhead, so it is not automatically faster.

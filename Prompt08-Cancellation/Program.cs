using ParallelForDemoCore;

// Parallel.For supports cancellation through ParallelOptions.
// Cancellation is cooperative: the loop body checks the token and exits by throwing OperationCanceledException.
var summary = ParallelForExamples.RunCancelableLoop(
    totalIterations: 10_000,
    cancelAfterMilliseconds: 50,
    iterationDelayMilliseconds: 2);

Console.WriteLine("Cancellation in Parallel.For");
Console.WriteLine($"Was canceled: {summary.WasCanceled}");
Console.WriteLine($"Completed iterations before cancellation: {summary.CompletedIterations:N0}");
Console.WriteLine($"Total planned iterations: {summary.TotalIterations:N0}");

// Cancellation does not forcibly kill threads.
// Partial results may exist after cancellation.
// Long-running batch jobs should support cancellation.

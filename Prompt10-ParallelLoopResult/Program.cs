using ParallelForDemoCore;

// Parallel.For returns ParallelLoopResult.
// IsCompleted tells whether all iterations completed.
var completedResult = Parallel.For(0, 10, _ => Thread.SpinWait(1_000));
PrintResult("Completed normally", completedResult);

// Stop and Break are coordination requests, not forced termination.
var stopResult = ParallelForExamples.RunStopDemo(count: 100, stopAtIndex: 10);
PrintResult("Stopped", stopResult);

// LowestBreakIteration is relevant when Break is used.
var tasks = DemoData.CreateSearchTasks(count: 100, firstCompletedIndex: 7);
var breakResult = ParallelForExamples.RunBreakDemo(tasks);
PrintResult("Broken", breakResult);

static void PrintResult(string label, ParallelLoopResult result)
{
    Console.WriteLine(label);
    Console.WriteLine($"  IsCompleted: {result.IsCompleted}");
    Console.WriteLine($"  LowestBreakIteration: {FormatLowestBreakIteration(result.LowestBreakIteration)}");
    Console.WriteLine();
}

static string FormatLowestBreakIteration(long? value) => value?.ToString() ?? "not set";

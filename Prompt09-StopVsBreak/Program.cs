using ParallelForDemoCore;

Console.WriteLine("ParallelLoopState.Stop");

// Stop requests that no more iterations start.
// Use Stop when any further work is unnecessary.
// Already-running iterations may still complete.
var stopResult = ParallelForExamples.RunStopDemo(count: 100, stopAtIndex: 12);
Console.WriteLine($"Stop IsCompleted: {stopResult.IsCompleted}");
Console.WriteLine($"Stop LowestBreakIteration: {FormatLowestBreakIteration(stopResult.LowestBreakIteration)}");

Console.WriteLine();
Console.WriteLine("ParallelLoopState.Break");

// Break requests stopping iterations after the current index.
// Use Break when the first item by index matters and lower indexes still matter.
var tasks = DemoData.CreateSearchTasks(count: 100, firstCompletedIndex: 7);
var breakResult = ParallelForExamples.RunBreakDemo(tasks);
Console.WriteLine($"Break IsCompleted: {breakResult.IsCompleted}");
Console.WriteLine($"Break LowestBreakIteration: {FormatLowestBreakIteration(breakResult.LowestBreakIteration)}");

// Neither Stop nor Break is a hard thread abort.
// Use these features carefully because parallel execution order is not sequential.

static string FormatLowestBreakIteration(long? value) => value?.ToString() ?? "not set";

using ParallelForDemoCore;

Console.WriteLine("Normal for loop from 0 to 10:");
for (var i = 0; i < 10; i++)
{
    Console.WriteLine($"Normal for processed index {i}");
}

Console.WriteLine();
Console.WriteLine("Equivalent Parallel.For(0, 10, ...):");

// Parallel.For uses fromInclusive and toExclusive.
// That is the same boundary idea as a normal for loop using i < end.
// Output order is not guaranteed, so do not assume console output reflects logical order.
var processedIndexes = ParallelForExamples.CollectParallelIndexes(0, 10);
foreach (var item in processedIndexes)
{
    Console.WriteLine($"Parallel.For processed index {item.Index} on thread {item.ThreadId}");
}

Console.WriteLine();
Console.WriteLine("Sorted final processed indexes:");
Console.WriteLine(string.Join(", ", processedIndexes.OrderBy(static item => item.Index).Select(static item => item.Index)));
Console.WriteLine("0 is included. 10 is excluded.");

// If order matters, collect results and order them after the loop.

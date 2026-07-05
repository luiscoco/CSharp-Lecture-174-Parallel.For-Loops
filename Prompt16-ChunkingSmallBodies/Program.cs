using ParallelForDemoCore;

var tasks = DemoData.CreateTasks(500_000);
var summary = ParallelForExamples.CompareTinyLoopBodies(tasks, chunkSize: 1_000);

Console.WriteLine("Chunking small loop bodies");
Console.WriteLine($"Sequential total: {summary.SequentialTotal:N0}, elapsed: {summary.SequentialElapsedMilliseconds} ms");
Console.WriteLine($"Parallel total: {summary.ParallelTotal:N0}, elapsed: {summary.ParallelElapsedMilliseconds} ms");
Console.WriteLine($"Chunked total: {summary.ChunkedTotal:N0}, elapsed: {summary.ChunkedElapsedMilliseconds} ms");
Console.WriteLine($"All totals match: {summary.SequentialTotal == summary.ParallelTotal && summary.SequentialTotal == summary.ChunkedTotal}");

// Very small loop bodies can make parallel overhead dominate.
// Chunking can reduce scheduling overhead by giving each parallel iteration a range of items.
// This is an advanced optimization.
// Only optimize after measuring.
// Readable sequential code may be better for tiny workloads.

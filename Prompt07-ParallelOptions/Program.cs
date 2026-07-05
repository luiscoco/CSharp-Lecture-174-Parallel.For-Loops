using ParallelForDemoCore;

var tasks = DemoData.CreateTasks(60_000);
var maxDegrees = new[] { 1, 2, Environment.ProcessorCount };
var results = maxDegrees.Select(maxDegree => ParallelForExamples.RunWithMaxDegree(tasks, maxDegree)).ToArray();
var expectedTotal = results[0].ResultTotal;

Console.WriteLine("Parallel.For with ParallelOptions");
foreach (var result in results)
{
    Console.WriteLine(
        $"MaxDegreeOfParallelism={result.MaxDegreeOfParallelism}, " +
        $"Max observed concurrency={result.MaxObservedConcurrency}, " +
        $"Elapsed={result.ElapsedMilliseconds} ms, " +
        $"Equivalent result={result.ResultTotal == expectedTotal}");
}

// MaxDegreeOfParallelism limits parallel execution.
// More parallelism is not always better.
// Environment.ProcessorCount is a reference point, not a rule.
// Limiting parallelism can protect CPU and other resources.
// Results vary by workload and machine.

using ParallelForDemoCore;

var tasks = DemoData.CreateTasks(25_000);
var results = new int[tasks.Length];
var expectedResults = new int[tasks.Length];

// Safest beginner pattern:
// Create a results array with the same length as the input array.
// Each iteration owns a unique index, so writing to results[i] is safe.
Parallel.For(0, tasks.Length, i =>
{
    results[i] = ScoreCalculator.CalculateTaskScore(tasks[i]);
});

for (var i = 0; i < tasks.Length; i++)
{
    expectedResults[i] = ScoreCalculator.CalculateTaskScore(tasks[i]);
}

var allResultsMatchExpectedValues = results.SequenceEqual(expectedResults);

Console.WriteLine("Safe writes with preallocated arrays");
Console.WriteLine($"Tasks: {tasks.Length:N0}");
Console.WriteLine($"Results array length: {results.Length:N0}");
Console.WriteLine($"All results match expected values: {allResultsMatchExpectedValues}");

// Unsafe example. Do not run this:
//
// var unsafeResults = new List<int>();
// Parallel.For(0, tasks.Length, i =>
// {
//     unsafeResults.Add(ScoreCalculator.CalculateTaskScore(tasks[i]));
// });
//
// List<T>.Add mutates shared internal state and is unsafe from multiple
// parallel iterations unless protected by synchronization.
// Preallocated arrays are simple and efficient for index-based parallelism.
// Avoid shared mutable state when possible.

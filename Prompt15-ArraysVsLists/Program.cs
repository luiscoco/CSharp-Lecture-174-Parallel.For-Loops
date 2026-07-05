using ParallelForDemoCore;

var taskArray = DemoData.CreateTasks(40_000);
var taskList = taskArray.ToList();
var arrayResults = new int[taskArray.Length];
var listResults = new int[taskList.Count];

// Parallel.For is index-based. Arrays support index access naturally.
Parallel.For(0, taskArray.Length, i =>
{
    arrayResults[i] = ScoreCalculator.CalculateComplexityScore(taskArray[i]);
});

// Lists also support index access, so the same pattern works.
// Do not modify the list while processing it in parallel.
Parallel.For(0, taskList.Count, i =>
{
    listResults[i] = ScoreCalculator.CalculateComplexityScore(taskList[i]);
});

Console.WriteLine("Parallel.For over arrays vs lists");
Console.WriteLine($"Array total: {arrayResults.Sum(static score => (long)score):N0}");
Console.WriteLine($"List total: {listResults.Sum(static score => (long)score):N0}");
Console.WriteLine($"Results match: {arrayResults.SequenceEqual(listResults)}");

// Index-based access makes result placement simple.
// Parallel.ForEach may be more natural for non-indexed collections.

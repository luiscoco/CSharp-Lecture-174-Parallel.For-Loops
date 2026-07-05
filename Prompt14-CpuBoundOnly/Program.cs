using ParallelForDemoCore;

var tasks = DemoData.CreateTasks(20);
var scores = new int[tasks.Length];

// Parallel.For is for synchronous CPU-bound work over indexed data.
Parallel.For(0, tasks.Length, i =>
{
    scores[i] = ScoreCalculator.CalculateTaskScore(tasks[i]);
});

Console.WriteLine("CPU-bound score calculation with Parallel.For");
Console.WriteLine($"Score total: {scores.Sum():N0}");

// async/await is usually better for I/O-bound work.
// Task.WhenAll lets asynchronous operations run concurrently without blocking worker threads.
var details = await Task.WhenAll(tasks.Select(ScoreCalculator.LoadTaskDetailsAsync));
Console.WriteLine($"Loaded details: {details.Length}");

// Wrong example. Do not write async lambdas inside Parallel.For:
//
// Parallel.For(0, tasks.Length, async i =>
// {
//     var detail = await ScoreCalculator.LoadTaskDetailsAsync(tasks[i]);
//     Console.WriteLine(detail);
// });
//
// Parallel.For does not await those async lambdas the way beginners expect.
// Parallel.ForEachAsync is different and should be used deliberately.
// Choosing the right tool matters more than forcing parallelism.

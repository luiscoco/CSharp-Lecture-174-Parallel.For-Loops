using ParallelForDemoCore;

var tasks = DemoData.CreateTasks(60_000);
const int measuredRuns = 5;

// JIT warm-up affects first-run results, so warm up both methods before measuring.
_ = ParallelForExamples.CalculateScoresSequential(tasks);
_ = ParallelForExamples.CalculateScoresParallel(tasks);

var sequentialAverage = ParallelForExamples.AverageElapsedMilliseconds(
    () => ParallelForExamples.CalculateScoresSequential(tasks),
    measuredRuns);

var parallelAverage = ParallelForExamples.AverageElapsedMilliseconds(
    () => ParallelForExamples.CalculateScoresParallel(tasks),
    measuredRuns);

var sequentialScores = ParallelForExamples.CalculateScoresSequential(tasks);
var parallelScores = ParallelForExamples.CalculateScoresParallel(tasks);
var resultsMatch = sequentialScores.SequenceEqual(parallelScores);

Console.WriteLine("Careful Parallel.For timing");
Console.WriteLine($"Measured runs: {measuredRuns}");
Console.WriteLine($"Average sequential elapsed: {sequentialAverage} ms");
Console.WriteLine($"Average parallel elapsed: {parallelAverage} ms");
Console.WriteLine($"Results match: {resultsMatch}");

// One timing run is not enough.
// Debug builds can distort performance.
// Parallel overhead can hide benefits.
// BenchmarkDotNet is better for serious benchmarking.
// Correctness must be verified before speed.

using ParallelForDemoCore;

var expectedCount = 100_000;
var tasks = DemoData.CreateTasks(expectedCount);

// Broken: counter++ reads, increments, and writes. Those steps are not atomic.
// Multiple threads can overwrite each other's updates, which is a race condition.
var brokenCount = ParallelForExamples.BrokenSharedCounter(expectedCount);

// Fixed: Interlocked.Increment performs an atomic increment.
var interlockedCount = ParallelForExamples.InterlockedCounter(expectedCount);

// Fixed: lock allows only one thread into the protected block at a time.
var lockedCount = ParallelForExamples.LockedCounter(expectedCount);

// Often cleaner: avoid the shared counter and derive the count from per-index results.
var avoidedSharedCounter = ParallelForExamples.AvoidSharedCounter(tasks);

Console.WriteLine("Race condition with a shared counter");
Console.WriteLine($"Expected count: {expectedCount:N0}");
Console.WriteLine($"Broken counter++ actual count: {brokenCount:N0}");
Console.WriteLine($"Interlocked count: {interlockedCount:N0}");
Console.WriteLine($"Lock count: {lockedCount:N0}");
Console.WriteLine($"Avoid shared counter count: {avoidedSharedCounter:N0}");

// Shared mutable state must be protected or avoided in Parallel.For loop bodies.

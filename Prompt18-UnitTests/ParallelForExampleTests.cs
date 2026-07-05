using ParallelForDemoCore;
using Xunit;

namespace Prompt18UnitTests;

public sealed class ParallelForExampleTests
{
    [Fact]
    public void ParallelForProducesSameScoresAsSequentialLoop()
    {
        // Arrange
        var tasks = DemoData.CreateTasks(1_000);

        // Act
        var sequential = ParallelForExamples.CalculateScoresSequential(tasks);
        var parallel = ParallelForExamples.CalculateScoresParallel(tasks);

        // Assert
        Assert.Equal(sequential, parallel);
    }

    [Fact]
    public void PreallocatedArrayVersionStoresAllExpectedResults()
    {
        // Arrange
        var tasks = DemoData.CreateTasks(1_000);
        var expected = tasks.Select(ScoreCalculator.CalculateTaskScore).ToArray();

        // Act
        var actual = ParallelForExamples.FillPreallocatedResults(tasks);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void InterlockedCounterReachesExpectedCount()
    {
        // Arrange
        const int expectedCount = 25_000;

        // Act
        var actualCount = ParallelForExamples.InterlockedCounter(expectedCount);

        // Assert
        Assert.Equal(expectedCount, actualCount);
    }

    [Fact]
    public void MaxDegreeDemoRespectsConfiguredMaximumConcurrency()
    {
        // Arrange
        var tasks = DemoData.CreateTasks(5_000);
        const int maxDegree = 2;

        // Act
        var result = ParallelForExamples.RunWithMaxDegree(tasks, maxDegree);

        // Assert
        Assert.InRange(result.MaxObservedConcurrency, 1, maxDegree);
    }

    [Fact]
    public void CancellationStopsLongRunningParallelForOperation()
    {
        // Arrange and Act
        var summary = ParallelForExamples.RunCancelableLoop(
            totalIterations: 5_000,
            cancelAfterMilliseconds: 5,
            iterationDelayMilliseconds: 2);

        // Assert
        Assert.True(summary.WasCanceled);
        Assert.InRange(summary.CompletedIterations, 0, summary.TotalIterations - 1);
    }

    [Fact]
    public void StopDemoReturnsNonCompletedParallelLoopResult()
    {
        // Arrange and Act
        var result = ParallelForExamples.RunStopDemo(count: 500, stopAtIndex: 10);

        // Assert
        Assert.False(result.IsCompleted);
        Assert.Null(result.LowestBreakIteration);
    }

    [Fact]
    public void BreakDemoReportsLowestBreakIteration()
    {
        // Arrange
        var tasks = DemoData.CreateSearchTasks(count: 100, firstCompletedIndex: 7);

        // Act
        var result = ParallelForExamples.RunBreakDemo(tasks);

        // Assert
        Assert.False(result.IsCompleted);
        Assert.Equal(7L, result.LowestBreakIteration);
    }

    [Fact]
    public void ThreadLocalAggregationMatchesSequentialAggregation()
    {
        // Arrange
        var tasks = DemoData.CreateTasks(10_000);

        // Act
        var summary = ParallelForExamples.CalculateWorkloadTotals(tasks);

        // Assert
        Assert.Equal(summary.SequentialTotal, summary.SafeParallelTotal);
    }

    [Fact]
    public void PerItemExceptionCollectionCapturesInvalidRecords()
    {
        // Arrange
        var tasks = DemoData.CreateTasks(count: 50, invalidEvery: 10);

        // Act
        var summary = ParallelForExamples.CollectPerItemExceptions(tasks);

        // Assert
        Assert.Equal(46, summary.SuccessfulCount);
        Assert.Equal(4, summary.FailedCount);
    }

    [Fact]
    public void CpuBoundExampleDoesNotUseAsyncLambdaInsideParallelFor()
    {
        // Arrange and Act
        var usesSynchronousBody = ParallelForExamples.CpuBoundWorkUsesSynchronousParallelForBody;

        // Assert
        Assert.True(usesSynchronousBody);
    }
}

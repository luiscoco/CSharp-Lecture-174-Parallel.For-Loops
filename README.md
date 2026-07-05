# Lecture 174 - Parallel.For Loops

This workspace contains separate C# demo folders for the Parallel.For practice prompts.

## Structure

- `Shared/ParallelForDemoCore` contains reusable deterministic sample data and testable demo logic.
- `Prompt01-ParallelForPlayground` through `Prompt17-ParallelForMistakes` contain runnable console demos.
- `Prompt18-UnitTests` contains xUnit tests for the examples.
- `Prompt19-FinalReview` contains the senior-instructor review notes.

## Run a demo

```powershell
dotnet run --project .\Prompt01-ParallelForPlayground\Prompt01-ParallelForPlayground.csproj
```

Replace `Prompt01-ParallelForPlayground` with any other prompt folder name.

## Run tests

```powershell
dotnet test .\Prompt18-UnitTests\Prompt18-UnitTests.csproj
```

## Expected output

The timing numbers, output order, and thread IDs will vary by machine, CPU load, and build configuration. Correct runs should show matching checksums or totals between sequential and parallel versions, populated result arrays, and clear summaries for cancellation, Stop, Break, and exception handling.

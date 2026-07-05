using ParallelForDemoCore;

// Parallel iterations may start and finish in different orders.
// Console output order is not reliable in parallel code.
var messages = ParallelForExamples.ProcessSectionsWithUnorderedOutput(10);

foreach (var message in messages)
{
    Console.WriteLine($"Section {message.Index} {message.Phase} on thread {message.ThreadId}");
}

Console.WriteLine();
Console.WriteLine("Presentation order after processing:");
foreach (var section in messages.Where(static message => message.Phase == "finish").OrderBy(static message => message.Index))
{
    Console.WriteLine($"Section {section.Index} finished");
}

// Business logic should not depend on iteration execution order.
// Results can be sorted after processing if presentation order matters.

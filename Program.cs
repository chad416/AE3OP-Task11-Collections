using CollectionsApp.Lessons;

// Run every lesson, or only one: dotnet run -- queue
(string Name, Action Lesson, Action Exercises)[] lessons =
[
    ("list", ListLesson.Run, ListLesson.RunExercises),
    ("queue", QueueLesson.Run, QueueLesson.RunExercises),
    ("stack", StackLesson.Run, StackLesson.RunExercises),
    ("dictionary", DictionaryLesson.Run, DictionaryLesson.RunExercises)
];

string? selected = args.FirstOrDefault()?.ToLowerInvariant();

if (selected is not null && !lessons.Any(lesson => lesson.Name == selected))
{
    Console.WriteLine($"Unknown lesson '{selected}'. Use: list, queue, stack or dictionary.");
    return;
}

foreach (var (name, lesson, exercises) in lessons)
{
    if (selected is not null && selected != name)
    {
        continue;
    }

    Console.WriteLine($"===== {name.ToUpperInvariant()} =====");
    lesson();
    Console.WriteLine();
    Console.WriteLine($"--- {name} exercises ---");
    exercises();
    Console.WriteLine();
}

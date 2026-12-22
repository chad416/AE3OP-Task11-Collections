# AE3OP Task 11 - Collections

Console application for the Collections tutorial. It manages `Student` objects with four .NET collections.

| File | Collection | Main rule |
|---|---|---|
| `Lessons/ListLesson.cs` | `List<T>` | Ordered by index, can grow and shrink |
| `Lessons/QueueLesson.cs` | `Queue<T>` | First in, first out |
| `Lessons/StackLesson.cs` | `Stack<T>` | Last in, first out |
| `Lessons/DictionaryLesson.cs` | `Dictionary<TKey, TValue>` | Unique key, fast lookup |

The tutorial replaces `Program.cs` in every part. Here each part has its own class, so all of them can be run. `Run()` is the lesson code and `RunExercises()` has the exercises from the end of the lesson.

## Run

```powershell
dotnet run
```

Only one lesson:

```powershell
dotnet run -- queue
```

using CollectionsApp.Models;

namespace CollectionsApp.Lessons;

public static class DictionaryLesson
{
    public static void Run()
    {
        Dictionary<int, Student> studentsById = new();

        studentsById.Add(
            401,
            new Student(401, "Ana Lopez", 20, "Computer Science"));

        studentsById.Add(
            402,
            new Student(402, "Luis Perez", 22, "Mathematics"));

        bool wasAdded = studentsById.TryAdd(
            402,
            new Student(402, "Different Student", 22, "Mathematics"));

        Console.WriteLine($"Added duplicate ID: {wasAdded}");

        studentsById[403] = new Student(403, "Sara Kim", 21, "Physics");

        Student ana = studentsById[401];
        Console.WriteLine(ana);

        if (studentsById.TryGetValue(402, out Student? luis))
        {
            Console.WriteLine($"Found: {luis}");
        }
        else
        {
            Console.WriteLine("Student 402 was not found.");
        }

        Console.WriteLine(
            $"Contains student 401: {studentsById.ContainsKey(401)}");

        Console.WriteLine(
            $"Contains Ana: {studentsById.ContainsValue(ana)}");

        foreach (int studentId in studentsById.Keys)
        {
            Console.WriteLine($"Key: {studentId}");
        }

        foreach (Student student in studentsById.Values)
        {
            Console.WriteLine($"Value: {student}");
        }

        foreach (KeyValuePair<int, Student> entry in studentsById)
        {
            Console.WriteLine($"{entry.Key}: {entry.Value}");
        }

        studentsById[403] =
            new Student(403, "Sara Kim", 22, "Data Science");

        bool wasRemoved = studentsById.Remove(402);
        Console.WriteLine($"Student 402 removed: {wasRemoved}");

        studentsById.Clear();
        Console.WriteLine($"Dictionary count: {studentsById.Count}");
    }

    public static void RunExercises()
    {
        // 1. Add three students with unique IDs.
        Dictionary<int, Student> students = new();
        students.Add(411, new Student(411, "Ana Lopez", 20, "Computer Science"));
        students.Add(412, new Student(412, "Luis Perez", 22, "Mathematics"));
        students.Add(413, new Student(413, "Sara Kim", 21, "Physics"));
        Console.WriteLine($"1. Student count: {students.Count}");

        // 2. Try to add a duplicate ID.
        bool added = students.TryAdd(412, new Student(412, "Omar Diaz", 23, "Engineering"));
        Console.WriteLine($"2. Duplicate 412 added: {added}, still {students[412].FullName}");

        // 3. Update one student with the indexer.
        students[413] = new Student(413, "Sara Kim", 22, "Data Science");
        Console.WriteLine($"3. Updated: {students[413]}");

        // 4. Search for a missing ID.
        bool found = students.TryGetValue(999, out Student? missing);
        Console.WriteLine($"4. Student 999 found: {found}, value is null: {missing is null}");

        // 5. Remove one student.
        Console.WriteLine($"5. Student 411 removed: {students.Remove(411)}, {students.Count} left");
    }
}

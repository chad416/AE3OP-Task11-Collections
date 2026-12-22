using CollectionsApp.Models;

namespace CollectionsApp.Lessons;

public static class QueueLesson
{
    public static void Run()
    {
        Queue<Student> registrationQueue = new();

        registrationQueue.Enqueue(new Student(201, "Ana Lopez", 20, "Computer Science"));
        registrationQueue.Enqueue(new Student(202, "Luis Perez", 22, "Mathematics"));
        registrationQueue.Enqueue(new Student(203, "Sara Kim", 21, "Physics"));

        Console.WriteLine($"Students waiting: {registrationQueue.Count}");

        Student nextStudent = registrationQueue.Peek();
        Console.WriteLine($"Next: {nextStudent}");

        Student registeredStudent = registrationQueue.Dequeue();
        Console.WriteLine($"Registered: {registeredStudent}");
        Console.WriteLine($"Students still waiting: {registrationQueue.Count}");

        if (registrationQueue.TryPeek(out Student? studentAtFront))
        {
            Console.WriteLine($"At the front: {studentAtFront}");
        }
        else
        {
            Console.WriteLine("No students are waiting.");
        }

        while (registrationQueue.TryDequeue(out Student? currentStudent))
        {
            Console.WriteLine($"Registering: {currentStudent}");
        }

        Console.WriteLine($"Finished with {registrationQueue.Count} student(s).");

        Student sara = new(204, "Sara Kim", 21, "Physics");
        registrationQueue.Enqueue(sara);

        Console.WriteLine($"Sara is queued: {registrationQueue.Contains(sara)}");

        Student[] waitingStudents = registrationQueue.ToArray();

        foreach (Student student in waitingStudents)
        {
            Console.WriteLine(student);
        }

        registrationQueue.Clear();
    }

    public static void RunExercises()
    {
        // 1. Add five students to the queue.
        Queue<Student> queue = new();
        queue.Enqueue(new Student(211, "Ana Lopez", 20, "Computer Science"));
        queue.Enqueue(new Student(212, "Luis Perez", 22, "Mathematics"));
        queue.Enqueue(new Student(213, "Sara Kim", 21, "Physics"));
        queue.Enqueue(new Student(214, "Omar Diaz", 23, "Engineering"));
        queue.Enqueue(new Student(215, "Mia Chen", 19, "Biology"));
        Console.WriteLine($"1. Students waiting: {queue.Count}");

        // 2. Process the first two.
        Console.WriteLine($"2. Processed: {queue.Dequeue()}");
        Console.WriteLine($"2. Processed: {queue.Dequeue()}");

        // 3. Print the remaining students without removing them.
        Console.WriteLine("3. Still waiting:");
        foreach (Student student in queue.ToArray())
        {
            Console.WriteLine($"   {student}");
        }
        Console.WriteLine($"   Count is still {queue.Count}");

        // 4. Empty the queue safely.
        while (queue.TryDequeue(out Student? current))
        {
            Console.WriteLine($"4. Registering: {current}");
        }
        Console.WriteLine($"4. Students waiting: {queue.Count}");
    }
}

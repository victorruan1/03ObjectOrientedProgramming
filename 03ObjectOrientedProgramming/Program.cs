using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("First 10 Fibonacci numbers:");
        for (int i = 1; i <= 10; i++)
        {
            Console.Write(Fibb.Fibonacci(i) + " ");
        }

        int[] numbers = GenerateNumbers(10);
        Reverse(numbers);
        PrintNumbers(numbers);
        var cs = new Course("Learn C# from scratch", 3);
        Console.WriteLine($"\nCourse: {cs.CourseName}, Credits: {cs.CreditHours}");
        var instructor = new Instructor(
            "Nick",
            "Tam",
            new DateTime(1985, 5, 15),
            new DateTime(2001, 8, 1),
            50000
        );
        Console.WriteLine($"Instructor Years of Experience: {instructor.GetYearsOfExperience()}");
        var department = new Department { Name = "Computer Science" };
        Console.WriteLine($"Department: {department.Name}");
        instructor.SetAsHeadOfDepartment(department);
        Console.WriteLine(
            $"Department Head: {department.Head.FirstName} {department.Head.LastName}"
        );
        department.AddCourse(cs);
        var student1 = new Student("Alice", "Smith", new DateTime(2000, 1, 1), 0);
        student1.Enroll(cs, 'A');
        cs.EnrollStudent(student1);

        Ball ball = new Ball(5, new Color(255, 0, 0));
        Ball ball2 = new Ball(10, new Color(0, 255, 0));

        ball.Throw();
        ball2.Throw();

        ball.Pop();
        ball2.Pop();
        ball2.Throw();

        Console.WriteLine("\n" + $"Ball 1 Throw Count: {ball.GetThrowCount()}");
        Console.WriteLine($"Ball 2 Throw Count: {ball2.GetThrowCount()}");
    }

    static void Reverse(int[] numbers)
    {
        for (int i = 0; i < numbers.Length / 2; i++)
        {
            int temp = numbers[i];
            numbers[i] = numbers[numbers.Length - 1 - i];
            numbers[numbers.Length - 1 - i] = temp;
        }
    }

    static int[] GenerateNumbers(int length)
    {
        int[] result = new int[length];
        for (int i = 0; i < length; i++)
        {
            result[i] = i + 1;
        }
        return result;
    }

    static void PrintNumbers(int[] numbers)
    {
        foreach (var number in numbers)
        {
            Console.Write("\n" + number + " ");
        }
    }
}

namespace Lab3_Variant1;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Лабораторна робота #3, Варіант 1");
        Console.WriteLine("=================================");

        StudentCollection studentCollection = new();
        studentCollection.AddDefaults();
        studentCollection.AddStudents(CreateAdditionalStudent());

        Console.WriteLine("\n[A] Демонстрація StudentCollection");
        Console.WriteLine(studentCollection);

        Console.WriteLine("[B] Сортування за прізвищем");
        studentCollection.SortBySurname();
        Console.WriteLine(studentCollection.ToShortString());

        Console.WriteLine("[B] Сортування за датою народження");
        studentCollection.SortByBirthDate();
        Console.WriteLine(studentCollection.ToShortString());

        Console.WriteLine("[B] Сортування за середнім балом");
        studentCollection.SortByAverageMark();
        Console.WriteLine(studentCollection.ToShortString());

        Console.WriteLine("[C] LINQ-операції");
        Console.WriteLine($"Максимальний середній бал: {studentCollection.MaxAverageMark:F2}");

        Console.WriteLine("\nСтуденти рівня Master:");
        List<Student> masters = studentCollection.MastersOnly.ToList();
        if (masters.Count == 0)
        {
            Console.WriteLine("Немає студентів рівня Master.");
        }
        else
        {
            foreach (Student master in masters)
            {
                Console.WriteLine(master.ToShortString());
            }
        }

        double targetAverage = studentCollection.Students.Count > 0
            ? studentCollection.Students[0].AverageMark
            : 0;
        List<Student> groupedByAverage = studentCollection.AverageMarkGroup(targetAverage);

        Console.WriteLine($"\nСтуденти із середнім балом {targetAverage:F2}:");
        if (groupedByAverage.Count == 0)
        {
            Console.WriteLine("Немає збігів для вказаного середнього бала.");
        }
        else
        {
            foreach (Student student in groupedByAverage)
            {
                Console.WriteLine(student.ToShortString());
            }
        }

        Console.WriteLine("\n[D] Демонстрація TestCollections");
        int count = ReadPositiveInt("Введіть кількість елементів для TestCollections: ");
        TestCollections testCollections = new(count);
        testCollections.RunSearchTimings();

        Console.WriteLine("\nРоботу програми завершено.");
    }

    private static Student CreateAdditionalStudent()
    {
        Student student = new(
            new Person("Василь", "Романюк", new DateTime(2000, 9, 15)),
            Education.Master,
            512);

        student.AddTests(
            new Test("Розробка корпоративних систем", true),
            new Test("Проєктний менеджмент", true));

        student.AddExams(
            new Exam("Розробка корпоративних систем", 98, new DateTime(2025, 6, 18)),
            new Exam("Проєктний менеджмент", 94, new DateTime(2025, 6, 23)));

        return student;
    }

    private static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value > 0)
                return value;

            Console.WriteLine("Помилка: введіть коректне ціле число більше 0.");
        }
    }
}

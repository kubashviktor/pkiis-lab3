using System.Diagnostics;

namespace Lab3_Variant1;

public class TestCollections
{
    private const int WarmupIterations = 256;
    private const int MeasureIterations = 5000;
    private const int ContainsValueMaxIterations = 1000;

    private readonly List<Person> _personList;
    private readonly List<string> _stringList;
    private readonly Dictionary<Person, Student> _personStudentDictionary;
    private readonly Dictionary<string, Student> _stringStudentDictionary;

    public TestCollections(int count)
    {
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count), "Кількість елементів не може бути від'ємною.");

        _personList = new List<Person>(count);
        _stringList = new List<string>(count);
        _personStudentDictionary = new Dictionary<Person, Student>(count);
        _stringStudentDictionary = new Dictionary<string, Student>(count);

        for (int i = 0; i < count; i++)
        {
            Student student = GenerateElement(i);
            Person key = student.PersonData;
            string stringKey = key.ToString();

            _personList.Add(key);
            _stringList.Add(stringKey);
            _personStudentDictionary[key] = student;
            _stringStudentDictionary[stringKey] = student;
        }
    }

    public static Student GenerateElement(int index)
    {
        string[] names = ["Андрій", "Олена", "Ірина", "Тарас", "Софія", "Максим", "Наталія", "Владислав"];
        string[] surnames = ["Іваненко", "Петренко", "Шевченко", "Ковальчук", "Бондар", "Мельник", "Ткаченко", "Гриценко"];
        string[] subjects = ["Математика", "Програмування", "Бази даних", "ООП", "ОС", "Мережі", "Алгоритми", "Англійська"];

        // Бієкція int -> uint: різні index завжди дають різні seed.
        uint seed = unchecked((uint)index);

        int nameIndex = (int)(seed % (uint)names.Length);
        int surnameIndex = (int)((seed / 7u) % (uint)surnames.Length);
        int subjectIndex = (int)((seed / 13u) % (uint)subjects.Length);

        string name = names[nameIndex];
        string surname = $"{surnames[surnameIndex]}_{index}";
        DateTime birthDate = new(
            1998 + (int)((seed / 17u) % 10u),
            1 + (int)((seed / 31u) % 12u),
            1 + (int)((seed / 47u) % 28u));

        Education education = (Education)((int)(seed % (uint)Enum.GetValues<Education>().Length));
        int groupNumber = 101 + (int)((seed / 53u) % 500u);

        Student student = new(new Person(name, surname, birthDate), education, groupNumber);

        student.AddTests(
            new Test(subjects[subjectIndex], true),
            new Test(subjects[(subjectIndex + 1) % subjects.Length], seed % 2u == 0u),
            new Test(subjects[(subjectIndex + 2) % subjects.Length], seed % 3u != 0u)
        );

        student.AddExams(
            new Exam(subjects[subjectIndex], 60 + (int)(seed % 41u), new DateTime(2025, 1 + (int)((seed / 61u) % 12u), 1 + (int)((seed / 67u) % 28u))),
            new Exam(subjects[(subjectIndex + 3) % subjects.Length], 60 + (int)((seed / 71u) % 41u), new DateTime(2025, 1 + (int)((seed / 73u) % 12u), 1 + (int)((seed / 79u) % 28u))),
            new Exam(subjects[(subjectIndex + 5) % subjects.Length], 60 + (int)((seed / 83u) % 41u), new DateTime(2025, 1 + (int)((seed / 89u) % 12u), 1 + (int)((seed / 97u) % 28u)))
        );

        return student;
    }

    public void RunSearchTimings()
    {
        Console.WriteLine("=== Вимірювання часу пошуку в TestCollections ===");
        if (_personList.Count == 0)
        {
            Console.WriteLine("Колекції порожні. Немає що вимірювати.");
            return;
        }

        int middleIndex = _personList.Count / 2;
        RunCase("Перший елемент", GenerateElement(0));
        RunCase("Середній елемент", GenerateElement(middleIndex));
        RunCase("Останній елемент", GenerateElement(_personList.Count - 1));

        int absentIndex = _personList.Count + 1000;
        while (_personStudentDictionary.ContainsKey(GenerateElement(absentIndex).PersonData))
            absentIndex++;

        RunCase("Відсутній елемент", GenerateElement(absentIndex));
    }

    private void RunCase(string caseName, Student targetStudent)
    {
        Person targetPerson = targetStudent.PersonData;
        string targetString = targetPerson.ToString();
        Student targetValueForContainsValue = (Student)targetStudent.DeepCopy();

        Console.WriteLine($"\n--- Випадок: {caseName} ---");
        Console.WriteLine($"Ключ Person: {targetPerson}");
        Console.WriteLine($"Ключ string: {targetString}");
        Console.WriteLine($"Значення Student (коротко): {targetStudent.ToShortString()}");

        Measure("List<Person>.Contains", () => _personList.Contains(targetPerson));
        Measure("List<string>.Contains", () => _stringList.Contains(targetString));
        Measure("Dictionary<Person, Student>.ContainsKey", () => _personStudentDictionary.ContainsKey(targetPerson));
        Measure("Dictionary<string, Student>.ContainsKey", () => _stringStudentDictionary.ContainsKey(targetString));
        int containsValueIterations = Math.Min(ContainsValueMaxIterations, Math.Max(200, 200000 / Math.Max(1, _personList.Count)));
        Measure("Dictionary<Person, Student>.ContainsValue", () => _personStudentDictionary.ContainsValue(targetValueForContainsValue), containsValueIterations);
    }

    private static void Measure(string title, Func<bool> operation, int iterations = MeasureIterations)
    {
        int actualIterations = Math.Max(1, iterations);
        bool found = false;

        for (int i = 0; i < WarmupIterations; i++)
        {
            found = operation();
        }

        Stopwatch stopwatch = Stopwatch.StartNew();
        for (int i = 0; i < actualIterations; i++)
        {
            found = operation();
        }
        stopwatch.Stop();

        double avgTicks = (double)stopwatch.ElapsedTicks / actualIterations;
        double avgMs = stopwatch.Elapsed.TotalMilliseconds / actualIterations;

        Console.WriteLine($"{title,-45} | Знайдено: {found,-5} | Середній час: {avgTicks:F2} ticks ({avgMs:F8} мс) | Повторів: {actualIterations}");
    }
}

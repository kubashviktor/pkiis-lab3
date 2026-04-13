using System.Text;

namespace Lab3_Variant1;

public class StudentCollection
{
    private readonly List<Student> _students;

    public StudentCollection()
    {
        _students = new List<Student>();
    }

    public StudentCollection(IEnumerable<Student> students)
    {
        _students = students?.Select(static s => (Student)s.DeepCopy()).ToList() ?? new List<Student>();
    }

    public IReadOnlyList<Student> Students => _students.AsReadOnly();

    public double MaxAverageMark => _students.Select(static s => s.AverageMark).DefaultIfEmpty(0).Max();

    public IEnumerable<Student> MastersOnly => _students.Where(static s => s.EducationForm == Education.Master);

    public void AddDefaults()
    {
        Student s1 = new(new Person("Олена", "Мельник", new DateTime(2002, 4, 20)), Education.Bachelor, 201);
        s1.AddTests(new Test("Алгоритми", true), new Test("Бази даних", true));
        s1.AddExams(new Exam("Алгоритми", 95, new DateTime(2025, 6, 3)), new Exam("Бази даних", 89, new DateTime(2025, 6, 15)));

        Student s2 = new(new Person("Ігор", "Захарченко", new DateTime(2001, 11, 8)), Education.Master, 511);
        s2.AddTests(new Test("Архітектура ПЗ", true), new Test("DevOps", true));
        s2.AddExams(new Exam("Архітектура ПЗ", 92, new DateTime(2025, 5, 20)), new Exam("DevOps", 90, new DateTime(2025, 5, 29)));

        Student s3 = new(new Person("Марія", "Андрущенко", new DateTime(2003, 2, 14)), Education.SecondEducation, 333);
        s3.AddTests(new Test("Менеджмент ІТ", true), new Test("Англійська", false));
        s3.AddExams(new Exam("Менеджмент ІТ", 84, new DateTime(2025, 6, 6)), new Exam("Англійська", 70, new DateTime(2025, 6, 10)));

        AddStudents(s1, s2, s3);
    }

    public void AddStudents(params Student[] students)
    {
        if (students is null)
            return;

        _students.AddRange(students.Where(static s => s is not null));
    }

    public void SortBySurname()
    {
        _students.Sort();
    }

    public void SortByBirthDate()
    {
        _students.Sort(new Person());
    }

    public void SortByAverageMark()
    {
        _students.Sort(new StudentAverageMarkComparer());
    }

    public List<Student> AverageMarkGroup(double value)
    {
        return _students
            .GroupBy(static s => s.AverageMark)
            .Where(g => Math.Abs(g.Key - value) < 0.0000001)
            .SelectMany(static g => g)
            .ToList();
    }

    public override string ToString()
    {
        if (_students.Count == 0)
            return "Колекція студентів порожня.";

        StringBuilder sb = new();
        sb.AppendLine("=== Повна інформація про студентів ===");
        foreach (Student student in _students)
        {
            sb.AppendLine(student.ToString());
        }

        return sb.ToString();
    }

    public string ToShortString()
    {
        if (_students.Count == 0)
            return "Колекція студентів порожня.";

        StringBuilder sb = new();
        sb.AppendLine("=== Коротка інформація про студентів ===");
        foreach (Student student in _students)
        {
            sb.AppendLine(student.ToShortString());
        }

        return sb.ToString();
    }
}

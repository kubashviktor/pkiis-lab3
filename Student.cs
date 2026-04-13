using System.Text;

namespace Lab3_Variant1;

public class Student : Person, IDateAndCopy
{
    private Education _education;
    private int _groupNumber;
    private List<Test> _tests;
    private List<Exam> _exams;

    public Student(Person person, Education education, int groupNumber)
        : base(person.Name, person.Surname, person.BirthDate)
    {
        _education = education;
        GroupNumber = groupNumber;
        _tests = new List<Test>();
        _exams = new List<Exam>();
    }

    public Student()
        : this(new Person(), Education.Bachelor, 101)
    {
    }

    public Person PersonData
    {
        get => new(_name, _surname, _birthDate);
        set
        {
            if (value is null)
                return;

            _name = value.Name;
            _surname = value.Surname;
            _birthDate = value.BirthDate;
        }
    }

    public Education EducationForm
    {
        get => _education;
        set => _education = value;
    }

    public int GroupNumber
    {
        get => _groupNumber;
        set
        {
            if (value <= 100 || value > 699)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(GroupNumber),
                    value,
                    "Допустимі межі номера групи: від 101 до 699.");
            }

            _groupNumber = value;
        }
    }

    public List<Test> Tests
    {
        get => _tests;
        set => _tests = value ?? new List<Test>();
    }

    public List<Exam> Exams
    {
        get => _exams;
        set => _exams = value ?? new List<Exam>();
    }

    public double AverageMark => _exams.Count == 0 ? 0 : _exams.Average(static e => e.Mark);

    public override object DeepCopy()
    {
        Student copied = new(new Person(_name, _surname, _birthDate), _education, _groupNumber)
        {
            // Створюємо нові списки з новими елементами, щоб уникнути спільних посилань.
            Tests = _tests.Select(static t => new Test(t.Subject, t.IsPassed)).ToList(),
            Exams = _exams.Select(static e => new Exam(e.Subject, e.Mark, e.ExamDate)).ToList()
        };

        return copied;
    }

    public void AddTests(params Test[] tests)
    {
        if (tests is null)
            return;

        _tests.AddRange(tests.Where(static t => t is not null));
    }

    public void AddExams(params Exam[] exams)
    {
        if (exams is null)
            return;

        _exams.AddRange(exams.Where(static e => e is not null));
    }

    public override string ToString()
    {
        StringBuilder sb = new();
        sb.AppendLine("=== Дані студента ===");
        sb.AppendLine(base.ToString());
        sb.AppendLine($"Форма навчання: {_education}");
        sb.AppendLine($"Номер групи: {_groupNumber}");
        sb.AppendLine($"Середній бал: {AverageMark:F2}");
        sb.AppendLine("Список заліків:");

        if (_tests.Count == 0)
        {
            sb.AppendLine("  немає заліків");
        }
        else
        {
            foreach (Test test in _tests)
            {
                sb.AppendLine("  " + test);
            }
        }

        sb.AppendLine("Список іспитів:");
        if (_exams.Count == 0)
        {
            sb.AppendLine("  немає іспитів");
        }
        else
        {
            foreach (Exam exam in _exams)
            {
                sb.AppendLine("  " + exam);
            }
        }

        return sb.ToString();
    }

    public override string ToShortString()
    {
        return $"{base.ToShortString()}, Дата народження: {_birthDate:dd.MM.yyyy}, Освіта: {_education}, Група: {_groupNumber}, " +
               $"Середній бал: {AverageMark:F2}, К-сть заліків: {_tests.Count}, К-сть іспитів: {_exams.Count}";
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Student other)
            return false;

        return base.Equals(other) &&
               _education == other._education &&
               _groupNumber == other._groupNumber &&
               _tests.SequenceEqual(other._tests) &&
               _exams.SequenceEqual(other._exams);
    }

    public override int GetHashCode()
    {
        HashCode hash = new();
        hash.Add(base.GetHashCode());
        hash.Add(_education);
        hash.Add(_groupNumber);
        foreach (Test test in _tests)
            hash.Add(test);
        foreach (Exam exam in _exams)
            hash.Add(exam);
        return hash.ToHashCode();
    }
}

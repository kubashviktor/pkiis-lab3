using System.Collections;

namespace Lab3_Variant1;

public class Person : IDateAndCopy, IComparable, IComparable<Person>, IComparer<Person>
{
    protected string _name;
    protected string _surname;
    protected DateTime _birthDate;

    public Person(string name, string surname, DateTime birthDate)
    {
        _name = name ?? string.Empty;
        _surname = surname ?? string.Empty;
        _birthDate = birthDate;
    }

    public Person()
        : this("Іван", "Коваль", new DateTime(2004, 5, 12))
    {
    }

    public string Name
    {
        get => _name;
        set => _name = value ?? string.Empty;
    }

    public string Surname
    {
        get => _surname;
        set => _surname = value ?? string.Empty;
    }

    public DateTime BirthDate
    {
        get => _birthDate;
        set => _birthDate = value;
    }

    public int BirthYear
    {
        get => _birthDate.Year;
        set
        {
            int day = Math.Min(_birthDate.Day, DateTime.DaysInMonth(value, _birthDate.Month));
            _birthDate = new DateTime(value, _birthDate.Month, day);
        }
    }

    public DateTime Date
    {
        get => _birthDate;
        set => _birthDate = value;
    }

    public virtual object DeepCopy()
    {
        return new Person(_name, _surname, _birthDate);
    }

    public int CompareTo(Person? other)
    {
        if (other is null)
            return 1;

        return string.Compare(_surname, other._surname, StringComparison.CurrentCulture);
    }

    public int CompareTo(object? obj)
    {
        if (obj is null)
            return 1;
        if (obj is not Person person)
            throw new ArgumentException("Об'єкт має бути типу Person.", nameof(obj));

        return CompareTo(person);
    }

    public int Compare(Person? x, Person? y)
    {
        if (ReferenceEquals(x, y))
            return 0;
        if (x is null)
            return -1;
        if (y is null)
            return 1;

        return DateTime.Compare(x.BirthDate, y.BirthDate);
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
            return true;

        return obj is Person other &&
               _name == other._name &&
               _surname == other._surname &&
               _birthDate == other._birthDate;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_name, _surname, _birthDate);
    }

    public static bool operator ==(Person? left, Person? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(Person? left, Person? right)
    {
        return !Equals(left, right);
    }

    public override string ToString()
    {
        return $"Ім'я: {_name}, Прізвище: {_surname}, Дата народження: {_birthDate:dd.MM.yyyy}";
    }

    public virtual string ToShortString()
    {
        return $"{_surname} {_name}";
    }
}

namespace Lab3_Variant1;

public class Test
{
    public string Subject { get; set; }
    public bool IsPassed { get; set; }

    public Test(string subject, bool isPassed)
    {
        Subject = subject ?? string.Empty;
        IsPassed = isPassed;
    }

    public Test()
        : this("Невідомий предмет", false)
    {
    }

    public override string ToString()
    {
        return $"Залік -> Предмет: {Subject}, Зараховано: {IsPassed}";
    }

    public override bool Equals(object? obj)
    {
        return obj is Test other &&
               Subject == other.Subject &&
               IsPassed == other.IsPassed;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Subject, IsPassed);
    }
}

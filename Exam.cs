namespace Lab3_Variant1;

public class Exam : IDateAndCopy
{
    public string Subject { get; set; }
    public int Mark { get; set; }
    public DateTime ExamDate { get; set; }

    public DateTime Date
    {
        get => ExamDate;
        set => ExamDate = value;
    }

    public Exam(string subject, int mark, DateTime examDate)
    {
        Subject = subject ?? string.Empty;
        Mark = mark;
        ExamDate = examDate;
    }

    public Exam()
        : this("Невідомий предмет", 0, DateTime.Today)
    {
    }

    public object DeepCopy()
    {
        return new Exam(Subject, Mark, ExamDate);
    }

    public override string ToString()
    {
        return $"Іспит -> Предмет: {Subject}, Оцінка: {Mark}, Дата: {ExamDate:dd.MM.yyyy}";
    }

    public override bool Equals(object? obj)
    {
        return obj is Exam other &&
               Subject == other.Subject &&
               Mark == other.Mark &&
               ExamDate == other.ExamDate;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Subject, Mark, ExamDate);
    }
}

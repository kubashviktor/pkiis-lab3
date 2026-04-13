namespace Lab3_Variant1;

public class StudentAverageMarkComparer : IComparer<Student>
{
    public int Compare(Student? x, Student? y)
    {
        if (ReferenceEquals(x, y))
            return 0;
        if (x is null)
            return -1;
        if (y is null)
            return 1;

        return x.AverageMark.CompareTo(y.AverageMark);
    }
}

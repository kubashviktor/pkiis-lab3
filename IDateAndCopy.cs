namespace Lab3_Variant1;

public interface IDateAndCopy
{
    DateTime Date { get; set; }
    object DeepCopy();
}

public class Name
{
    public string Value { get; private set; }
    public int Length { get; private set; }

    public Name(string name, int length)
    {
        Value = name;
        Length = length;
    }
}
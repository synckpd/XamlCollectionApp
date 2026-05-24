namespace MyLibrary.Navigation;

public sealed class Parameter
{
    public Parameter()
    {
    }

    public Parameter(string key, object? value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        Key = key;
        Value = value;
    }

    public string Key { get; set; } = string.Empty;

    public object? Value { get; set; }
}

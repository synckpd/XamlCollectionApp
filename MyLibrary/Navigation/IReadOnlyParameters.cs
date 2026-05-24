namespace MyLibrary.Navigation;

public interface IReadOnlyParameters : IEnumerable<KeyValuePair<string, object?>>
{
    int Count { get; }

    bool ContainsKey(string key);

    bool TryGetValue(string key, out object? value);
}

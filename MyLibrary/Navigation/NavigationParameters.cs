using System.Collections;

namespace MyLibrary.Navigation;

public sealed class NavigationParameters : ParametersBase, INavigationParameters
{
    public int Count => Items.Count;

    public void Add(string key, object? value)
    {
        Parameters.Add(key, value);
    }

    public bool ContainsKey(string key)
    {
        return Parameters.ContainsKey(key);
    }

    public IEnumerator<KeyValuePair<string, object?>> GetEnumerator()
    {
        return Parameters.GetEnumerator();
    }

    public bool TryGetValue(string key, out object? value)
    {
        return Parameters.TryGetValue(key, out value);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

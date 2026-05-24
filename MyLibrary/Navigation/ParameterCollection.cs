using System.Collections;

namespace MyLibrary.Navigation;

public sealed class ParameterCollection : ICollection<Parameter>, IReadOnlyList<Parameter>, IParameters
{
    private readonly List<Parameter> _items = [];
    private readonly Dictionary<string, object?> _dictionary = new(StringComparer.Ordinal);

    public int Count => _items.Count;

    public Parameter this[int index] => Copy(_items[index]);

    bool ICollection<Parameter>.IsReadOnly => false;

    public IEnumerator<Parameter> GetEnumerator()
    {
        foreach (var item in _items)
        {
            yield return Copy(item);
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    void ICollection<Parameter>.Add(Parameter item)
    {
        ArgumentNullException.ThrowIfNull(item);

        AddCore(item.Key, item.Value, nameof(item));
    }

    void ICollection<Parameter>.Clear()
    {
        _items.Clear();
        _dictionary.Clear();
    }

    bool ICollection<Parameter>.Contains(Parameter item)
    {
        if (item is null || string.IsNullOrWhiteSpace(item.Key))
        {
            return false;
        }

        return _dictionary.TryGetValue(item.Key, out var value)
            && Equals(item.Value, value);
    }

    void ICollection<Parameter>.CopyTo(Parameter[] array, int arrayIndex)
    {
        ArgumentNullException.ThrowIfNull(array);

        if (arrayIndex < 0 || arrayIndex > array.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(arrayIndex));
        }

        if (array.Length - arrayIndex < _items.Count)
        {
            throw new ArgumentException(
                "The destination array does not have enough available space.",
                nameof(array));
        }

        foreach (var item in _items)
        {
            array[arrayIndex++] = Copy(item);
        }
    }

    bool ICollection<Parameter>.Remove(Parameter item)
    {
        if (item is null || string.IsNullOrWhiteSpace(item.Key))
        {
            return false;
        }

        if (!_dictionary.TryGetValue(item.Key, out var value) || !Equals(item.Value, value))
        {
            return false;
        }

        _dictionary.Remove(item.Key);

        for (var i = 0; i < _items.Count; i++)
        {
            if (string.Equals(_items[i].Key, item.Key, StringComparison.Ordinal))
            {
                _items.RemoveAt(i);
                break;
            }
        }

        return true;
    }

    void IParameters.Add(string key, object? value)
    {
        AddCore(key, value, nameof(key));
    }

    bool IReadOnlyParameters.ContainsKey(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        return _dictionary.ContainsKey(key);
    }

    bool IReadOnlyParameters.TryGetValue(string key, out object? value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        return _dictionary.TryGetValue(key, out value);
    }

    IEnumerator<KeyValuePair<string, object?>> IEnumerable<KeyValuePair<string, object?>>.GetEnumerator()
    {
        foreach (var item in _items)
        {
            yield return new KeyValuePair<string, object?>(item.Key, item.Value);
        }
    }

    private void AddCore(string key, object? value, string paramName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        if (_dictionary.ContainsKey(key))
        {
            throw new ArgumentException(
                $"A parameter with the same key already exists.",
                paramName);
        }

        var item = new Parameter(key, value);

        _items.Add(item);
        _dictionary.Add(key, item.Value);
    }

    private int IndexOf(string key)
    {
        for (var i = 0; i < _items.Count; i++)
        {
            if (string.Equals(_items[i].Key, key, StringComparison.Ordinal))
            {
                return i;
            }
        }

        return -1;
    }

    private static Parameter Copy(Parameter source)
    {
        return new Parameter(source.Key, source.Value);
    }
}

namespace MyLibrary.Navigation;

/// <summary>
/// Provides extension methods for reading typed parameter values.
/// </summary>
public static class ParametersExtensions
{
    /// <summary>
    /// Gets the value associated with the specified key.
    /// </summary>
    /// <typeparam name="T">
    /// The expected value type.
    /// </typeparam>
    /// <param name="parameters">
    /// The parameter collection.
    /// </param>
    /// <param name="key">
    /// The key of the parameter to get.
    /// </param>
    /// <returns>
    /// The value associated with the specified key.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="parameters"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="key"/> is empty or consists only of white-space characters.
    /// </exception>
    /// <exception cref="KeyNotFoundException">
    /// The specified key was not found.
    /// </exception>
    /// <exception cref="InvalidCastException">
    /// The value associated with the specified key cannot be assigned to <typeparamref name="T"/>.
    /// </exception>
    public static T GetValue<T>(this IReadOnlyParameters parameters, string key)
    {
        ArgumentNullException.ThrowIfNull(parameters);

        if (!parameters.TryGetValue(key, out var rawValue))
        {
            throw new KeyNotFoundException($"The parameter with the key '{key}' was not found.");
        }

        if (TryCast(rawValue, out T? value))
        {
            return value!;
        }

        throw CreateInvalidCastException<T>(key, rawValue);
    }

    /// <summary>
    /// Gets the value associated with the specified key, or the default value of <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">
    /// The expected value type.
    /// </typeparam>
    /// <param name="parameters">
    /// The parameter collection.
    /// </param>
    /// <param name="key">
    /// The key of the parameter to get.
    /// </param>
    /// <returns>
    /// The value associated with the specified key, or the default value of <typeparamref name="T"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="parameters"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="key"/> is empty or consists only of white-space characters.
    /// </exception>
    public static T? GetValueOrDefault<T>(this IReadOnlyParameters parameters, string key)
    {
        ArgumentNullException.ThrowIfNull(parameters);

        if (!parameters.TryGetValue(key, out var rawValue))
        {
            return default;
        }

        return TryCast(rawValue, out T? value)
            ? value
            : default;
    }

    /// <summary>
    /// Tries to get the value associated with the specified key.
    /// </summary>
    /// <typeparam name="T">
    /// The expected value type.
    /// </typeparam>
    /// <param name="parameters">
    /// The parameter collection.
    /// </param>
    /// <param name="key">
    /// The key of the parameter to get.
    /// </param>
    /// <param name="value">
    /// When this method returns <see langword="true"/>, contains the value associated with the specified key;
    /// otherwise, the default value of <typeparamref name="T"/>.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the key was found and the value can be assigned to <typeparamref name="T"/>;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="parameters"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="key"/> is empty or consists only of white-space characters.
    /// </exception>
    public static bool TryGetValue<T>(this IReadOnlyParameters parameters, string key, out T? value)
    {
        ArgumentNullException.ThrowIfNull(parameters);

        if (!parameters.TryGetValue(key, out var rawValue))
        {
            value = default;
            return false;
        }

        return TryCast(rawValue, out value);
    }

    private static bool TryCast<T>(object? rawValue, out T? value)
    {
        if (rawValue is null)
        {
            value = default;
            return default(T) is null;
        }

        if (rawValue is T typedValue)
        {
            value = typedValue;
            return true;
        }

        value = default;
        return false;
    }

    private static InvalidCastException CreateInvalidCastException<T>(string key, object? rawValue)
    {
        var sourceType = rawValue?.GetType().FullName ?? "<null>";
        var targetType = typeof(T).FullName ?? typeof(T).Name;

        return new InvalidCastException(
            $"The parameter with the key '{key}' is of type '{sourceType}' and cannot be assigned to type '{targetType}'.");
    }
}

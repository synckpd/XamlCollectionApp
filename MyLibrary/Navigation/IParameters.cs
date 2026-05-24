namespace MyLibrary.Navigation;

public interface IParameters : IReadOnlyParameters
{
    void Add(string key, object? value);
}

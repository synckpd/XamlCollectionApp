namespace MyLibrary.Navigation;

public abstract class ParametersBase
{
    public ParameterCollection Items { get; } = new();

    protected IParameters Parameters => Items;
}

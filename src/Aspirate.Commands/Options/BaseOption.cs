namespace Aspirate.Commands.Options;

public abstract class BaseOption<T> : Option<T>, IBaseOption
{
    public abstract bool IsSecret { get; }

    private readonly string _envName;
    private readonly T _defaultValue;

    protected BaseOption(string name, string envName, T defaultValue, params string[] aliases)
        : base(name, aliases)
    {
        _envName = envName;
        _defaultValue = defaultValue;
        DefaultValueFactory = _ => GetOptionDefault(envName, defaultValue)();
    }

    public T GetOptionDefault() => GetOptionDefault(_envName, _defaultValue)();
    object? IBaseOption.GetOptionDefault() => GetOptionDefault();

    private static Func<TReturnValue> GetOptionDefault<TReturnValue>(string envVarName, TReturnValue defaultValue) =>
        () =>
        {
            var envValue = Environment.GetEnvironmentVariable(envVarName);
            if (envValue == null)
            {
                return defaultValue;
            }
            try
            {
                return (TReturnValue)Convert.ChangeType(envValue, typeof(TReturnValue));
            }
            catch (Exception)
            {
                return defaultValue;
            }
        };
}

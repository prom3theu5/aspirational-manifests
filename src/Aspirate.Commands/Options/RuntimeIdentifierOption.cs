namespace Aspirate.Commands.Options;

public sealed class RuntimeIdentifierOption : BaseOption<string?>
{
    private RuntimeIdentifierOption() : base(nameof(IBuildOptions.RuntimeIdentifier), "ASPIRATE_RUNTIME_IDENTIFIER", null, "--runtime-identifier")
    {
        Description = "The Custom Runtime identifier to use for .net project builds.";
        Arity = ArgumentArity.ExactlyOne;
        Required = false;
    }

    public static RuntimeIdentifierOption Instance { get; } = new();

    public override bool IsSecret => false;
}

namespace Aspirate.Commands.Options;

public sealed class SkipBuildOption : BaseOption<bool?>
{
    private SkipBuildOption() : base(nameof(IGenerateOptions.SkipBuild), "ASPIRATE_SKIP_BUILD", null, "--skip-build")
    {
        Description = "Skips build and Push of containers";
        Arity = ArgumentArity.ZeroOrOne;
        Required = false;
    }
    public static SkipBuildOption Instance { get; } = new();

    public override bool IsSecret => false;
}

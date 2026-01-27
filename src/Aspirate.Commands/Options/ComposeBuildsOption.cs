namespace Aspirate.Commands.Options;

public sealed class ComposeBuildsOption : BaseOption<List<string>?>
{
    private ComposeBuildsOption() : base(nameof(IBuildOptions.ComposeBuilds), "ASPIRATE_COMPOSE_BUILDS", null, "--compose-build")
    {
        Description = "Specify the resource names which will be built by the compose file.";
        Arity = ArgumentArity.ZeroOrMore;
        Required = false;
    }

    public static ComposeBuildsOption Instance { get; } = new();

    public override bool IsSecret => false;
}

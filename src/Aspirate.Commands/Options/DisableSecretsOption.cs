namespace Aspirate.Commands.Options;

public sealed class DisableSecretsOption : BaseOption<bool?>
{
    private static readonly string[] _aliases = ["--disable-secrets"];

    private DisableSecretsOption() : base(nameof(ICommandOptions.DisableSecrets), "ASPIRATE_DISABLE_SECRETS", null, _aliases)
    {
        Description = "Disables Secret Support";
        Arity = ArgumentArity.ZeroOrOne;
        Required = false;
    }

    public static DisableSecretsOption Instance { get; } = new();

    public override bool IsSecret => false;
}

namespace Aspirate.Commands.Options;

public sealed class ReplaceSecretsOption : BaseOption<bool?>
{
    private ReplaceSecretsOption() : base(nameof(ISecretState.ReplaceSecrets), "ASPIRATE_REPLACE_SECRETS", null, "--replace-secrets")
    {
        Description = "Replace all secrets and inputs.";
        Arity = ArgumentArity.ZeroOrOne;
        Required = false;
    }

    public static ReplaceSecretsOption Instance { get; } = new();

    public override bool IsSecret => false;
}

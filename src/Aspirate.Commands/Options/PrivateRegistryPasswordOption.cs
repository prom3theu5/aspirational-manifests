namespace Aspirate.Commands.Options;

public sealed class PrivateRegistryPasswordOption : BaseOption<string?>
{
    private PrivateRegistryPasswordOption() : base(nameof(IPrivateRegistryCredentialsOptions.PrivateRegistryPassword), "ASPIRATE_PRIVATE_REGISTRY_PASSWORD", null, "--private-registry-password")
    {
        Description = "The Private Registry password.";
        Arity = ArgumentArity.ExactlyOne;
        Required = false;
    }

    public static PrivateRegistryPasswordOption Instance { get; } = new();

    public override bool IsSecret => true;
}

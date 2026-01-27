namespace Aspirate.Commands.Options;

public sealed class PrivateRegistryUsernameOption : BaseOption<string?>
{
    private PrivateRegistryUsernameOption() : base(nameof(IPrivateRegistryCredentialsOptions.PrivateRegistryUsername), "ASPIRATE_PRIVATE_REGISTRY_USERNAME", null, "--private-registry-username")
    {
        Description = "The Private Registry username.";
        Arity = ArgumentArity.ExactlyOne;
        Required = false;
    }

    public static PrivateRegistryUsernameOption Instance { get; } = new();

    public override bool IsSecret => false;
}

namespace Aspirate.Commands.Options;

public sealed class PrivateRegistryUrlOption : BaseOption<string?>
{

    private PrivateRegistryUrlOption() : base(nameof(IPrivateRegistryCredentialsOptions.PrivateRegistryUrl), "ASPIRATE_PRIVATE_REGISTRY_URL", null, "--private-registry-url")
    {
        Description = "The Private Registry url.";
        Arity = ArgumentArity.ExactlyOne;
        Required = false;
    }

    public static PrivateRegistryUrlOption Instance { get; } = new();

    public override bool IsSecret => false;
}

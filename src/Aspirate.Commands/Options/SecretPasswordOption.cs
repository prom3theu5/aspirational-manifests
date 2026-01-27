namespace Aspirate.Commands.Options;

public sealed class SecretPasswordOption : BaseOption<string?>
{
    private SecretPasswordOption() : base(nameof(ICommandOptions.SecretPassword), "ASPIRATE_SECRET_PASSWORD", null, "--secret-password")
    {
        Description = "The Secret Password to use";
        Arity = ArgumentArity.ExactlyOne;
        Required = false;
    }
    public static SecretPasswordOption Instance { get; } = new();
    public override bool IsSecret => true;
}

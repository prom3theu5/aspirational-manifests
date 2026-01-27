namespace Aspirate.Commands.Options;

public sealed class ContainerBuilderOption : BaseOption<string>
{
    private ContainerBuilderOption() : base(nameof(IContainerOptions.ContainerBuilder), "ASPIRATE_CONTAINER_BUILDER", "docker", "--container-builder")
    {
        Description = "The Container Builder: can be 'docker' or 'podman'. The default is 'docker'";
        Arity = ArgumentArity.ExactlyOne;
        Required = false;
        Validators.Add(ValidateFormat);
    }

    public static ContainerBuilderOption Instance { get; } = new();

    public override bool IsSecret => false;

    private static void ValidateFormat(OptionResult optionResult)
    {
        var value = optionResult.GetValueOrDefault<string>() ?? throw new ArgumentException("--container-builder cannot be null.");
        if (!ContainerBuilder.TryFromValue(value.ToLower(), out _))
        {
            var errorBuilder = new StringBuilder();
            errorBuilder.Append("--container-builder must be one of: '");
            errorBuilder.AppendJoin("', '", ContainerBuilder.List.Select(x => x.Value));
            errorBuilder.Append("' and not quoted.");

            throw new ArgumentException(errorBuilder.ToString());
        }
    }
}

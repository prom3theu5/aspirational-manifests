using Aspirate.Commands.Options;

namespace Aspirate.Cli;

internal class AspirateCli : RootCommand
{
    internal static void WelcomeMessage()
    {
        if (ShouldSkipLogo())
        {
            return;
        }

        AnsiConsole.WriteLine();
        AnsiConsole.Write(new FigletText("Aspir8").Color(Color.HotPink));
        AnsiConsole.MarkupLine("[bold lime]Handle deployments of a .NET Aspire AppHost[/]");
        AnsiConsole.WriteLine();
    }

    public static void UseDefaultMasking(Command command)
    {
        var processedOptions = new HashSet<Option>();
        ApplyMaskingRecursive(command, processedOptions);
    }

    private static void ApplyMaskingRecursive(Command command, HashSet<Option> processedOptions)
    {
        // Apply masking to current command
        ApplyMaskingToCommand(command, processedOptions);

        // Recursively apply to all subcommands
        foreach (var subcommand in command.Subcommands)
        {
            ApplyMaskingRecursive(subcommand, processedOptions);
        }
    }

    private static void ApplyMaskingToCommand(Command command, HashSet<Option> processedOptions)
    {
        var secretOptions = command.Options
            .OfType<IBaseOption>()
            .Where(x => x.IsSecret)
            .Cast<Option>()
            .Where(o => !processedOptions.Contains(o))
            .ToArray();

        foreach (var option in secretOptions)
        {
            processedOptions.Add(option);

            var secretOption = (IBaseOption)option;
            var maskedValue = new MaskedValue(secretOption.GetOptionDefault()?.ToString()).ToString();

            // Remove any existing [default: ...] patterns from description
            var description = option.Description ?? string.Empty;
            var cleanDescription = System.Text.RegularExpressions.Regex.Replace(
                description,
                @"\s*\[default:.*?\]",
                string.Empty
            ).TrimEnd();

            // Add our masked default
            option.Description = $"{cleanDescription} [default: {maskedValue}]";

            // Use reflection to access the internal Argument property and clear its default
            var argumentProperty = option.GetType().GetProperty("Argument",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance);

            if (argumentProperty?.GetValue(option) is Argument argument)
            {
                // Try to access DefaultValueFactory on the Argument
                var factoryProperty = argument.GetType().GetProperty("DefaultValueFactory");
                if (factoryProperty?.CanWrite == true)
                {
                    factoryProperty.SetValue(argument, null);
                }
            }
        }
    }

    private static bool ShouldSkipLogo()
    {
        var appDataFolder = GetAppDataFolder();
        var skipLogoFile = Path.Combine(appDataFolder, AspirateLiterals.LogoDisabledFile);
        var skipLogo = Environment.GetEnvironmentVariable("ASPIRATE_NO_LOGO");

        return !string.IsNullOrEmpty(skipLogo) || File.Exists(skipLogoFile);
    }

    private static string GetAppDataFolder()
    {
        var appDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), AspirateLiterals.AppDataFolder);

        if (!Directory.Exists(appDataFolder))
        {
            Directory.CreateDirectory(appDataFolder);
        }

        return appDataFolder;
    }

    public AspirateCli()
    {
        Subcommands.Add(new InitCommand());
        Subcommands.Add(new RunCommand());
        Subcommands.Add(new StopCommand());
        Subcommands.Add(new GenerateCommand());
        Subcommands.Add(new BuildCommand());
        Subcommands.Add(new ApplyCommand());
        Subcommands.Add(new DestroyCommand());
        Subcommands.Add(new SettingsCommand());
    }
}

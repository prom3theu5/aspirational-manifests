using System.CommandLine.Help;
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
        var secretBaseOptions = command.Options
            .OfType<IBaseOption>()
            .Where(x => x.IsSecret)
            .ToArray();

        foreach (var secretBaseOption in secretBaseOptions)
        {
            AddDefaultMaskingForOption(secretBaseOption);
        }
    }

    private static void AddDefaultMaskingForOption(IBaseOption baseOption)
    {
        var option = (Option)baseOption;
        option.Description = $"{option.Description} (default: {new MaskedValue(baseOption.GetOptionDefault()?.ToString())})";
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

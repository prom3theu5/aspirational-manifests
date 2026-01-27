AspirateCli.WelcomeMessage();

var rootCommand = new AspirateCli();
rootCommand.ConfigureServices(services => services.RegisterAspirateEssential());
AspirateCli.UseDefaultMasking(rootCommand);

return await rootCommand.Parse(args).InvokeAsync();

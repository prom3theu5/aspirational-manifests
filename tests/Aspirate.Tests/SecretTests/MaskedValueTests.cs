using System.CommandLine;
using System.CommandLine.Help;
using System.Text;
using Aspirate.Cli;

namespace Aspirate.Tests.SecretTests;

public class MaskedValueTests
{
    [Theory]
    [InlineData("password", "********")]
    [InlineData("LongPasswordTest", "Lo************st")]
    [InlineData("5230", "****")]
    [InlineData("523", "***")]
    [InlineData("52", "**")]
    [InlineData("5", "*")]
    [InlineData("", "")]
    [InlineData(null, "")]
    public void MaskedValue_ShouldMaskString(string? value, string expectedMaskedString)
    {
        // Arrange
        var maskedValue = new MaskedValue(value);

        // Act
        var actualMaskedString = maskedValue.ToString();

        // Assert
        Assert.Equal(expectedMaskedString, actualMaskedString);
    }

    [Theory]
    [InlineData("password", "********")]
    [InlineData("LongPasswordTest", "Lo************st")]
    [InlineData("5230", "****")]
    public void HelpBuilder_ShouldEmitMaskedString(string? value, string expectedMaskedString)
    {
        // Arrange
        var expectedDefaultArgument = FormatDefaultArgument(expectedMaskedString);
        var unexpectedSecretDefaultArgument = FormatDefaultArgument(value);
        Environment.SetEnvironmentVariable("ASPIRATE_SECRET_PASSWORD", value);
        var cli = new AspirateCli();
        AspirateCli.UseDefaultMasking(cli);
        var textOut = new StringBuilder();
        using var writer = new StringWriter(textOut);

        // Act
        var parseResult = cli.Parse(["generate", "--help"]);
        var invocationConfig = new InvocationConfiguration
        {
            Output = writer,
            Error = writer
        };
        parseResult.Invoke(invocationConfig);
        writer.Flush();
        var actualHelpOutput = textOut.ToString();

        // DEBUG: Print the actual output
        Console.WriteLine("=== ACTUAL HELP OUTPUT ===");
        Console.WriteLine(actualHelpOutput);
        Console.WriteLine("=== END OUTPUT ===");
        Console.WriteLine($"Looking for: '{expectedDefaultArgument}'");
        Console.WriteLine($"Should NOT contain: '{unexpectedSecretDefaultArgument}'");

        // Assert
        Assert.Contains(expectedDefaultArgument, actualHelpOutput);
        Assert.DoesNotContain(unexpectedSecretDefaultArgument, actualHelpOutput);
    }

    private static string FormatDefaultArgument(string defaultArgument) => $"[default: {defaultArgument}]";
}

using System.ComponentModel;
using Spectre.Console;
using Spectre.Console.Cli;
using Typo;

var app = new CommandApp<TypoCommand>();
app.Configure(config => config.SetApplicationName("typo"));
return app.Run(args);

[Description("Generate typos by rearranging letters within words.")]
sealed class TypoCommand : Command<TypoCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        [CommandArgument(0, "[TEXT]")]
        [Description("Quoted text to scramble. Use -- before text starting with a dash, or pipe text in.")]
        public string? Text { get; init; }

        [CommandOption("-l|--level <LEVEL>")]
        [Description("Light, Medium, or Heavy. Defaults to Heavy.")]
        public TypoLevel? Level { get; init; }

        [CommandOption("-s|--seed <SEED>")]
        [Description("Integer seed for repeatable output.")]
        public int? Seed { get; init; }

        public override ValidationResult Validate() =>
            Level is { } level && !Enum.IsDefined(level)
                ? ValidationResult.Error("Choose Light, Medium, or Heavy for --level.")
                : ValidationResult.Success();
    }

    public override ValidationResult Validate(CommandContext context, Settings settings)
    {
        var remaining = context.Remaining.Raw;
        return remaining.Count > 1 || (remaining.Count == 1 && settings.Text is not null)
            ? ValidationResult.Error("Pass the text as a single quoted argument.")
            : ValidationResult.Success();
    }

    public override int Execute(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        var text = settings.Text ?? context.Remaining.Raw.SingleOrDefault();
        var level = settings.Level ?? TypoLevel.Heavy;

        if (text is null && Console.IsInputRedirected)
        {
            text = Console.In.ReadToEnd();
        }

        if (text is null)
        {
            var promptConsole = AnsiConsole.Create(new AnsiConsoleSettings
            {
                Out = new AnsiConsoleOutput(Console.Error)
            });
            text = promptConsole.Prompt(new TextPrompt<string>("Enter text to scramble:"));
            if (settings.Level is null)
            {
                level = promptConsole.Prompt(new SelectionPrompt<TypoLevel>()
                    .Title("How many typos?")
                    .AddChoices(TypoLevel.Heavy, TypoLevel.Medium, TypoLevel.Light)
                    .DefaultValue(TypoLevel.Heavy)
                    .UseConverter(choice => choice switch
                    {
                        TypoLevel.Light => "Light · Swap neighboring letters in about 35% of eligible words",
                        TypoLevel.Medium => "Medium · Scramble inside about 75% of eligible words when possible",
                        _ => "Heavy · Scramble every word with at least two different letters"
                    }));
            }
        }

        var random = settings.Seed is { } seed ? new Random(seed) : Random.Shared;
        var output = WordScrambler.Scramble(text, level, random);
        Console.Write(output);
        if (!Console.IsOutputRedirected && !output.EndsWith('\n'))
        {
            Console.WriteLine();
        }

        return 0;
    }
}

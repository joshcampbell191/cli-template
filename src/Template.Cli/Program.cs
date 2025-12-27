using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Template.Cli;
using Template.Cli.Interaction;
using Template.Cli.Utils;
using Spectre.Console;
using System.CommandLine;
using RootCommand = Template.Cli.Commands.RootCommand;

public class Program
{
    private static async Task<IHost> BuildApplicationAsync(string[] args)
    {
        // Check for --non-interactive flag early
        var nonInteractive = args?.Any(a => a == "--non-interactive") ?? false;

        var settings = new HostApplicationBuilderSettings
        {
            Configuration = new ConfigurationManager()
        };
        settings.Configuration.AddEnvironmentVariables();

        var builder = Host.CreateEmptyApplicationBuilder(settings);

        var debugMode = args?.Any(a => a == "--debug" || a == "-d") ?? false;

        // Shared services.
        builder.Services.AddSingleton(_ => BuildCliExecutionContext(debugMode));
        builder.Services.AddSingleton(BuildAnsiConsole);
        builder.Services.AddSingleton<ICliHostEnvironment>(provider =>
        {
            var configuration = provider.GetRequiredService<IConfiguration>();
            return new CliHostEnvironment(configuration, nonInteractive);
        });
        AddInteractionServices(builder);

        // Commands
        builder.Services.AddTransient<RootCommand>();

        var app = builder.Build();
        return app;
    }

    private static CliExecutionContext BuildCliExecutionContext(bool debugMode)
    {
        var workingDirectory = new DirectoryInfo(Environment.CurrentDirectory);
        return new CliExecutionContext(workingDirectory, debugMode);
    }

    private static IAnsiConsole BuildAnsiConsole(IServiceProvider serviceProvider)
    {
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();
        var isPlayground = CliHostEnvironment.IsPlaygroundMode(configuration);

        var settings = new AnsiConsoleSettings()
        {
            Ansi = isPlayground ? AnsiSupport.Yes : AnsiSupport.Detect,
            Interactive = isPlayground ? InteractionSupport.Yes : InteractionSupport.Detect,
            ColorSystem = isPlayground ? ColorSystemSupport.Standard : ColorSystemSupport.Detect,
        };

        if (isPlayground)
        {
            // Enrichers interfere with interactive playground experience so
            // this suppresses the default enrichers so that the CLI experience
            // is more like what we would get in an interactive experience.
            settings.Enrichment.UseDefaultEnrichers = false;
        }

        var ansiConsole = AnsiConsole.Create(settings);
        return ansiConsole;
    }

    public static async Task<int> Main(string[] args)
    {
        using var app = await BuildApplicationAsync(args);

        await app.StartAsync().ConfigureAwait(false);

        var rootCommand = app.Services.GetRequiredService<RootCommand>();
        var invokeConfig = new InvocationConfiguration()
        {
            ProcessTerminationTimeout = TimeSpan.FromSeconds(2),
            EnableDefaultExceptionHandler = true
        };

        var exitCode = await rootCommand.Parse(args).InvokeAsync(invokeConfig);

        await app.StopAsync().ConfigureAwait(false);

        return exitCode;
    }

    private static void AddInteractionServices(HostApplicationBuilder builder)
    {
        builder.Services.AddSingleton<IInteractionService>(provider =>
        {
            var ansiConsole = provider.GetRequiredService<IAnsiConsole>();
            var executionContext = provider.GetRequiredService<CliExecutionContext>();
            var hostEnvironment = provider.GetRequiredService<ICliHostEnvironment>();
            return new ConsoleInteractionService(ansiConsole, executionContext, hostEnvironment);
        });
    }
}


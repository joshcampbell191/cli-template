using Template.Cli.Utils;
using Spectre.Console;

namespace Template.Cli.Interaction;

internal class ConsoleInteractionService : IInteractionService
{
    private static readonly Style s_exitCodeMessageStyle = new Style(foreground: Color.RoyalBlue1, background: null, decoration: Decoration.None);
    private static readonly Style s_infoMessageStyle = new Style(foreground: Color.Green, background: null, decoration: Decoration.None);
    private static readonly Style s_waitingMessageStyle = new Style(foreground: Color.Yellow, background: null, decoration: Decoration.None);
    private static readonly Style s_errorMessageStyle = new Style(foreground: Color.Red, background: null, decoration: Decoration.Bold);

    private readonly IAnsiConsole _ansiConsole;
    private readonly CliExecutionContext _executionContext;
    private readonly ICliHostEnvironment _hostEnvironment;

    public ConsoleInteractionService(IAnsiConsole ansiConsole, CliExecutionContext executionContext, ICliHostEnvironment hostEnvironment)
    {
        ArgumentNullException.ThrowIfNull(ansiConsole);
        ArgumentNullException.ThrowIfNull(executionContext);
        ArgumentNullException.ThrowIfNull(hostEnvironment);
        _ansiConsole = ansiConsole;
        _executionContext = executionContext;
        _hostEnvironment = hostEnvironment;
    }

    public async Task<T> ShowStatusAsync<T>(string statusText, Func<Task<T>> action)
    {
        // In debug mode or non-interactive environments, avoid interactive progress as it conflicts with debug logging
        if (_executionContext.DebugMode || !_hostEnvironment.SupportsInteractiveOutput)
        {
            DisplaySubtleMessage(statusText);
            return await action();
        }

        return await _ansiConsole.Status()
            .Spinner(Spinner.Known.Dots3)
            .StartAsync(statusText, (context) => action());
    }

    public void ShowStatus(string statusText, Action action)
    {
        // In debug mode or non-interactive environments, avoid interactive progress as it conflicts with debug logging
        if (_executionContext.DebugMode || !_hostEnvironment.SupportsInteractiveOutput)
        {
            DisplaySubtleMessage(statusText);
            action();
            return;
        }

        _ansiConsole.Status()
            .Spinner(Spinner.Known.Dots3)
            .Start(statusText, (context) => action());
    }

    public void DisplayError(string errorMessage)
    {
        DisplayMessage("cross_mark", $"[red bold]{errorMessage.EscapeMarkup()}[/]");
    }

    public void DisplayMessage(string emoji, string message)
    {
        _ansiConsole.MarkupLine($":{emoji}:  {message}");
    }

    public void DisplayPlainText(string message)
    {
        _ansiConsole.WriteLine(message);
    }

    public void DisplayMarkdown(string markdown)
    {
        var spectreMarkup = MarkdownToSpectreConverter.ConvertToSpectre(markdown);
        _ansiConsole.MarkupLine(spectreMarkup);
    }

    public void WriteConsoleLog(string message, int? lineNumber = null, string? type = null, bool isErrorMessage = false)
    {
        var style = isErrorMessage ? s_errorMessageStyle
            : type switch
            {
                "waiting" => s_waitingMessageStyle,
                "running" => s_infoMessageStyle,
                "exitCode" => s_exitCodeMessageStyle,
                "failedToStart" => s_errorMessageStyle,
                _ => s_infoMessageStyle
            };

        var prefix = lineNumber.HasValue ? $"#{lineNumber.Value}: " : "";
        _ansiConsole.WriteLine($"{prefix}{message}", style);
    }

    public void DisplaySuccess(string message)
    {
        DisplayMessage("check_mark", message);
    }

    public void DisplayLines(IEnumerable<(string Stream, string Line)> lines)
    {
        foreach (var (stream, line) in lines)
        {
            if (stream == "stdout")
            {
                _ansiConsole.MarkupLineInterpolated($"{line.EscapeMarkup()}");
            }
            else
            {
                _ansiConsole.MarkupLineInterpolated($"[red]{line.EscapeMarkup()}[/]");
            }
        }
    }

    public void DisplayCancellationMessage()
    {
        _ansiConsole.WriteLine();
        DisplayMessage("stop_sign", $"[teal bold]Stopping Template CLI[/]");
    }

    public void DisplaySubtleMessage(string message, bool escapeMarkup = true)
    {
        var displayMessage = escapeMarkup ? message.EscapeMarkup() : message;
        _ansiConsole.MarkupLine($"[dim]{displayMessage}[/]");
    }

    public void DisplayEmptyLine()
    {
        _ansiConsole.WriteLine();
    }
}

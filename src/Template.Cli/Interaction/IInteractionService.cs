namespace Template.Cli.Interaction;

internal interface IInteractionService
{
    Task<T> ShowStatusAsync<T>(string statusText, Func<Task<T>> action);
    void ShowStatus(string statusText, Action action);
    void DisplayError(string errorMessage);
    void DisplayMessage(string emoji, string message);
    void DisplayPlainText(string text);
    void DisplayMarkdown(string markdown);
    void DisplaySuccess(string message);
    void DisplaySubtleMessage(string message, bool escapeMarkup = true);
    void DisplayLines(IEnumerable<(string Stream, string Line)> lines);
    void DisplayCancellationMessage();
    void DisplayEmptyLine();

    void WriteConsoleLog(string message, int? lineNumber = null, string? type = null, bool isErrorMessage = false);
}

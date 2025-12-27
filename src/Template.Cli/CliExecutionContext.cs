using System.CommandLine;

namespace Template.Cli;

internal sealed class CliExecutionContext(DirectoryInfo workingDirectory, bool debugMode = false)
{
    public DirectoryInfo WorkingDirectory { get; } = workingDirectory;
    public bool DebugMode { get; } = debugMode;

    private Command? _command;

    /// <summary>
    /// Gets or sets the currently executing command. Setting this property also signals the CommandSelected task.
    /// </summary>
    public Command? Command
    {
        get => _command;
        set
        {
            _command = value;
            if (value is not null)
            {
                CommandSelected.TrySetResult(value);
            }
        }
    }

    /// <summary>
    /// TaskCompletionSource that is completed when a command is selected and set on this context.
    /// </summary>
    public TaskCompletionSource<Command> CommandSelected { get; } = new();
}

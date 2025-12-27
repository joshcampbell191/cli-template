using Template.Cli.Interaction;
using System.CommandLine;
using BaseRootCommand = System.CommandLine.RootCommand;

namespace Template.Cli.Commands;

internal class RootCommand : BaseRootCommand
{
    private readonly IInteractionService _interactionService;

    public RootCommand(IInteractionService interactionService) : base("Template CLI")
    {
        ArgumentNullException.ThrowIfNull(interactionService);

        _interactionService = interactionService;

        SetAction(async (parseResult, cancellationToken) =>
        {
            var exitCode = await ExecuteAsync(parseResult, cancellationToken);
            return exitCode;
        });
    }

    private Task<int> ExecuteAsync(ParseResult parseResult, CancellationToken cancellationToken)
    {
        return ExecuteAsync(cancellationToken);
    }

    private async Task<int> ExecuteAsync(CancellationToken cancellationToken)
    {
        return ExitCodeConstants.Success;
    }
}

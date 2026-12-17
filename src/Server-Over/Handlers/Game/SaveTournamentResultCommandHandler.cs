using Mediator;
using nue.protocol.exvs;

namespace ServerOver.Handlers.Game;

public record SaveTournamentResultCommand(Request Request) : IRequest<Response>;

public class SaveTournamentResultCommandHandler : IRequestHandler<SaveTournamentResultCommand, Response>
{
    public ValueTask<Response> Handle(SaveTournamentResultCommand request, CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(new Response
        {
            Type = request.Request.Type,
            RequestId = request.Request.RequestId,
            Error = Error.Success,
            save_tournament_result = new()
        });
    }
}
using Mediator;
using nue.protocol.exvs;
using ServerOver.Persistence;

namespace ServerOver.Handlers.Game.Tournament;

public record StartTournamentCommand(Request Request) : IRequest<Response>;

public class StartTournamentCommandHandler(ILogger<StartTournamentCommandHandler> logger, ServerDbContext context) : IRequestHandler<StartTournamentCommand, Response>
{
    public ValueTask<Response> Handle(StartTournamentCommand query, CancellationToken cancellationToken)
    {
        var request = query.Request;
        
        var response = new Response
        {
            Type = request.Type,
            RequestId = request.RequestId,
            Error = Error.Success,
            start_tournament = new()
            {
                TournamentId = 1
            }
        };
        
        return ValueTask.FromResult(response);
    }
}
using Mediator;
using nue.protocol.exvs;

namespace ServerOver.Handlers.Game;

public record PingCommand(Request Request) : IRequest<Response>;

public class PingCommandHandler : IRequestHandler<PingCommand, Response>
{
    public ValueTask<Response> Handle(PingCommand request, CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(new Response
        {
            Type = request.Request.Type,
            RequestId = request.Request.RequestId,
            Error = Error.Success,
            ping = new()
            {
                GameServer = true,
                AcidServer = true,
                MatchmakingServer = true,
                ResponseAt = (ulong)DateTimeOffset.Now.ToUnixTimeSeconds()
            }
        });
    }
}
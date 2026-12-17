using Mediator;
using nue.protocol.mms;

namespace ServerOver.Handlers.Match;

public record MatchPingCommand(Request Request) : IRequest<Response>;

public class MatchPingCommandHandler : IRequestHandler<MatchPingCommand, Response>
{
    public ValueTask<Response> Handle(MatchPingCommand request, CancellationToken cancellationToken)
    {
        var response = new Response
        {
            Type = request.Request.Type,
            RequestId = request.Request.RequestId,
            Code = ErrorCode.Success,
            ping = new()
        };

        return ValueTask.FromResult(response);
    }
}
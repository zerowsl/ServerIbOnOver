using Mediator;
using nue.protocol.exvs;

namespace ServerOver.Handlers.Game;

public record CheckTimeQuery(Request Request) : IRequest<Response>;

public class CheckTimeQueryHandler : IRequestHandler<CheckTimeQuery, Response>
{
    public ValueTask<Response> Handle(CheckTimeQuery request, CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(new Response
        {
            Type = request.Request.Type,
            RequestId = request.Request.RequestId,
            Error = Error.Success,
            check_time = new()
            {
                At = (ulong)DateTimeOffset.Now.ToUnixTimeSeconds()
            }
        });
    }
}
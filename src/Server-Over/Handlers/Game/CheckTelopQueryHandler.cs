using Mediator;
using nue.protocol.exvs;

namespace ServerOver.Handlers.Game;

public record CheckTelopQuery(Request Request) : IRequest<Response>;

public class CheckTelopQueryHandler : IRequestHandler<CheckTelopQuery, Response>
{
    public ValueTask<Response> Handle(CheckTelopQuery request, CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(new Response
        {
            Type = request.Request.Type,
            RequestId = request.Request.RequestId,
            Error = Error.Success,
            check_telop = new()
            {
                Telop1Id = 1
            }
        });
    }
}
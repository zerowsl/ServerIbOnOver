using Mediator;
using nue.protocol.exvs;

namespace ServerOver.Handlers.Game;

public record CheckResourceDataQuery(Request Request) : IRequest<Response>;

public class CheckResourceDataQueryHandler : IRequestHandler<CheckResourceDataQuery, Response>
{
    public ValueTask<Response> Handle(CheckResourceDataQuery request, CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(new Response
        {
            Type = request.Request.Type,
            RequestId = request.Request.RequestId,
            Error = Error.Success,
            check_resource_data = new()
        });
    }
}
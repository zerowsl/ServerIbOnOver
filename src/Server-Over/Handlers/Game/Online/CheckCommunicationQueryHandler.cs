using Mediator;
using nue.protocol.exvs;
using ServerOver.Persistence;

namespace ServerOver.Handlers.Game.Online;

public record CheckCommunicationQuery(Request Request) : IRequest<Response>;

public class CheckCommunicationQueryHandler(ILogger<CheckCommunicationQueryHandler> logger, ServerDbContext context) : IRequestHandler<CheckCommunicationQuery, Response>
{
    public ValueTask<Response> Handle(CheckCommunicationQuery request, CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(new Response
        {
            Type = request.Request.Type,
            RequestId = request.Request.RequestId,
            Error = Error.Success,
            check_communication = new()
        });
    }
}
using Mediator;
using nue.protocol.exvs;

namespace ServerOver.Handlers.Game;

public record LoadBlackListQuery(Request Request) : IRequest<Response>;

public class LoadBlackListQueryHandler : IRequestHandler<LoadBlackListQuery, Response>
{
    public ValueTask<Response> Handle(LoadBlackListQuery request, CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(new Response
        {
            Type = request.Request.Type,
            RequestId = request.Request.RequestId,
            Error = Error.Success,
            load_black_list = new()
            {
                ThresholdDelayedRtt = 300,
                DelayPermitCondition = 300,
                DelayRestrictCondition = 300,
                MaxBlacklistNum = 1,
                ThresholdDelayedFrame = 5
            }
        });
    }
}
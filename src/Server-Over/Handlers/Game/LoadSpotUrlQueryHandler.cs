using Mediator;
using nue.protocol.exvs;

namespace ServerOver.Handlers.Game;

public record LoadSpotUrlQuery(Request Request) : IRequest<Response>;

public class LoadSpotUrlQueryHandler : IRequestHandler<LoadSpotUrlQuery, Response>
{
    public ValueTask<Response> Handle(LoadSpotUrlQuery request, CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(new Response
        {
            Type = request.Request.Type,
            RequestId = request.Request.RequestId,
            Error = Error.Success,
            load_spot_url = new()
            {
                Url = "https://w.atwiki.jp/exvs2infiniteboost",
                Qrcode = "https://w.atwiki.jp/exvs2infiniteboost"
            }
        });
    }
}

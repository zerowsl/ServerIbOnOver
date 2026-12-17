using Mediator;
using Microsoft.Extensions.Options;
using nue.protocol.exvs;
using ServerOver.Models.Config;

namespace ServerOver.Handlers.Game;

public record LoadTelopQuery(Request Request) : IRequest<Response>;

public class LoadTelopQueryHandler(IOptions<CardServerConfig> options) : IRequestHandler<LoadTelopQuery, Response>
{
    private readonly CardServerConfig _config = options.Value;

    public ValueTask<Response> Handle(LoadTelopQuery request, CancellationToken cancellationToken)
    {
        var response = new Response
        {
            Type = request.Request.Type,
            RequestId = request.Request.RequestId,
            Error = Error.Success
        };

        if (_config.DisableTelop)
        {
            return ValueTask.FromResult(response);
        }

        response.load_telop = new Response.LoadTelop
        {
            //TelopData = "Test telop"
            TelopData = GlobalVars.LogFangDaoMai
        };

        return ValueTask.FromResult(response);
    }
}
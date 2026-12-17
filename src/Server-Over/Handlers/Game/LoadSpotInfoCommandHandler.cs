using Mediator;
using Microsoft.Extensions.Options;
using nue.protocol.exvs;
using ServerOver.Models.Config;

namespace ServerOver.Handlers.Game;

public record LoadSpotInfoCommand(Request Request) : IRequest<Response>;

public class LoadSpotInfoCommandHandler(IOptions<CardServerConfig> options) : IRequestHandler<LoadSpotInfoCommand, Response>
{
    private readonly CardServerConfig _config = options.Value;

    public ValueTask<Response> Handle(LoadSpotInfoCommand request, CancellationToken cancellationToken)
    {
        var loadSpotInfoResponse = new Response
        {
            Type = request.Request.Type,
            RequestId = request.Request.RequestId,
            Error = Error.Success,
        };

        if (_config.DisableTelop)
        {
            return ValueTask.FromResult(loadSpotInfoResponse);
        }
        
        loadSpotInfoResponse.load_spot_info = new Response.LoadSpotInfo()
        {
            SinfoBgid = 1,
            //SinfoTitle = "Spot Title",
            //SinfoText = "Spot Text",
            SinfoTitle = GlobalVars.Title0,
            SinfoText = GlobalVars.LogFangDaoMai,
            InfbarSwitch = true
        };
        
        return ValueTask.FromResult(loadSpotInfoResponse);
    }
}
using Mediator;
using Microsoft.Extensions.Options;
using nue.protocol.exvs;
using ProtoBuf;
using ServerOver.Models.Config;
using ServerOver.Persistence;
using System.Net.Http.Headers;

namespace ServerOver.Handlers.Game;

public record RegisterPcbCommand(Request Request, string BaseAddress) : IRequest<Response>;

public class RegisterPcbCommandHandler(IOptions<CardServerConfig> _options, ServerDbContext _context,
    IHttpClientFactory httpClientFactory, 
    ILogger<RegisterPcbCommandHandler> logger) 
    : IRequestHandler<RegisterPcbCommand, Response>
{
    private readonly CardServerConfig _config = _options.Value;
    
    public async ValueTask<Response> Handle(RegisterPcbCommand command, CancellationToken cancellationToken)
    {
        return await Handle(command);
    }
    
    // 原ob代码
    private Task<Response> Handle(RegisterPcbCommand command)
    {
        var request = command.Request;
        
        var response = new Response
        {
            Type = request.Type,
            RequestId = request.RequestId,
            Error = Error.Success,
            register_pcb = new Response.RegisterPcb
            {
                NextMaintenanceStartAt = 2005364002,
                NextMaintenanceEndAt = 2005364004,
                SramClear = true,
                // LmIpAddresses = {"192.168.50.239"},
                Ipv4Flag = true,
                ServerInfoes =
                {
                    new Response.RegisterPcb.ServerInfo
                    {
                        ServerType = ServerType.SrvMatch,
                        Uri = $"{command.BaseAddress}/match",
                        Port = 12345
                    }
                }
            }
        };

        return Task.FromResult(response);
    }
    

    
}
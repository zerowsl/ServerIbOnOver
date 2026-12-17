using Mediator;
using nue.protocol.exvs;
using ServerOver.Persistence;

namespace ServerOver.Handlers.Game;

public record SaveChargeCommand(Request Request) : IRequest<Response>;

public class SaveChargeCommandHandler(ServerDbContext context) : IRequestHandler<SaveChargeCommand, Response>
{
    public ValueTask<Response> Handle(SaveChargeCommand request, CancellationToken cancellationToken)
    {
        var response = new Response
        {
            Type = request.Request.Type,
            RequestId = request.Request.RequestId,
            Error = Error.Success,
        };
        
        return ValueTask.FromResult(response);
    }
}
using Mediator;
using nue.protocol.exvs;

namespace ServerOver.Handlers.Game;

public record RegisterRoomCommand(Request Request) : IRequest<Response>;

public class RegisterRoomCommandHandler : IRequestHandler<RegisterRoomCommand, Response>
{
    public ValueTask<Response> Handle(RegisterRoomCommand request, CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(new Response
        {
            Type = request.Request.Type,
            RequestId = request.Request.RequestId,
            Error = Error.Success,
            register_room = new() { Status = 0 }
        });
    }
}
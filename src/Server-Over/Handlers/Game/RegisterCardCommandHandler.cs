using Mediator;
using nue.protocol.exvs;
using ServerOver.Persistence;

namespace ServerOver.Handlers.Game;

public record RegisterCardCommand(Request Request) : IRequest<Response>;

public class RegisterCardCommandHandler(ILogger<RegisterCardCommandHandler> logger, ServerDbContext context) : IRequestHandler<RegisterCardCommand, Response>
{
    public ValueTask<Response> Handle(RegisterCardCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var registerCardRequest = request.register_card;
        
        var response = new Response
        {
            Type = request.Type,
            RequestId = request.RequestId,
            Error = Error.Success
        };
        
        var cardProfile = context.CardProfiles
            .FirstOrDefault(x => x.AccessCode == registerCardRequest.AccessCode && x.SessionId == registerCardRequest.SessionId);

        if (cardProfile == null)
        {
            return ValueTask.FromResult(response);
        }

        var pilotId = cardProfile.Id;
        
        cardProfile.IsNewCard = false;

        var playerProfile = context.PlayerProfileDbSet
            .First(x => x.CardProfile == cardProfile);

        playerProfile.ExTutorialDispFlag = true;
        
        context.SaveChanges();
        
        response.register_card = new Response.RegisterCard
        {
            SessionId = registerCardRequest.SessionId,
            AccessCode = registerCardRequest.AccessCode,
            AcidError = AcidError.AcidNoUse,
            IsRegistered = true,
            PilotId = Convert.ToUInt32(pilotId)
        };
        
        return ValueTask.FromResult(response);
    }
}
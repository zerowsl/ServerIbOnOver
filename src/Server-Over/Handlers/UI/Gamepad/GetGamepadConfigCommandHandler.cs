using Mediator;
using Microsoft.EntityFrameworkCore;
using ServerOver.Mapper.Card.Setting;
using ServerOver.Persistence;
using WebUIOver.Shared.Dto.Common;
using WebUIOver.Shared.Exception;

namespace ServerOver.Handlers.UI.Gamepad;

public record GetGamepadConfigCommand(string AccessCode, string ChipId) : IRequest<GamepadConfig>;

public class GetGamepadConfigCommandHandler : IRequestHandler<GetGamepadConfigCommand, GamepadConfig>
{
    private readonly ServerDbContext _context;
    
    public GetGamepadConfigCommandHandler(ServerDbContext context)
    {
        _context = context;
    }
    
    public ValueTask<GamepadConfig> Handle(GetGamepadConfigCommand request, CancellationToken cancellationToken)
    {
        var cardProfile = _context.CardProfiles
            .Include(x => x.GamepadSetting)
            .Include(x => x.PlayerProfile)
            .FirstOrDefault(x => x.AccessCode == request.AccessCode && x.ChipId == request.ChipId);

        if (cardProfile is null)
        {
            throw new InvalidCardDataException("Card Profile is invalid");
        }

        var r = cardProfile.GamepadSetting.ToGamepadConfig();
        r.GamePadStyle = cardProfile.PlayerProfile.GamePadStyle;
        r.CommandDispConfig = cardProfile.PlayerProfile.CommandDispConfig;

        return ValueTask.FromResult(r);
    }
}
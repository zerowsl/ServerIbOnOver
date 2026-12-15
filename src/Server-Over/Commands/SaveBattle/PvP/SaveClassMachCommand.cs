using nue.protocol.exvs;
using ServerOver.Context.Battle;
using ServerOver.Handlers.Game;
using ServerOver.Models.Cards;
using ServerOver.Models.Cards.Battle;
using ServerOver.Models.Config;
using ServerOver.Persistence;

namespace ServerOver.Commands.SaveBattle.PvP;

public class SaveClassMatchCommand(ServerDbContext context, CardServerConfig config, ILogger? logger) 
    : ISaveBattleDataCommand
{
    public void Save(CardProfile cardProfile, BattleResultContext battleResultContext)
    {
        var onlineDomain = battleResultContext.OnlineBattleDomain;
        var result = onlineDomain.class_match_result;
        if (onlineDomain.OnlineMatchingMode != OnlineMatchingMode.OmmClass || result == null)
        {
            return;
        }
        if (config.CustomConfigs?.ClassMatchG?.EnableRate != true)
        {
            return;
        }
    }
}
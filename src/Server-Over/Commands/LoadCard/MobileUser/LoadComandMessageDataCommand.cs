using nue.protocol.exvs;
using ServerOver.Mapper.Card.Message;
using ServerOver.Models.Cards;
using ServerOver.Persistence;

namespace ServerOver.Commands.LoadCard.MobileUser;

public class LoadComandMessageDataCommand(ServerDbContext context) : BaseLoadCard2Command
{
    public override void Fill(CardProfile cardProfile, Response2.LoadCard.MobileUserGroup mobileUserGroup)
    {
        var messageSetting = context.MessageSettingDbSet.First(x => x.CardProfile == cardProfile);
        mobileUserGroup.MuteFlag = messageSetting.AllowReceiveMessage;
        mobileUserGroup.MessagePosition = (CommandMessagePostion)messageSetting.MessagePosition;
        mobileUserGroup.command_message_auto_flag = messageSetting.AutoCommandMessage;

        var cmdMsgs = context.ComandMessageDataDbSet.Where(x => x.MessageSettingId == messageSetting.MessageSettingId).ToArray();
        if (cmdMsgs.Length < 1)
        {
            mobileUserGroup.SoloCommandMessages = new();
            mobileUserGroup.TeamCommandMessages = new();
            mobileUserGroup.InstantTeamCommandMessages = new();
            return;
        }
        var msg0 = cmdMsgs.FirstOrDefault(x => x.Type == 0);
        if (msg0 != null)
        {
            var data = msg0.ToCommandMessageData();
            mobileUserGroup.SoloCommandMessages = data;
            mobileUserGroup.TeamCommandMessages = data;
            mobileUserGroup.InstantTeamCommandMessages = data;
        }
        else
        {
            mobileUserGroup.SoloCommandMessages = cmdMsgs.FirstOrDefault(x => x.Type == 1)?.ToCommandMessageData() ?? new();
            mobileUserGroup.TeamCommandMessages = cmdMsgs.FirstOrDefault(x => x.Type == 2)?.ToCommandMessageData() ?? new();
            mobileUserGroup.InstantTeamCommandMessages = cmdMsgs.FirstOrDefault(x => x.Type == 3)?.ToCommandMessageData() ?? new();
        }
    }


}
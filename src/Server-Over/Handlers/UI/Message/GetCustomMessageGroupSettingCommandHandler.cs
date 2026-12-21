using Mediator;
using ServerOver.Persistence;
using WebUIOver.Shared.Dto.Enum;
using WebUIOver.Shared.Dto.Message;
using WebUIOver.Shared.Exception;

namespace ServerOver.Handlers.UI.Message;

public record GetCustomMessageGroupSettingCommand(string AccessCode, string ChipId) : IRequest<CustomMessageGroupSetting>;

public class GetCustomMessageGroupSettingCommandHandler(ServerDbContext context) : IRequestHandler<GetCustomMessageGroupSettingCommand, CustomMessageGroupSetting>
{
    public ValueTask<CustomMessageGroupSetting> Handle(GetCustomMessageGroupSettingCommand request, CancellationToken cancellationToken)
    {
        var cardProfile = context.CardProfiles
            .FirstOrDefault(x => x.AccessCode == request.AccessCode && x.ChipId == request.ChipId);

        if (cardProfile is null)
        {
            throw new InvalidCardDataException("Card Profile is invalid");
        }

        var messageSetting = context.MessageSettingDbSet
            .First(x => x.CardProfile == cardProfile);

        #region ob
        //var openingMessage = context.OpeningMessageDbSet
        //    .First(x => x.MessageSetting == messageSetting);

        //var playingMessage = context.PlayingMessageDbSet
        //    .First(x => x.MessageSetting == messageSetting);

        //var resultMessage = context.ResultMessageDbSet
        //    .First(x => x.MessageSetting == messageSetting);

        //var onlineShuffleOpeningMessage = context.OnlineShuffleOpeningMessageDbSet
        //    .First(x => x.MessageSetting == messageSetting);

        //var onlineShufflePlayingMessage = context.OnlineShufflePlayingMessageDbSet
        //    .First(x => x.MessageSetting == messageSetting);

        //var onlineShuffleResultMessage = context.OnlineShuffleResultMessageDbSet
        //    .First(x => x.MessageSetting == messageSetting);

        //var customMessageGroupSetting = new CustomMessageGroupSetting
        //{
        //    MessagePosition = (MessagePosition) messageSetting.MessagePosition,
        //    AllowReceiveMessage = messageSetting.AllowReceiveMessage,
        //    StartGroup = CreateCustomMessageGroup(openingMessage, 
        //        Command.StartUp, Command.StartDown, 
        //        Command.StartLeft, Command.StartRight),
        //    InBattleGroup = CreateCustomMessageGroup(playingMessage, 
        //        Command.Up, Command.Down, 
        //        Command.Left, Command.Right),
        //    ResultGroup = CreateCustomMessageGroup(resultMessage, 
        //        Command.ResultUp, Command.ResultDown, 
        //        Command.ResultLeft, Command.ResultRight),
        //    OnlineShuffleStartGroup = CreateCustomMessageGroup(onlineShuffleOpeningMessage, 
        //        Command.StartUp, Command.StartDown, 
        //        Command.StartLeft, Command.StartRight),
        //    OnlineShuffleInBattleGroup = CreateCustomMessageGroup(onlineShufflePlayingMessage, 
        //        Command.Up, Command.Down, 
        //        Command.Left, Command.Right),
        //    OnlineShuffleResultGroup = CreateCustomMessageGroup(onlineShuffleResultMessage, 
        //        Command.ResultUp, Command.ResultDown, 
        //        Command.ResultLeft, Command.ResultRight)
        //};
        #endregion ob

        var customMessageGroupSetting = new CustomMessageGroupSetting
        {
            MessagePosition = (MessagePosition)messageSetting.MessagePosition,
            AllowReceiveMessage = messageSetting.AllowReceiveMessage,
            AutoCommandMessage = false
        };

        var cmdMsgs = context.ComandMessageDataDbSet.Where(x => x.MessageSettingId == messageSetting.MessageSettingId).ToArray();
        foreach (var msg in cmdMsgs)
        {
            if (msg.Type == 0) customMessageGroupSetting.AllGroup = Create(msg);
            if (msg.Type == 1) customMessageGroupSetting.SoloGroup = Create(msg);
            if (msg.Type == 2) customMessageGroupSetting.TeamGroup = Create(msg);
            if (msg.Type == 3) customMessageGroupSetting.InstantTeamGroup = Create(msg);
        }

        return ValueTask.FromResult(customMessageGroupSetting);
    }

    static CustomMessageGroup Create(Models.Cards.Message.ComandMessageData message)
    {
        return new() 
        {
            StartMessage = CreateDefaultCustomMessage(message.StartMessageText, message.StartMessageId, Command.Start),
            UpMessage = CreateDefaultCustomMessage(message.UpMessageText, message.UpMessageId, Command.Up),
            DownMessage = CreateDefaultCustomMessage(message.DownMessageText, message.DownMessageId, Command.Down),
            LeftMessage = CreateDefaultCustomMessage(message.LeftMessageText, message.LeftMessageId, Command.Left),
            RightMessage = CreateDefaultCustomMessage(message.RightMessageText, message.RightMessageId, Command.Right),
            EndMessage = CreateDefaultCustomMessage(message.EndMessageText, message.EndMessageId, Command.End),
        };
    }

    //static CustomMessageGroup CreateCustomMessageGroup(Models.Cards.Message.Message message, 
    //    Command upDirection,
    //    Command downDirection,
    //    Command leftDirection,
    //    Command rightDirection)
    //{
    //    return new CustomMessageGroup
    //    {
    //        UpMessage = CreateDefaultCustomMessage(message.TopMessageText, message.TopUniqueMessageId, upDirection),
    //        DownMessage = CreateDefaultCustomMessage(message.DownMessageText, message.DownUniqueMessageId, downDirection),
    //        LeftMessage = CreateDefaultCustomMessage(message.LeftMessageText, message.LeftUniqueMessageId, leftDirection),
    //        RightMessage = CreateDefaultCustomMessage(message.RightMessageText, message.RightUniqueMessageId, rightDirection)
    //    };
    //}
    
    static CustomMessage CreateDefaultCustomMessage(string messageText, uint uniqueMessageId, Command command)
    {
        return new CustomMessage
        {
            Command = command,
            MessageText = messageText,
            UniqueMessageId = uniqueMessageId
        };
    }
}
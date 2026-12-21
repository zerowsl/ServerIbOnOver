using Mediator;
using Microsoft.Extensions.Options;
using ServerOver.Models.Config;
using ServerOver.Persistence;
using WebUIOver.Shared.Dto.Message;
using WebUIOver.Shared.Dto.Request;
using WebUIOver.Shared.Dto.Response;
using WebUIOver.Shared.Exception;

namespace ServerOver.Handlers.UI.Message;

public record UpsertCustomMessagesCommand(UpsertCustomMessagesRequest Request) : IRequest<BasicResponse>;

public class UpsertCustomMessagesCommandHandler(ServerDbContext context, IOptions<CardServerConfig> options) : IRequestHandler<UpsertCustomMessagesCommand, BasicResponse>
{
    private readonly CustomConfigs _customConfigs = options.Value.CustomConfigs;

    public ValueTask<BasicResponse> Handle(UpsertCustomMessagesCommand request, CancellationToken cancellationToken)
    {
        var updateRequest = request.Request;
        
        var cardProfile = context.CardProfiles
            .FirstOrDefault(x => x.AccessCode == updateRequest.AccessCode && x.ChipId == updateRequest.ChipId);

        if (cardProfile is null)
        {
            throw new InvalidCardDataException("Card Profile is invalid");
        }
        
        var requestMessageSetting = updateRequest.MessageSetting;

        var playerMessageSetting = context.MessageSettingDbSet
            .First(x => x.CardProfile == cardProfile);

        playerMessageSetting.MessagePosition = (uint) requestMessageSetting.MessagePosition;
        playerMessageSetting.AllowReceiveMessage = requestMessageSetting.AllowReceiveMessage;
        //playerMessageSetting.AutoCommandMessage = requestMessageSetting.AutoCommandMessage;
        playerMessageSetting.AutoCommandMessage = false;

        #region ob
        //var openingMessage = context.OpeningMessageDbSet
        //    .First(x => x.MessageSetting == playerMessageSetting);

        //var playingMessage = context.PlayingMessageDbSet
        //    .First(x => x.MessageSetting == playerMessageSetting);

        //var resultMessage = context.ResultMessageDbSet
        //    .First(x => x.MessageSetting == playerMessageSetting);

        //var onlineShuffleOpeningMessage = context.OnlineShuffleOpeningMessageDbSet
        //    .First(x => x.MessageSetting == playerMessageSetting);

        //var onlineShufflePlayingMessage = context.OnlineShufflePlayingMessageDbSet
        //    .First(x => x.MessageSetting == playerMessageSetting);

        //var onlineShuffleResultMessage = context.OnlineShuffleResultMessageDbSet
        //    .First(x => x.MessageSetting == playerMessageSetting);

        //UpsertCommandMessageGroup(requestMessageSetting.StartGroup, openingMessage);
        //UpsertCommandMessageGroup(requestMessageSetting.InBattleGroup, playingMessage);
        //UpsertCommandMessageGroup(requestMessageSetting.ResultGroup, resultMessage);
        //UpsertCommandMessageGroup(requestMessageSetting.OnlineShuffleStartGroup, onlineShuffleOpeningMessage);
        //UpsertCommandMessageGroup(requestMessageSetting.OnlineShuffleInBattleGroup, onlineShufflePlayingMessage);
        //UpsertCommandMessageGroup(requestMessageSetting.OnlineShuffleResultGroup, onlineShuffleResultMessage);
        #endregion ob

        if (_customConfigs.EabEditCommandMesaageData is uint c && c == 1)
        {
            var cmdMsgs = context.ComandMessageDataDbSet.Where(x => x.MessageSettingId == playerMessageSetting.MessageSettingId).ToArray();
            var m0 = cmdMsgs.FirstOrDefault(x => x.Type == 0);
            UpsertCommandMessageGroup(requestMessageSetting.AllGroup, ref m0!);
            m0.MessageSettingId = playerMessageSetting.MessageSettingId;
            m0.Type = 0;
            context.ComandMessageDataDbSet.RemoveRange([.. cmdMsgs.Where(x => x.Type != 0)]);
            AddOrUpdate(context, m0);
        }
        else if (c == 3)
        {
            var cmdMsgs = context.ComandMessageDataDbSet.Where(x => x.MessageSettingId == playerMessageSetting.MessageSettingId).ToArray();
            var m1 = cmdMsgs.FirstOrDefault(x => x.Type == 1);
            UpsertCommandMessageGroup(requestMessageSetting.SoloGroup, ref m1!);
            m1.MessageSettingId = playerMessageSetting.MessageSettingId;
            m1.Type = 1;
            var m2 = cmdMsgs.FirstOrDefault(x => x.Type == 2);
            UpsertCommandMessageGroup(requestMessageSetting.TeamGroup, ref m2!);
            m2.MessageSettingId = playerMessageSetting.MessageSettingId;
            m2.Type = 2;
            var m3 = cmdMsgs.FirstOrDefault(x => x.Type == 3);
            UpsertCommandMessageGroup(requestMessageSetting.InstantTeamGroup, ref m3!);
            m3.MessageSettingId = playerMessageSetting.MessageSettingId;
            m3.Type = 3;
            context.ComandMessageDataDbSet.RemoveRange([.. cmdMsgs.Where(x => x.Type == 0)]);
            AddOrUpdate(context, m1);
            AddOrUpdate(context, m2);
            AddOrUpdate(context, m3);
        }

        context.SaveChanges();

        return ValueTask.FromResult(new BasicResponse
        {
            Success = true
        });
    }

    //static void UpsertCommandMessageGroup(CustomMessageGroup customMessageGroup, Models.Cards.Message.Message destinationMessage)
    //{
    //    destinationMessage.TopMessageText = customMessageGroup.UpMessage.MessageText;
    //    destinationMessage.TopUniqueMessageId = customMessageGroup.UpMessage.UniqueMessageId;
    //    
    //    destinationMessage.DownMessageText = customMessageGroup.DownMessage.MessageText;
    //    destinationMessage.DownUniqueMessageId = customMessageGroup.DownMessage.UniqueMessageId;
    //    
    //    destinationMessage.LeftMessageText = customMessageGroup.LeftMessage.MessageText;
    //    destinationMessage.LeftUniqueMessageId = customMessageGroup.LeftMessage.UniqueMessageId;
    //    
    //    destinationMessage.RightMessageText = customMessageGroup.RightMessage.MessageText;
    //    destinationMessage.RightUniqueMessageId = customMessageGroup.RightMessage.UniqueMessageId;
    //}

    static void UpsertCommandMessageGroup(CustomMessageGroup customMessageGroup, ref Models.Cards.Message.ComandMessageData destinationMessage)
    {
        destinationMessage ??= new() { CreateTime = DateTime.Now };
        destinationMessage.StartMessageId = customMessageGroup.StartMessage.UniqueMessageId;
        destinationMessage.StartMessageText = customMessageGroup.StartMessage.MessageText;
        destinationMessage.UpMessageText = customMessageGroup.UpMessage.MessageText;
        destinationMessage.UpMessageId = customMessageGroup.UpMessage.UniqueMessageId;
        destinationMessage.DownMessageText = customMessageGroup.DownMessage.MessageText;
        destinationMessage.DownMessageId = customMessageGroup.DownMessage.UniqueMessageId;
        destinationMessage.LeftMessageText = customMessageGroup.LeftMessage.MessageText;
        destinationMessage.LeftMessageId = customMessageGroup.LeftMessage.UniqueMessageId;
        destinationMessage.RightMessageText = customMessageGroup.RightMessage.MessageText;
        destinationMessage.RightMessageId = customMessageGroup.RightMessage.UniqueMessageId;
        destinationMessage.EndMessageId = customMessageGroup.EndMessage.UniqueMessageId;
        destinationMessage.EndMessageText = customMessageGroup.EndMessage.MessageText;
    }

    static void AddOrUpdate(ServerDbContext context, Models.Cards.Message.ComandMessageData m)
    {
        if (m.Id <= 0) context.ComandMessageDataDbSet.Add(m);
        else context.ComandMessageDataDbSet.Update(m);
    }
}
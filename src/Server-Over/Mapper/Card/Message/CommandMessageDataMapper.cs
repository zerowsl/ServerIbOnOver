using Riok.Mapperly.Abstractions;
using ServerOver.Models.Cards.Message;
using Response2 = nue.protocol.exvs.Response2;

namespace ServerOver.Mapper.Card.Message;

[Mapper]
public static partial class QuickStartGroupMapper
{
    public static partial Response2.LoadCard.MobileUserGroup.CommandMessageData ToCommandMessageData(this ComandMessageData m);
}
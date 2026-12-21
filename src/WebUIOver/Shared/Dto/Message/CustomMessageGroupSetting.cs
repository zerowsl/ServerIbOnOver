using WebUIOver.Shared.Dto.Enum;

namespace WebUIOver.Shared.Dto.Message;

public class CustomMessageGroupSetting
{
    public MessagePosition MessagePosition { get; set; } = MessagePosition.Center;
    public bool AllowReceiveMessage { get; set; } = true;
    public bool AutoCommandMessage { get; set; } = false;

    [Obsolete("ob")]
    public CustomMessageGroup StartGroup { get; set; } = new();
    [Obsolete("ob")]
    public CustomMessageGroup InBattleGroup { get; set; } = new();
    [Obsolete("ob")]
    public CustomMessageGroup ResultGroup { get; set; } = new();
    [Obsolete("ob")]
    public CustomMessageGroup OnlineShuffleStartGroup { get; set; } = new();
    [Obsolete("ob")]
    public CustomMessageGroup OnlineShuffleInBattleGroup { get; set; } = new();
    [Obsolete("ob")]
    public CustomMessageGroup OnlineShuffleResultGroup { get; set; } = new();

    public CustomMessageGroup AllGroup { get; set; } = new();
    public CustomMessageGroup SoloGroup { get; set; } = new();
    public CustomMessageGroup TeamGroup { get; set; } = new();
    public CustomMessageGroup InstantTeamGroup { get; set; } = new();
}
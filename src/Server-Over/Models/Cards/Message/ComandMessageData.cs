using Microsoft.EntityFrameworkCore;
using ServerOver.Models.Cards.Settings;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServerOver.Models.Cards.Message;

[Table("djyx_ib_command_message_data")]
[Index(nameof(Id))]
[Index(nameof(MessageSettingId))]
public class ComandMessageData : BaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; }
    
    [Required]
    public int MessageSettingId { get; set; }
    
    // 0=all_the_same; 1=solo; 2=team; 3=instant_team;
    public uint Type { get; set; } = 0;
    
    public string StartMessageText { get; set; } = string.Empty;
    
    [Required]
    public uint StartMessageId { get; set; } = 0;
    
    public string UpMessageText { get; set; } = string.Empty;
    
    [Required]
    public uint UpMessageId { get; set; } = 0;
    
    public string DownMessageText { get; set; } = string.Empty;
    
    [Required]
    public uint DownMessageId { get; set; } = 0;
    
    public string LeftMessageText { get; set; } = string.Empty;
    
    [Required]
    public uint LeftMessageId { get; set; } = 0;
    
    public string RightMessageText { get; set; } = string.Empty;
    
    [Required]
    public uint RightMessageId { get; set; } = 0;
    
    public string EndMessageText { get; set; } = string.Empty;
    
    [Required]
    public uint EndMessageId { get; set; } = 0;
}
using System.Text.Json;

namespace ServerOver.Models.Config;

public class MatchServerConfig
{
    public const string MATCH_SERVER_SECTION = "MatchServerConfig";
    
    //public bool DisableTelop { get; set; } = false;
    //public uint MaxReplaySaveSlotPerPlayer { get; set; }

    public GameConfigurations GameConfigurations { get; set; } = new();

    public CustomConfigs CustomConfigs { get; set; } = new();

    public override string ToString()
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
        };
        var jsonString = JsonSerializer.Serialize(this, options);
        return jsonString;
    }
}
using ServerOver.Models.Config;

namespace ServerOver;

internal static partial class GlobalVars
{
	internal const string Version = "1.2.5";
    internal const string Title0 = $"ServerIbOnOver.Match v{Version}";
    internal const string Title = $"ServerIbOnOver.Match v{Version} - 自由软件,免费使用,提防倒卖,小心受骗";
	internal const string LogFangDaoMai = "自由软件,免费使用,提防倒卖,小心受骗 !!!";
		
	internal static uint PatternId { get; private set; } = 0;
	internal static string AdminTk { get; private set; } = default!;

	internal static void Init(IConfiguration configuration, MatchServerConfig config)
	{
		PatternId = 0u;
		AdminTk = configuration["AdminTk"]?.ToString() ?? string.Empty;
    }
}

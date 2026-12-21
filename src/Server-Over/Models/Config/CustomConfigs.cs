namespace ServerOver.Models.Config;

public sealed class CustomConfigs
{
    public int MaxFavouriteMs { get; set; } = 12;
    public uint PLvBoostPointBonus { get; set; }
    public float GpBoostRate { get; set; }

    public bool RecordCpusToBattleHistory { get; set; }
    public bool ClearUpTooMuchBattleHistory { get; set; }

    public uint[]? p36_stages { get; set; } = null;
	
	public bool EabTriadCpuShowSelectOptions { get; set; } = false;
	public bool EabTriadGroup { get; set; } = false;
    public uint EabEditCommandMesaageData { get; set; }
	
	public bool ShowNewCardTip { get; set; }
    public bool EnableForceToSoloWhenSaveQuickStartInfoIfGameModeIs7 { get; set; } = false;
    
    public ClassMatchGConfigs ClassMatchG { get; set; } = new();

    public RoomConfigs? Room { get; set; }

    public RemoteCardServerConfigs RemoteCardServerConfigs { get; set; } = new();
    public LocalMatchingConfigs LocalMatchingConfigs { get; set; } = new();

    public sealed class ClassMatchGConfigs
    {
        public bool EnableRate { get; set; } = false;

        public uint ConstantRate { get; set; } = 10;
        public uint WinScoreCoefficient { get; set; } = 25000;
        public uint InitialRate { get; set; } = 1500;

        public uint RateDiff { get; set; }
        
        public GConfigs CustomSolo { get; set; } = new();
        public GConfigs CustomTeam { get; set; } = new();
        
        public GradeLevelsGroup[] GradeLevels { get; set; } = [];
        
        public sealed class GConfigs
        {
            public uint ClassId { get; set; }
            public uint GradeId { get; set; }
            public bool EnableRndNumOnExx { get; set; } = true;
        }
        
        public sealed class GradeLevelsGroup
        {
            public uint C { get; set; } = 1;
            public uint Level { get; set; }
            public uint Start { get; set; }
            public uint? End { get; set; }
        }
    }
    
    public sealed class RoomConfigs
    {
        public bool Enable { get; set; } = false;

        public string Code { get; set; } = "";
        public uint TagType { get; set; }
        public uint MatchingType { get; set; }
        public uint MatchingAttribute { get; set; } = 0;
        public uint[] SelectableMsIds { get; set; } = [];
        public bool IsSelectableMsCostLte2000 { get; set; }
        public uint RuleType { get; set; } = 0;
        public bool RevengeFlag { get; set; }
        public uint Timer { get; set; } = 0;
        public uint WorldId => MatchingType == 1 ? 1013u : 1014u;
        public uint FesRuleType { get; set; } = 0;
        public OnCompeConfigs? OnCompe { get; set; }
        
        public sealed class OnCompeConfigs
        {
            public bool Enable { get; set; }
            public bool EnableSettlement { get; set; }
            public uint rank_threshold_a { get; set; }
            public uint rank_threshold_s { get; set; }
        }
    }
}
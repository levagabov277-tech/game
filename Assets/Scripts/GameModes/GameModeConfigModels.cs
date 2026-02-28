using System;

namespace Project.GameModes
{
    [Serializable]
    public class GameModeConfig
    {
        public GameModeDefinition[] Modes;
    }

    [Serializable]
    public class GameModeDefinition
    {
        public string Id;
        public string DisplayName;
        public int RoundTimeSeconds;
        public int MaxRounds;
    }
}

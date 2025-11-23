namespace GameHall
{
    /// <summary>
    /// 游戏状态枚举，适用于所有游戏
    /// </summary>
    public enum GameState
    {
        Stopped,   // 游戏未开始状态
        Running,   // 游戏运行中
        Paused     // 游戏暂停中
    }
}
namespace GameHall
{
    /// <summary>
    /// UI层级枚举，数值越大层级越高
    /// </summary>
    public enum UILayer
    {
        Background = 0,    // 背景层
        GameHall = 100,    // 游戏大厅层
        Game = 200,        // 游戏层  
        Popup = 300,      // 弹窗层
        Toast = 400        // 提示层（最顶层）
    }
}
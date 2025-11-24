namespace SlidingPuzzle.View
{
    /// <summary>
    /// 滑动拼图游戏视图接口
    /// </summary>
    public interface ITopButtonsView
    {
        /// <summary>
        /// 初始化视图
        /// </summary>
        void InitUI();
        
        /// <summary>
        /// 设置暂停按钮回调
        /// </summary>
        event System.Action OnPauseButtonClicked;
    }
}
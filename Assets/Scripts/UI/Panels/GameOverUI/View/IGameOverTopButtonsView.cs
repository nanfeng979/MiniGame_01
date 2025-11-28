using System;

namespace SlidingPuzzle.View
{
    /// <summary>
    /// 游戏结束页顶部按钮视图接口
    /// </summary>
    public interface IGameOverTopButtonsView
    {
        /// <summary>
        /// 初始化UI
        /// </summary>
        void InitUI();
        
        /// <summary>
        /// 返回大厅按钮点击事件
        /// </summary>
        event Action OnBackToHallButtonClicked;
    }
}

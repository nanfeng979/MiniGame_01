using System;

namespace SlidingPuzzle.View
{
    /// <summary>
    /// 游戏结束页底部按钮视图接口
    /// </summary>
    public interface IGameOverBottomButtonsView
    {
        /// <summary>
        /// 初始化UI
        /// </summary>
        void InitUI();
        
        /// <summary>
        /// 继续游戏按钮点击事件
        /// </summary>
        event Action OnContinueButtonClicked;
    }
}

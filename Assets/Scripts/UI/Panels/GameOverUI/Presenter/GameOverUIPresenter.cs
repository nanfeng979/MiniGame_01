using UnityEngine;
using GameHall.UI;

namespace SlidingPuzzle.Presenter
{
    /// <summary>
    /// 游戏结束页主Presenter - 协调各个子Presenter
    /// </summary>
    public class GameOverUIPresenter : MonoBehaviour
    {
        // 子Presenter
        public GameOverTopButtonsPresenter topButtonsPresenter;
        public GameOverBottomButtonsPresenter bottomButtonsPresenter;
        
        public void InitUI()
        {
            // 初始化子Presenter
            if (topButtonsPresenter != null)
            {
                topButtonsPresenter.Init();
            }
            
            if (bottomButtonsPresenter != null)
            {
                bottomButtonsPresenter.Init();
            }
        }
        
        public void Dispose()
        {
            if (topButtonsPresenter != null)
            {
                topButtonsPresenter.Dispose();
            }
            
            if (bottomButtonsPresenter != null)
            {
                bottomButtonsPresenter.Dispose();
            }
        }
    }
}

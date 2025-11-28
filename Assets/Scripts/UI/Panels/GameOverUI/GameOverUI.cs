using UnityEngine;
using GameHall.UI;
using SlidingPuzzle.Presenter;

namespace SlidingPuzzle.View
{
    /// <summary>
    /// 游戏结束页UI - 继承自DynamicUIBase
    /// </summary>
    [UIPath("GameOverUI")]
    public class GameOverUI : DynamicUIBase
    {
        [SerializeField]
        private GameOverUIPresenter presenter;

        protected override void OnInitUI()
        {
            if (presenter != null)
            {
                presenter.InitUI();
            }
        }
        
        protected override void OnShowUI()
        {
        }
        
        protected override void OnHideUI()
        {
        }
        
        public override void Dispose()
        {
            if (presenter != null)
            {
                presenter.Dispose();
            }
        }
    }
}

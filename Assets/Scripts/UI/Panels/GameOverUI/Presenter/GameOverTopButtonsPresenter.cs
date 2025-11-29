using UnityEngine;
using SlidingPuzzle.View;
using GameHall.UI;
using GameHall;

namespace SlidingPuzzle.Presenter
{
    /// <summary>
    /// 游戏结束页顶部按钮Presenter - 管理返回大厅按钮
    /// </summary>
    public class GameOverTopButtonsPresenter : MonoBehaviour
    {
        [SerializeField]
        private IGameOverTopButtonsView _view;
        
        public void Init()
        {
            _view = GetComponentInChildren<IGameOverTopButtonsView>();
            if (_view != null)
            {
                _view.OnBackToHallButtonClicked += HandleBackToHallButtonClick;
                _view.InitUI();
            }
        }
        
        /// <summary>
        /// 处理返回大厅按钮点击
        /// </summary>
        private void HandleBackToHallButtonClick()
        {
            Debug.Log("返回大厅按钮被点击");
            
            // 关闭结束页UI
            var gameOverUI = GetComponentInParent<GameOverUI>();
            if (gameOverUI != null)
            {
                DynamicUIManager.Instance.CloseUI<GameOverUI>();
            }
            
            UILayerManager.Instance?.HideLayersAbove(UILayer.GameHall);
        }
        
        /// <summary>
        /// 清理资源
        /// </summary>
        public void Dispose()
        {
            if (_view != null)
            {
                _view.OnBackToHallButtonClicked -= HandleBackToHallButtonClick;
            }
        }
    }
}

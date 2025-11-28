using UnityEngine;
using SlidingPuzzle.View;
using GameHall.UI;
using YUEngine.Runtime;

namespace SlidingPuzzle.Presenter
{
    /// <summary>
    /// 游戏结束页底部按钮Presenter - 管理继续游戏按钮
    /// </summary>
    public class GameOverBottomButtonsPresenter : MonoBehaviour
    {
        [SerializeField]
        private IGameOverBottomButtonsView _view;
        
        public void Init()
        {
            _view = GetComponentInChildren<IGameOverBottomButtonsView>();
            if (_view != null)
            {
                _view.OnContinueButtonClicked += HandleContinueButtonClick;
                _view.InitUI();
            }
        }
        
        /// <summary>
        /// 处理继续游戏按钮点击
        /// </summary>
        private void HandleContinueButtonClick()
        {
            Debug.Log("继续游戏按钮被点击");
            
            DynamicUIManager.Instance.CloseUI<GameOverUI>();
            
            YUEvent.Emit("ContinueGame" + "from GameOverUI");
        }
        
        /// <summary>
        /// 清理资源
        /// </summary>
        public void Dispose()
        {
            if (_view != null)
            {
                _view.OnContinueButtonClicked -= HandleContinueButtonClick;
            }
        }
    }
}

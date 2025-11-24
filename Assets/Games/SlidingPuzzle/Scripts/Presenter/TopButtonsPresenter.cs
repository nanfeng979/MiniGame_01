using UnityEngine;
using SlidingPuzzle.View;
using GameHall.UI;
using GameHall;

namespace SlidingPuzzle.Presenter
{
    /// <summary>
    /// 顶部按钮区域Presenter - 管理暂停按钮等顶部UI
    /// </summary>
    public class TopButtonsPresenter : MonoBehaviour
    {
        [SerializeField]
        private ITopButtonsView _view;
        
        public void InitUI()
        {
            _view = GetComponentInChildren<ITopButtonsView>();
            _view.OnPauseButtonClicked += HandlePauseButtonClick;
            _view.InitUI();
        }
        
        /// <summary>
        /// 处理暂停按钮点击
        /// </summary>
        public void HandlePauseButtonClick()
        {
            App.Instance.PauseGame();
            ShowPauseUI();
        }
        
        /// <summary>
        /// 显示暂停UI
        /// </summary>
        private void ShowPauseUI()
        {
            DynamicUIManager.Instance.OpenPopupUI<PauseUI>((pauseUI) =>
            {
                if (pauseUI == null)
                {
                    Debug.LogError("Failed to load PauseUI in TopBarPresenter");
                    return;
                }
            });
        }
        
        /// <summary>
        /// 清理资源
        /// </summary>
        public void Dispose()
        {
            if (_view != null)
            {
                _view.OnPauseButtonClicked -= HandlePauseButtonClick;
            }
        }
    }
}
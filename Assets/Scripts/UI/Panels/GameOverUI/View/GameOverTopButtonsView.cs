using System;
using UnityEngine;
using UnityEngine.UI;

namespace SlidingPuzzle.View
{
    /// <summary>
    /// 游戏结束页顶部按钮视图实现
    /// </summary>
    public class GameOverTopButtonsView : MonoBehaviour, IGameOverTopButtonsView
    {
        [SerializeField] private Button backToHallButton;
        
        public event Action OnBackToHallButtonClicked;
        
        public void InitUI()
        {
            if (backToHallButton != null)
            {
                backToHallButton.onClick.AddListener(HandleBackToHallButtonClick);
            }
        }
        
        private void HandleBackToHallButtonClick()
        {
            OnBackToHallButtonClicked?.Invoke();
        }
        
        private void OnDestroy()
        {
            if (backToHallButton != null)
            {
                backToHallButton.onClick.RemoveListener(HandleBackToHallButtonClick);
            }
        }
    }
}

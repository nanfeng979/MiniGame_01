using System;
using UnityEngine;
using UnityEngine.UI;

namespace SlidingPuzzle.View
{
    /// <summary>
    /// 游戏结束页底部按钮视图实现
    /// </summary>
    public class GameOverBottomButtonsView : MonoBehaviour, IGameOverBottomButtonsView
    {
        [SerializeField] private Button continueButton;
        
        public event Action OnContinueButtonClicked;
        
        public void InitUI()
        {
            if (continueButton != null)
            {
                continueButton.onClick.AddListener(HandleContinueButtonClick);
            }
        }
        
        private void HandleContinueButtonClick()
        {
            OnContinueButtonClicked?.Invoke();
        }
        
        private void OnDestroy()
        {
            if (continueButton != null)
            {
                continueButton.onClick.RemoveListener(HandleContinueButtonClick);
            }
        }
    }
}

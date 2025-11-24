using UnityEngine;
using UnityEngine.UI;
using GameHall.UI;
using System;

namespace GameHall
{
    /// <summary>
    /// 游戏暂停UI，提供继续游戏和返回首页功能
    /// </summary>
    [UIPathAttribute("UI/Games/PauseUI")]
    public class PauseUI : DynamicUIBase
    {
        [Header("UI Components")]
        [SerializeField]
        private Button resumeButton;
        [SerializeField]
        private Button returnToHallButton;
        [SerializeField]
        private Text titleText;

        public event Action OnResumeRequested;
        public event Action OnReturnToHallRequested;

        /// <summary>
        /// 初始化暂停UI
        /// </summary>
        protected override void OnInitUI()
        {
            base.OnInitUI();

            // 设置标题
            if (titleText != null)
            {
                titleText.text = "游戏暂停";
            }

            // 绑定按钮事件
            if (resumeButton != null)
            {
                resumeButton.onClick.AddListener(OnResumeButtonClicked);
            }

            if (returnToHallButton != null)
            {
                returnToHallButton.onClick.AddListener(OnReturnToHallButtonClicked);
            }
        }

        /// <summary>
        /// 显示暂停UI时暂停时间
        /// </summary>
        protected override void OnShowUI()
        {
            base.OnShowUI();
        }

        /// <summary>
        /// 隐藏暂停UI时恢复时间
        /// </summary>
        protected override void OnHideUI()
        {
            base.OnHideUI();
        }

        /// <summary>
        /// 继续游戏按钮点击事件
        /// </summary>
        private void OnResumeButtonClicked()
        {
            App.Instance.ResumeGame();
            OnResumeRequested?.Invoke();
            HideUI();
        }

        /// <summary>
        /// 返回首页按钮点击事件
        /// </summary>
        private void OnReturnToHallButtonClicked()
        {
            OnReturnToHallRequested?.Invoke();
            HideUI();
            
            // 通知大厅控制器返回大厅
            GameHallController.Instance?.ReturnToHall();
        }

        /// <summary>
        /// 清理事件监听
        /// </summary>
        private void OnDestroy()
        {
            if (resumeButton != null)
            {
                resumeButton.onClick.RemoveAllListeners();
            }

            if (returnToHallButton != null)
            {
                returnToHallButton.onClick.RemoveAllListeners();
            }
        }
    }
}
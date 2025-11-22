using UnityEngine;
using UnityEngine.UI;
using GameHall;
using System;

namespace GameHall
{
    /// <summary>
    /// 游戏项UI组件，表示大厅中的一个子游戏
    /// </summary>
    public class GameItemUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField]
        private Image coverImage;
        [SerializeField]
        private Image backgroundImage;
        [SerializeField]
        private Text gameNameText;
        [SerializeField]
        private Text gameDescriptionText;
        [SerializeField]
        private Button playButton;

        private GameInfo _gameInfo;

        public event Action<GameInfo> OnGameSelected;

        private void Awake()
        {
            if (playButton != null)
            {
                playButton.onClick.AddListener(OnPlayButtonClicked);
            }
        }

        /// <summary>
        /// 设置游戏信息并更新UI显示
        /// </summary>
        public void SetGameInfo(GameInfo gameInfo)
        {
            _gameInfo = gameInfo;
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (_gameInfo == null) return;

            // 更新游戏名称
            if (gameNameText != null)
            {
                gameNameText.text = _gameInfo.gameName;
            }

            // 更新描述
            if (gameDescriptionText != null)
            {
                gameDescriptionText.text = _gameInfo.gameDescription;
            }

            // 更新封面图片
            if (coverImage != null)
            {
                coverImage.sprite = _gameInfo.coverImage;
                coverImage.gameObject.SetActive(_gameInfo.coverImage != null);
            }

            // 更新背景色
            if (backgroundImage != null)
            {
                backgroundImage.color = _gameInfo.backgroundColor;
            }

            // 更新按钮状态
            if (playButton != null)
            {
                playButton.interactable = _gameInfo.isAvailable;
            }
        }

        private void OnPlayButtonClicked()
        {
            if (_gameInfo != null && _gameInfo.isAvailable)
            {
                OnGameSelected?.Invoke(_gameInfo);
            }
        }

        private void OnDestroy()
        {
            if (playButton != null)
            {
                playButton.onClick.RemoveAllListeners();
            }
        }
    }
}
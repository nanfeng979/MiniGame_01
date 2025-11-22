using UnityEngine;
using RhythmDemo.Presenter;
using RhythmDemo.Model;
using RhythmDemo.View;
using GameHall.UI;
using System.Collections;

namespace GameHall.Games
{
    [UIPathAttribute("RhythmGame")]
    /// <summary>
    /// 节拍游戏UI适配器，将现有的节拍游戏集成到动态UI系统中
    /// </summary>
    public class RhythmGameUI : DynamicUIBase
    {
        [Header("Rhythm Game Components")]
        [SerializeField]
        private RhythmGameView rhythmGameView;
        
        [SerializeField]
        private RhythmGameConfig rhythmGameConfig;

        private RhythmGamePresenter _gamePresenter;

        /// <summary>
        /// 初始化节拍游戏
        /// </summary>
        protected override void OnInitUI()
        {
            base.OnInitUI();

            // 确保配置存在
            if (rhythmGameConfig == null)
            {
                rhythmGameConfig = new RhythmGameConfig();
            }

            // 查找RhythmGameView组件
            if (rhythmGameView == null)
            {
                rhythmGameView = GetComponentInChildren<RhythmGameView>();
            }

            if (rhythmGameView == null)
            {
                Debug.LogError("RhythmGameUI: RhythmGameView not found!");
                return;
            }

            // 初始化游戏逻辑
            _gamePresenter = new RhythmGamePresenter(rhythmGameView, rhythmGameConfig);
            _gamePresenter.Reset();
            
            // 设置暂停事件监听
            _gamePresenter.OnPauseRequested += HandlePauseRequested;
            _gamePresenter.OnReturnToHallRequested += HandleReturnToHallRequested;

            Debug.Log("RhythmGameUI: Game initialized successfully.");
        }

        /// <summary>
        /// 显示游戏时的逻辑
        /// </summary>
        protected override void OnShowUI()
        {
            base.OnShowUI();
            
            // 可以在这里添加游戏开始的逻辑
            Debug.Log("RhythmGameUI: Game shown, ready to play!");
        }

        /// <summary>
        /// 隐藏游戏时的逻辑
        /// </summary>
        protected override void OnHideUI()
        {
            base.OnHideUI();
            
            // 暂停游戏或保存状态
            Debug.Log("RhythmGameUI: Game hidden, pausing...");
        }

        private void Update()
        {
            // 只有在显示状态下才更新游戏逻辑
            if (IsVisible && _gamePresenter != null)
            {
                _gamePresenter.Tick(Time.deltaTime);
                
                // 按ESC或空格键暂停游戏
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space))
                {
                    _gamePresenter.PauseGame();
                }
            }
        }

        /// <summary>
        /// 返回游戏大厅
        /// </summary>
        public void ReturnToHall()
        {
            CloseSelf();
            // 通知大厅控制器返回大厅
            var hallController = FindObjectOfType<GameHallController>();
            if (hallController != null)
            {
                hallController.ReturnToHall();
            }
        }
        
        /// <summary>
        /// 处理暂停请求
        /// </summary>
        private void HandlePauseRequested()
        {
            ShowPauseUI();
        }
        
        /// <summary>
        /// 处理返回大厅请求
        /// </summary>
        private void HandleReturnToHallRequested()
        {
            ReturnToHall();
        }
        
        /// <summary>
        /// 显示暂停UI
        /// </summary>
        private void ShowPauseUI()
        {
            Debug.Log("RhythmGameUI: Showing Pause UI...");
            
            DynamicUIManager.Instance.OpenPopupUI<PauseUI>((pauseUI) =>
            {
                if (pauseUI != null)
                {
                    // 设置暂停UI的事件监听
                    pauseUI.OnResumeRequested += HandleResumeRequested;
                    pauseUI.OnReturnToHallRequested += HandleReturnToHallRequested;
                    Debug.Log("PauseUI loaded and event listeners set.");
                }
                else
                {
                    Debug.LogError("Failed to load PauseUI");
                }
            });
        }
        
        /// <summary>
        /// 处理恢复游戏请求
        /// </summary>
        private void HandleResumeRequested()
        {
            _gamePresenter?.ResumeGame();
        }

        private void OnDestroy()
        {
            // 清理事件监听
            if (_gamePresenter != null)
            {
                _gamePresenter.OnPauseRequested -= HandlePauseRequested;
                _gamePresenter.OnReturnToHallRequested -= HandleReturnToHallRequested;
                _gamePresenter.Dispose();
                _gamePresenter = null;
            }
        }
    }
}
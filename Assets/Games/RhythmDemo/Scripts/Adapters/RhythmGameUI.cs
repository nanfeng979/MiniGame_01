using UnityEngine;
using RhythmDemo.Presenter;
using RhythmDemo.Model;
using RhythmDemo.View;
using GameHall.UI;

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

        private void OnDestroy()
        {
            // 清理游戏资源
            _gamePresenter?.Dispose();
            _gamePresenter = null;
        }
    }
}
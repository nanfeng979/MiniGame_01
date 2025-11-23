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
            _gamePresenter.OnReturnToHallRequested += HandleReturnToHallRequested;

            Debug.Log("RhythmGameUI: Game initialized successfully.");
        }

        /// <summary>
        /// 显示游戏时的逻辑
        /// </summary>
        protected override void OnShowUI()
        {
            base.OnShowUI();
            
            _gamePresenter.Reset();
            _gamePresenter?.StartGame();
        }

        /// <summary>
        /// 隐藏游戏时的逻辑
        /// </summary>
        protected override void OnHideUI()
        {
            base.OnHideUI();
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
        }
        
        /// <summary>
        /// 处理返回大厅请求
        /// </summary>
        private void HandleReturnToHallRequested()
        {
            ReturnToHall();
        }

        private void OnDestroy()
        {
            // 清理事件监听
            if (_gamePresenter != null)
            {
                _gamePresenter.OnReturnToHallRequested -= HandleReturnToHallRequested;
                _gamePresenter.Dispose();
                _gamePresenter = null;
            }
        }
    }
}
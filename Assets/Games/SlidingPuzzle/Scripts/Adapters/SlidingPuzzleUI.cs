using UnityEngine;
using UnityEngine.UI;
using SlidingPuzzle.Presenter;
using SlidingPuzzle.View;
using GameHall.UI;

namespace GameHall.Games
{
    /// <summary>
    /// 滑动拼图游戏UI适配器，将滑动拼图游戏集成到动态UI系统中
    /// </summary>
    [UIPathAttribute("SlidingPuzzle")]
    public class SlidingPuzzleUI : DynamicUIBase
    {
        [Header("Game Components")]

        [SerializeField]
        private SlidingPuzzlePresenter _gamePresenter;
        [SerializeField]
        private SlidingPuzzleView slidingPuzzleView;
        
        /// <summary>
        /// 初始化滑动拼图游戏
        /// </summary>
        protected override void OnInitUI()
        {
            base.OnInitUI();
            
            // 初始化游戏逻辑
            _gamePresenter.InitUI(slidingPuzzleView);
        }
        
        /// <summary>
        /// 显示游戏时的逻辑
        /// </summary>
        protected override void OnShowUI()
        {
            base.OnShowUI();
            
            // 重置并开始游戏
            _gamePresenter?.Reset();
            _gamePresenter?.StartGame();
        }
        
        /// <summary>
        /// 隐藏游戏时的逻辑
        /// </summary>
        protected override void OnHideUI()
        {
            base.OnHideUI();
            _gamePresenter?.Reset();
            _gamePresenter?.StopGame();
        }
        
        private void Update()
        {
            // 只有在显示状态下才更新游戏逻辑
            if (IsVisible && _gamePresenter != null)
            {
                _gamePresenter.Tick(Time.deltaTime);
            }
        }

    }
}
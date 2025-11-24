using UnityEngine;
using SlidingPuzzle.Model;

namespace SlidingPuzzle.Presenter
{
    /// <summary>
    /// 滑动拼图游戏主Presenter - 协调各个子Presenter
    /// </summary>
    public class SlidingPuzzlePresenter : MonoBehaviour
    {
        private SlidingPuzzleModel _model;
        
        // 子Presenter
        public TopButtonsPresenter topButtonsPresenter;
        public SlidingPuzzleplayPresenter slidingPuzzleplayPresenter;
        
        public void InitUI()
        {
            // 初始化模型
            _model = new SlidingPuzzleModel();

            // 初始化子Presenter
            topButtonsPresenter.Init();
            slidingPuzzleplayPresenter.Init();
        }

        
        public void Tick(float deltaTime)
        {
            // 只在运行状态下更新游戏时间
            if (App.Instance.IsRunning)
            {
                _model.UpdatePlayTime(deltaTime);
            }
        }
        
        public void Reset()
        {
            _model.Reset();
        }
        
        /// <summary>
        /// 开始游戏
        /// </summary>
        public void StartGame()
        {
            App.Instance.StartGame();
            
            // 初始化游戏玩法
            if (slidingPuzzleplayPresenter != null)
            {
                slidingPuzzleplayPresenter.InitializeGame(3, 100); // 3x3拼图，打乱100次
            }
        }

        public void StopGame()
        {
            App.Instance.StopGame();
        }
    }
}
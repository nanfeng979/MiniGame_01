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
            slidingPuzzleplayPresenter.Init(this);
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

            _model.StartGame();

            SlidingPuzzleLevelData levelData = _model.GetCurrentLevelData();

            if (levelData.LevelNumber == -1)
            {
                Debug.LogError("无法开始游戏，当前关卡数据无效！");
                return;
            }

            slidingPuzzleplayPresenter.StartGame(levelData.GridSize, levelData.ShuffleMoves, SlidingPuzzleLevelConfig.Texture2DPathPrefix + levelData.Texture2DPath);
        }

        public void StopGame()
        {
            App.Instance.StopGame();
        }
    }
}
using System;
using UnityEngine;

namespace SlidingPuzzle.Model
{
    /// <summary>
    /// 滑动拼图游戏模型
    /// 主要负责管理游戏的整体状态和数据
    /// </summary>
    public class SlidingPuzzleModel
    {
        // 游戏基础数据
        public int CurrentLevel { get; set; }

        public void StartGame()
        {
            AddLevel();
        }
        
        public void AddLevel()
        {
            CurrentLevel++;
        }

        public void Reset()
        {
            App.Instance.StopGame();
        }

        public SlidingPuzzleLevelData GetCurrentLevelData()
        {
            if (SlidingPuzzleLevelConfig.Levels.TryGetValue(CurrentLevel, out SlidingPuzzleLevelData levelData))
            {
                return levelData;
            }
            else
            {
                Debug.LogError($"关卡 {CurrentLevel} 的配置数据不存在！");
                return new SlidingPuzzleLevelData { LevelNumber = -1, GridSize = 0, ShuffleMoves = 0, Texture2DPath = ""};
            }
        }
        
    }
}
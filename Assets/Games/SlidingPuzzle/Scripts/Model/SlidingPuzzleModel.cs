using System;
using UnityEngine;

namespace SlidingPuzzle.Model
{
    /// <summary>
    /// 滑动拼图游戏模型
    /// </summary>
    public class SlidingPuzzleModel
    {
        // 使用全局游戏状态管理器
        public GameHall.GameStateManager StateManager { get; } = new GameHall.GameStateManager();
        
        // 游戏基础数据
        public int Score { get; private set; }
        public int MoveCount { get; private set; }
        public float PlayTime { get; private set; }
        
        // 拼图数据（后续实现）
        // public PuzzleTile[,] PuzzleGrid { get; private set; }
        // public int GridSize { get; private set; } = 3;
        
        public void Reset()
        {
            Score = 0;
            MoveCount = 0;
            PlayTime = 0f;
            StateManager.StopGame();
        }
        
        public void AddMove()
        {
            MoveCount++;
        }
        
        public void UpdatePlayTime(float deltaTime)
        {
            if (StateManager.IsRunning)
            {
                PlayTime += deltaTime;
            }
        }
        
        public void AddScore(int points)
        {
            Score += points;
        }
    }
}
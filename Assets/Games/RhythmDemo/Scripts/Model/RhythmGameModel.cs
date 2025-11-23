using System.Collections.Generic;
using UnityEngine;

namespace RhythmDemo.Model
{
    public class RhythmGameModel
    {
        private readonly List<FallingBlockModel> _activeBlocks = new List<FallingBlockModel>();

        public IReadOnlyList<FallingBlockModel> ActiveBlocks => _activeBlocks;

        public int Score { get; private set; }

        public GameHall.GameStateManager StateManager { get; } = new GameHall.GameStateManager();

        public void Reset()
        {
            _activeBlocks.Clear();
            Score = 0;
            StateManager.StopGame();
        }

        public void AddScore(int value)
        {
            Score = Mathf.Max(0, Score + value);
        }

        public void AddBlock(FallingBlockModel block)
        {
            if (block == null)
            {
                return;
            }

            _activeBlocks.Add(block);
        }

        public void RemoveBlock(FallingBlockModel block)
        {
            if (block == null)
            {
                return;
            }

            _activeBlocks.Remove(block);
        }
    }
}

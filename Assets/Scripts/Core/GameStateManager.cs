using System;
using System.Diagnostics;

namespace GameHall
{
    /// <summary>
    /// 全局游戏状态管理器，适用于所有游戏
    /// </summary>
    public class GameStateManager
    {
        public event Action<GameState> StateChanged;

        public GameState CurrentState { get; private set; } = GameState.Stopped;

        public bool IsRunning => CurrentState == GameState.Running;
        public bool IsPaused => CurrentState == GameState.Paused;
        public bool IsStopped => CurrentState == GameState.Stopped;

        public void StartGame()
        {
            if (CurrentState == GameState.Stopped)
            {
                ChangeState(GameState.Running);
            }
        }

        public void PauseGame()
        {
            if (CurrentState == GameState.Running)
            {
                ChangeState(GameState.Paused);
            }
        }

        public void ResumeGame()
        {
            if (CurrentState == GameState.Paused)
            {
                ChangeState(GameState.Running);
            }
        }

        public void StopGame()
        {
            if (CurrentState != GameState.Stopped)
            {
                ChangeState(GameState.Stopped);
            }
        }

        public void TogglePlayPause()
        {
            switch (CurrentState)
            {
                case GameState.Stopped:
                    StartGame();
                    break;
                case GameState.Running:
                    PauseGame();
                    break;
                case GameState.Paused:
                    ResumeGame();
                    break;
            }
        }

        private void ChangeState(GameState newState)
        {
            if (CurrentState == newState)
            {
                return;
            }

            CurrentState = newState;
            StateChanged?.Invoke(newState);
        }
    }
}
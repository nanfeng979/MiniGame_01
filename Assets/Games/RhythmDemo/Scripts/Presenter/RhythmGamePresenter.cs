using System;
using UnityEngine;
using RhythmDemo.Model;
using RhythmDemo.View;
using GameHall.UI;
using GameHall;

namespace RhythmDemo.Presenter
{
    public class RhythmGamePresenter : IDisposable
    {
        private readonly RhythmGameModel _model;
        private readonly IRhythmGameView _view;
        private readonly RhythmGameConfig _config;
        private readonly BlockSpawnPresenter _spawnPresenter;
        private readonly BlockCollectionPresenter _blockCollectionPresenter;
        private readonly InputPresenter _inputPresenter;
        private readonly ScorePresenter _scorePresenter;

        // 暂停相关事件
        public event Action OnReturnToHallRequested;

        public RhythmGamePresenter(IRhythmGameView view, RhythmGameConfig config)
        {
            view.Init();
            _view = view;
            _view.OnPauseRequested += PauseGame;
            _config = config;
            _model = new RhythmGameModel();
            _spawnPresenter = new BlockSpawnPresenter(_config);
            _blockCollectionPresenter = new BlockCollectionPresenter(_model, _view, _config);
            _inputPresenter = new InputPresenter();
            _scorePresenter = new ScorePresenter(_model, _view);
            _inputPresenter.TrackPressed += HandleTrackPressed;
            _blockCollectionPresenter.OnBlockMissed += HandleBlockMissed;
        }

        public void Tick(float deltaTime)
        {
            var isPaused = !_model.StateManager.IsRunning;
            
            _inputPresenter.Tick(_view);
            _spawnPresenter.Tick(deltaTime, GetAvailableTracks(), track =>
            {
                return _blockCollectionPresenter.SpawnBlock(track);
            }, isPaused);
            _blockCollectionPresenter.Tick(deltaTime, isPaused);
            _scorePresenter.Refresh();
        }

        public void Reset()
        {
            _model.Reset();
            _blockCollectionPresenter.Clear();
            _spawnPresenter.Reset();
            _scorePresenter.Reset();
        }

        /// <summary>
        /// 开始游戏
        /// </summary>
        public void StartGame()
        {
            _model.StateManager.StartGame();
        }

        /// <summary>
        /// 暂停游戏
        /// </summary>
        public void PauseGame()
        {
            _model.StateManager.PauseGame();
            DynamicUIManager.Instance.OpenPopupUI<PauseUI>((pauseUI) =>
            {
                if (pauseUI != null)
                {
                    // 设置暂停UI的事件监听
                    pauseUI.OnResumeRequested += ResumeGame;
                    pauseUI.OnReturnToHallRequested += ReturnToHall;
                }
                else
                {
                    Debug.LogError("Failed to load PauseUI");
                }
            });
        }

        /// <summary>
        /// 恢复游戏
        /// </summary>
        public void ResumeGame()
        {
            _model.StateManager.ResumeGame();
            Debug.Log("Rhythm game resumed");
        }

        /// <summary>
        /// 返回大厅
        /// </summary>
        public void ReturnToHall()
        {
            OnReturnToHallRequested?.Invoke();
        }

        public void Dispose()
        {
            _inputPresenter.TrackPressed -= HandleTrackPressed;
            _blockCollectionPresenter.OnBlockMissed -= HandleBlockMissed;
            _blockCollectionPresenter.Clear();
        }

        private void HandleTrackPressed(int trackIndex)
        {
            if (trackIndex < 0 || trackIndex >= GetAvailableTracks())
            {
                return;
            }

            // 只在游戏运行状态下处理输入
            if (!_model.StateManager.IsRunning)
            {
                return;
            }

            if (_blockCollectionPresenter.TryConsumeTrack(trackIndex, _config.JudgementZoneTolerance, out var judgementResult))
            {
                _model.AddScore(judgementResult.ScoreValue);
                _scorePresenter.Refresh();
            }
        }

        private void HandleBlockMissed(JudgementResult missResult)
        {
            _model.AddScore(missResult.ScoreValue); // Miss 是 -2 分
            _scorePresenter.Refresh();
        }

        private int GetAvailableTracks()
        {
            return Math.Min(_config.TrackCount, _view?.TrackCount ?? 0);
        }
    }
}

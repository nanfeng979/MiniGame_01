using System;
using RhythmDemo.Model;
using RhythmDemo.View;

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
        private readonly GameStatePresenter _gameStatePresenter;

        public RhythmGamePresenter(IRhythmGameView view, RhythmGameConfig config)
        {
            view.Init();
            _view = view;
            _config = config;
            _model = new RhythmGameModel();
            _spawnPresenter = new BlockSpawnPresenter(_config);
            _blockCollectionPresenter = new BlockCollectionPresenter(_model, _view, _config);
            _inputPresenter = new InputPresenter();
            _scorePresenter = new ScorePresenter(_model, _view);
            _gameStatePresenter = new GameStatePresenter(_model.StateManager, _view);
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

        public void Dispose()
        {
            _inputPresenter.TrackPressed -= HandleTrackPressed;
            _blockCollectionPresenter.OnBlockMissed -= HandleBlockMissed;
            _gameStatePresenter.Dispose();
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

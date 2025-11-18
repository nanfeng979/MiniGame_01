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

        public RhythmGamePresenter(IRhythmGameView view, RhythmGameConfig config)
        {
            _view = view;
            _config = config;
            _model = new RhythmGameModel();
            _spawnPresenter = new BlockSpawnPresenter(_config);
            _blockCollectionPresenter = new BlockCollectionPresenter(_model, _view, _config);
            _inputPresenter = new InputPresenter();
            _scorePresenter = new ScorePresenter(_model, _view);
            _inputPresenter.TrackPressed += HandleTrackPressed;
        }

        public void Tick(float deltaTime)
        {
            _inputPresenter.Tick(_view);
            _spawnPresenter.Tick(deltaTime, GetAvailableTracks(), track =>
            {
                return _blockCollectionPresenter.SpawnBlock(track);
            });
            _blockCollectionPresenter.Tick(deltaTime);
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
            _blockCollectionPresenter.Clear();
        }

        private void HandleTrackPressed(int trackIndex)
        {
            if (trackIndex < 0 || trackIndex >= GetAvailableTracks())
            {
                return;
            }

            if (_blockCollectionPresenter.TryConsumeTrack(trackIndex, _config.JudgementZoneTolerance))
            {
                _model.AddScore(1);
                _scorePresenter.Refresh();
            }
        }

        private int GetAvailableTracks()
        {
            return Math.Min(_config.TrackCount, _view?.TrackCount ?? 0);
        }
    }
}

using System.Collections.Generic;
using RhythmDemo.Model;
using RhythmDemo.View;

namespace RhythmDemo.Presenter
{
    public class BlockCollectionPresenter
    {
        private readonly List<FallingBlockPresenter> _activeBlocks = new List<FallingBlockPresenter>();
        private readonly IRhythmGameView _view;
        private readonly RhythmGameModel _model;
        private readonly RhythmGameConfig _config;

        public BlockCollectionPresenter(RhythmGameModel model, IRhythmGameView view, RhythmGameConfig config)
        {
            _model = model;
            _view = view;
            _config = config;
        }

        public FallingBlockPresenter SpawnBlock(int trackIndex)
        {
            var blockView = _view.CreateBlock(trackIndex, _config.BlockSize);
            if (blockView == null)
            {
                return null;
            }

            blockView.SetAnchoredPosition(_view.GetSpawnPosition(trackIndex));
            var model = new FallingBlockModel(trackIndex, blockView.GetAnchoredPosition(), _config.BlockFallSpeed);
            var presenter = new FallingBlockPresenter(model, blockView);
            presenter.SyncModelFromView();
            _model.AddBlock(model);
            _activeBlocks.Add(presenter);
            return presenter;
        }

        public void Tick(float deltaTime, bool isPaused = false)
        {
            for (var i = _activeBlocks.Count - 1; i >= 0; i--)
            {
                var block = _activeBlocks[i];
                if (!block.IsActive)
                {
                    CleanupBlockAt(i);
                    continue;
                }

                block.Tick(deltaTime, isPaused);

                if (!isPaused && _view.IsBlockOutOfBounds(block.View, _config.MissBuffer))
                {
                    block.MarkConsumed();
                    CleanupBlockAt(i);
                }
            }
        }

        public bool TryConsumeTrack(int trackIndex, float tolerance)
        {
            FallingBlockPresenter bestCandidate = null;
            float bestYPosition = float.MinValue;

            foreach (var block in _activeBlocks)
            {
                if (!block.IsActive || block.View == null)
                {
                    continue;
                }

                if (block.View.TrackIndex != trackIndex)
                {
                    continue;
                }

                if (!_view.IsBlockWithinJudgementZone(block.View, tolerance))
                {
                    continue;
                }

                var anchoredY = block.View.GetAnchoredPosition().y;
                if (anchoredY > bestYPosition)
                {
                    bestYPosition = anchoredY;
                    bestCandidate = block;
                }
            }

            if (bestCandidate == null)
            {
                return false;
            }

            bestCandidate.MarkConsumed();
            RemoveBlock(bestCandidate);
            return true;
        }

        public void Clear()
        {
            for (var i = _activeBlocks.Count - 1; i >= 0; i--)
            {
                CleanupBlockAt(i);
            }

            _activeBlocks.Clear();
        }

        private void RemoveBlock(FallingBlockPresenter block)
        {
            if (block == null)
            {
                return;
            }

            var index = _activeBlocks.IndexOf(block);
            if (index < 0)
            {
                return;
            }

            CleanupBlockAt(index);
        }

        private void CleanupBlockAt(int index)
        {
            if (index < 0 || index >= _activeBlocks.Count)
            {
                return;
            }

            var block = _activeBlocks[index];
            if (block != null)
            {
                _view.DestroyBlock(block.View);
                _model.RemoveBlock(block.Model);
            }

            _activeBlocks.RemoveAt(index);
        }
    }
}

using System;
using RhythmDemo.Model;
using UnityEngine;

namespace RhythmDemo.Presenter
{
    public class BlockSpawnPresenter
    {
        private readonly RhythmGameConfig _config;
        private float _timeUntilNextSpawn;

        public BlockSpawnPresenter(RhythmGameConfig config)
        {
            _config = config;
            ScheduleNextSpawn();
        }

        public void Tick(float deltaTime, int availableTracks, Func<int, FallingBlockPresenter> spawnAction)
        {
            if (availableTracks <= 0 || spawnAction == null)
            {
                return;
            }

            _timeUntilNextSpawn -= deltaTime;
            if (_timeUntilNextSpawn > 0f)
            {
                return;
            }

            var trackIndex = UnityEngine.Random.Range(0, availableTracks);
            spawnAction(trackIndex);
            ScheduleNextSpawn();
        }

        public void Reset()
        {
            ScheduleNextSpawn();
        }

        private void ScheduleNextSpawn()
        {
            _timeUntilNextSpawn = UnityEngine.Random.Range(_config.MinSpawnInterval, _config.MaxSpawnInterval);
        }
    }
}

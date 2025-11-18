using System;
using UnityEngine;

namespace RhythmDemo.Model
{
    [Serializable]
    public class RhythmGameConfig
    {
        [Header("Tracks")]
        [SerializeField, Range(1, 8)]
        private int trackCount = 4;

        [Header("Falling Blocks")]
        [SerializeField]
        private float blockFallSpeed = 600f;

        [SerializeField]
        private Vector2 blockSize = new Vector2(120f, 120f);

        [Header("Spawning")]
        [SerializeField]
        private float minSpawnInterval = 0.45f;

        [SerializeField]
        private float maxSpawnInterval = 1.2f;

        [Header("Judgement")]
        [SerializeField]
        private float judgementZoneTolerance = 60f;

        [SerializeField]
        private float missBuffer = 120f;

        public int TrackCount => Mathf.Clamp(trackCount, 1, 8);

        public float BlockFallSpeed => Mathf.Max(10f, blockFallSpeed);

        public Vector2 BlockSize => new Vector2(Mathf.Max(10f, blockSize.x), Mathf.Max(10f, blockSize.y));

        public float MinSpawnInterval => Mathf.Max(0.1f, Mathf.Min(minSpawnInterval, maxSpawnInterval));

        public float MaxSpawnInterval => Mathf.Max(MinSpawnInterval, maxSpawnInterval);

        public float JudgementZoneTolerance => Mathf.Max(5f, judgementZoneTolerance);

        public float MissBuffer => Mathf.Max(0f, missBuffer);
    }
}

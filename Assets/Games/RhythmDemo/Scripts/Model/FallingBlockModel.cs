using UnityEngine;

namespace RhythmDemo.Model
{
    public class FallingBlockModel
    {
        public FallingBlockModel(int trackIndex, Vector2 startPosition, float speed)
        {
            TrackIndex = trackIndex;
            _position = startPosition;
            Speed = Mathf.Max(0f, speed);
        }

        public int TrackIndex { get; }

        public float Speed { get; }

        public bool IsConsumed { get; private set; }

        public Vector2 Position => _position;

        private Vector2 _position;

        public void Advance(float deltaTime, bool isPaused = false)
        {
            if (IsConsumed || isPaused)
            {
                return;
            }

            var displacement = Speed * deltaTime;
            _position.y -= displacement;
        }

        public void UpdatePosition(Vector2 value)
        {
            _position = value;
        }

        public void MarkConsumed()
        {
            IsConsumed = true;
        }
    }
}

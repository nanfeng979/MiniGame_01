using UnityEngine;

namespace RhythmDemo.View
{
    public interface IRhythmGameView
    {
        void Init();

        int TrackCount { get; }

        Vector2 GetSpawnPosition(int trackIndex);

        RhythmBlockView CreateBlock(int trackIndex, Vector2 blockSize);

        void DestroyBlock(RhythmBlockView blockView);

        bool IsBlockWithinJudgementZone(RhythmBlockView blockView, float tolerance);

        bool IsBlockOutOfBounds(RhythmBlockView blockView, float buffer);

        bool TryGetTrackFromScreenPoint(Vector2 screenPosition, out int trackIndex);

        void UpdateScore(int score);

        void SetStateButtonText(string text);

        void SetStateButtonCallback(System.Action onButtonPressed);
    }
}

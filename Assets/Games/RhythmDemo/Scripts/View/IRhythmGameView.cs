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

        /// <summary>
        /// 计算 block 与判定区域的重叠程度
        /// </summary>
        /// <param name="blockView">要检查的 block</param>
        /// <param name="tolerance">判定容差</param>
        /// <returns>重叠百分比 (0.0 ~ 1.0)</returns>
        float CalculateBlockOverlap(RhythmBlockView blockView, float tolerance);

        void UpdateScore(int score);

        void SetStateButtonText(string text);

        void SetStateButtonCallback(System.Action onButtonPressed);
    }
}

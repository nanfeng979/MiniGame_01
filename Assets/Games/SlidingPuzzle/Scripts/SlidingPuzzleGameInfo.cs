using UnityEngine;

namespace GameHall.Games
{
    /// <summary>
    /// 滑动拼图游戏配置信息
    /// </summary>
    [CreateAssetMenu(fileName = "SlidingPuzzleGameInfo", menuName = "Game Hall/Sliding Puzzle Game Info")]
    public class SlidingPuzzleGameInfo : ScriptableObject
    {
        [Header("Game Settings")]
        public int gridSize = 3; // 3x3 拼图
        public int shuffleMoves = 100; // 打乱次数
        public int scorePerMove = 10; // 每步得分
        
        [Header("Timing")]
        public float animationDuration = 0.2f; // 滑动动画时长
        
        [Header("Visual")]
        public Sprite puzzleImage; // 拼图原图
        public Color tileColor = Color.white;
        public Color emptyTileColor = Color.gray;
    }
}
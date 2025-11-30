using UnityEngine;
using SlidingPuzzle.Model;

namespace SlidingPuzzle.View
{
    /// <summary>
    /// 游戏玩法视图接口 - 专门负责拼图玩法相关的UI
    /// </summary>
    public interface ISlidingPuzzleplayView
    {
        /// <summary>
        /// 设置网格大小
        /// </summary>
        void SetGridSize(int gridSize);

        /// <summary>
        /// 开始处理拼图板
        /// </summary>
        void OnStart();
        
        /// <summary>
        /// 设置拼图图片
        /// </summary>
        void SetPuzzleImage(Texture2D puzzleImage);
        
        /// <summary>
        /// 显示拼图块
        /// </summary>
        void ShowPuzzleTile(int row, int col, int tileNumber);
        
        /// <summary>
        /// 隐藏拼图块（空白位置）
        /// </summary>
        void HidePuzzleTile(int row, int col);
        
        /// <summary>
        /// 移动拼图块动画
        /// </summary>
        void AnimateTileMove(int fromRow, int fromCol, int toRow, int toCol, float duration = 0.2f);
        
        /// <summary>
        /// 高亮可移动的拼图块
        /// </summary>
        void HighlightMovableTiles(int[] movablePositions);
        
        /// <summary>
        /// 清除所有高亮
        /// </summary>
        void ClearHighlights();
        
        event System.Action<int, int> onTileClicked;
    }
}
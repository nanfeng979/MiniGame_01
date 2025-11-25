using System;
using UnityEngine;
using SlidingPuzzle.Model;
using SlidingPuzzle.View;

namespace SlidingPuzzle.Presenter
{
    /// <summary>
    /// 游戏玩法Presenter - 负责拼图玩法逻辑的MVP
    /// </summary>
    public class SlidingPuzzleplayPresenter : MonoBehaviour
    {
        private SlidingPuzzleplayModel _gameplayModel;

        [SerializeField]
        private ISlidingPuzzleplayView _gameplayView;
        
        [Header("Game Settings")]
        [SerializeField] private Texture2D puzzleImage; // 拼图图片
        
        // 配置
        private int _gridSize = 3;
        
        // 事件
        public event Action OnGameCompleted;

        public void Init()
        {
            _gameplayModel = new SlidingPuzzleplayModel();
            _gameplayView = GetComponentInChildren<ISlidingPuzzleplayView>();
            
            // 设置事件监听
            _gameplayModel.OnMoveCountChanged += HandleMoveCountChanged;
            _gameplayModel.OnGameWon += HandleGameWon;
            _gameplayModel.OnTileMoved += HandleTileMoved;
            
            // 设置视图回调
            _gameplayView.SetTileClickCallback(HandleTileClicked);
        }
        
        public void InitializeGame(int gridSize = 3, int shuffleMoves = 100)
        {
            _gridSize = gridSize;
            
            // 初始化游戏玩法模型
            _gameplayModel.InitializePuzzle(gridSize, shuffleMoves);

            _gameplayView.SetGridSize(gridSize);
            
            // 设置拼图图片
            if (puzzleImage != null)
            {
                _gameplayView.SetPuzzleImage(puzzleImage);
            }
            
            // 初始化视图
            _gameplayView.InitPuzzleBoard();
            
            // 更新视图显示
            UpdatePuzzleDisplay();
            UpdateMovableTilesHighlight();
            
            Debug.Log($"Game Initialized: GridSize={gridSize}, ShuffleMoves={shuffleMoves}");
        }
        
        public void ResetGame()
        {
            _gameplayModel.Reset();
            UpdatePuzzleDisplay();
            UpdateMovableTilesHighlight();
            _gameplayView.HideWinAnimation();
        }
        
        /// <summary>
        /// 处理拼图块点击
        /// </summary>
        private void HandleTileClicked(int row, int col)
        {
            if (!App.Instance.IsRunning || _gameplayModel.IsGameWon)
                return;
            
            bool moved = _gameplayModel.TryMoveTile(row, col);
            
            if (moved)
            {
                Debug.Log($"Tile moved from ({row}, {col})");
            }
            else
            {
                Debug.Log($"Cannot move tile at ({row}, {col})");
            }
        }
        
        /// <summary>
        /// 处理移动次数变化
        /// </summary>
        private void HandleMoveCountChanged(int moveCount)
        {
            Debug.Log($"Move count: {moveCount}");
        }
        
        /// <summary>
        /// 处理拼图块移动
        /// </summary>
        private void HandleTileMoved(int fromRow, int fromCol, int toRow, int toCol)
        {
            // 播放移动动画
            _gameplayView.AnimateTileMove(fromRow, fromCol, toRow, toCol);
            
            // 更新显示
            UpdatePuzzleDisplay();
            UpdateMovableTilesHighlight();
        }
        
        /// <summary>
        /// 处理游戏胜利
        /// </summary>
        private void HandleGameWon()
        {
            _gameplayView.ShowWinAnimation();
            _gameplayView.ClearHighlights();
            
            // 计算胜利奖励分数
            int bonusScore = Mathf.Max(0, 1000 - _gameplayModel.MoveCount * 10);
            
            OnGameCompleted?.Invoke();
            
            Debug.Log("游戏胜利"); // 按用户要求打印中文
            Debug.Log($"Game completed! Bonus score: {bonusScore}");
        }
        
        /// <summary>
        /// 更新拼图显示
        /// </summary>
        private void UpdatePuzzleDisplay()
        {
            for (int row = 0; row < _gridSize; row++)
            {
                for (int col = 0; col < _gridSize; col++)
                {
                    if (_gameplayModel.IsEmptyPosition(row, col))
                    {
                        _gameplayView.HidePuzzleTile(row, col);
                    }
                    else
                    {
                        int tileNumber = _gameplayModel.GetTileNumber(row, col);
                        _gameplayView.ShowPuzzleTile(row, col, tileNumber);
                    }
                }
            }
        }
        
        /// <summary>
        /// 更新可移动拼图块的高亮
        /// </summary>
        private void UpdateMovableTilesHighlight()
        {
            var movableTiles = _gameplayModel.GetMovableTiles();
            var positions = new int[movableTiles.Count * 2];
            
            for (int i = 0; i < movableTiles.Count; i++)
            {
                positions[i * 2] = movableTiles[i].x;
                positions[i * 2 + 1] = movableTiles[i].y;
            }
            
            _gameplayView.HighlightMovableTiles(positions);
        }
        
        /// <summary>
        /// 清理资源
        /// </summary>
        public void Dispose()
        {
            if (_gameplayModel != null)
            {
                _gameplayModel.OnMoveCountChanged -= HandleMoveCountChanged;
                _gameplayModel.OnGameWon -= HandleGameWon;
                _gameplayModel.OnTileMoved -= HandleTileMoved;
            }
        }
    }
}
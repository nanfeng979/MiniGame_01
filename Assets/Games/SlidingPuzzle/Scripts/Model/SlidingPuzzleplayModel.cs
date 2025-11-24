using System;
using UnityEngine;
using System.Collections.Generic;

namespace SlidingPuzzle.Model
{
    /// <summary>
    /// 拼图玩法模型 - 负责拼图逻辑和状态管理
    /// </summary>
    public class SlidingPuzzleplayModel
    {
        private int[,] _puzzleBoard;
        private int _gridSize;
        private int _emptyRow, _emptyCol; // 空白位置
        private bool _isGameWon;
        
        // 游戏统计
        public int MoveCount { get; private set; }
        public bool IsGameWon => _isGameWon;
        public int GridSize => _gridSize;
        public Vector2Int EmptyPosition => new Vector2Int(_emptyRow, _emptyCol);
        
        // 事件
        public event Action<int> OnMoveCountChanged;
        public event Action OnGameWon;
        public event Action<int, int, int, int> OnTileMoved; // fromRow, fromCol, toRow, toCol
        
        public void InitializePuzzle(int gridSize, int shuffleMoves = 100)
        {
            _gridSize = gridSize;
            _puzzleBoard = new int[gridSize, gridSize];
            
            // 创建已解决的拼图状态
            CreateSolvedPuzzle();
            
            // 打乱拼图
            ShufflePuzzle(shuffleMoves);
            
            // 重置统计
            MoveCount = 0;
            _isGameWon = false;
            
            Debug.Log($"GameplayModel: Puzzle initialized {gridSize}x{gridSize}, shuffled with {shuffleMoves} moves");
        }
        
        public bool TryMoveTile(int row, int col)
        {
            if (!IsValidPosition(row, col) || IsEmptyPosition(row, col))
                return false;
            
            // 检查是否可以移动到空白位置
            if (IsAdjacentToEmpty(row, col))
            {
                // 执行移动
                MoveTileToEmpty(row, col);
                return true;
            }
            
            return false;
        }
        
        public int GetTileNumber(int row, int col)
        {
            if (!IsValidPosition(row, col)) return -1;
            return _puzzleBoard[row, col];
        }
        
        public bool IsEmptyPosition(int row, int col)
        {
            return row == _emptyRow && col == _emptyCol;
        }
        
        public List<Vector2Int> GetMovableTiles()
        {
            var movableTiles = new List<Vector2Int>();
            
            // 检查空白位置的四个相邻位置
            int[] directions = { -1, 0, 1, 0, 0, -1, 0, 1 }; // 上下左右
            
            for (int i = 0; i < directions.Length; i += 2)
            {
                int newRow = _emptyRow + directions[i];
                int newCol = _emptyCol + directions[i + 1];
                
                if (IsValidPosition(newRow, newCol))
                {
                    movableTiles.Add(new Vector2Int(newRow, newCol));
                }
            }
            
            return movableTiles;
        }
        
        public void Reset()
        {
            if (_puzzleBoard != null)
            {
                InitializePuzzle(_gridSize);
            }
        }
        
        private void CreateSolvedPuzzle()
        {
            int number = 1;
            
            for (int row = 0; row < _gridSize; row++)
            {
                for (int col = 0; col < _gridSize; col++)
                {
                    if (row == _gridSize - 1 && col == _gridSize - 1)
                    {
                        // 最后一个位置是空白
                        _puzzleBoard[row, col] = 0;
                        _emptyRow = row;
                        _emptyCol = col;
                    }
                    else
                    {
                        _puzzleBoard[row, col] = number;
                        number++;
                    }
                }
            }
        }
        
        private void ShufflePuzzle(int moves)
        {
            var random = new System.Random();
            
            for (int i = 0; i < moves; i++)
            {
                var movableTiles = GetMovableTiles();
                if (movableTiles.Count > 0)
                {
                    var randomTile = movableTiles[random.Next(movableTiles.Count)];
                    MoveTileToEmpty(randomTile.x, randomTile.y, false); // 不触发事件
                }
            }
            
            // 确保拼图不是已解决状态
            if (CheckWinCondition())
            {
                ShufflePuzzle(moves); // 重新打乱
            }
        }
        
        private bool IsValidPosition(int row, int col)
        {
            return row >= 0 && row < _gridSize && col >= 0 && col < _gridSize;
        }
        
        private bool IsAdjacentToEmpty(int row, int col)
        {
            int rowDiff = Mathf.Abs(row - _emptyRow);
            int colDiff = Mathf.Abs(col - _emptyCol);
            
            return (rowDiff == 1 && colDiff == 0) || (rowDiff == 0 && colDiff == 1);
        }
        
        private void MoveTileToEmpty(int fromRow, int fromCol, bool triggerEvents = true)
        {
            // 交换拼图块和空白位置
            _puzzleBoard[_emptyRow, _emptyCol] = _puzzleBoard[fromRow, fromCol];
            _puzzleBoard[fromRow, fromCol] = 0;
            
            int oldEmptyRow = _emptyRow;
            int oldEmptyCol = _emptyCol;
            
            _emptyRow = fromRow;
            _emptyCol = fromCol;
            
            if (triggerEvents)
            {
                // 增加移动次数
                MoveCount++;
                OnMoveCountChanged?.Invoke(MoveCount);
                
                // 触发移动事件
                OnTileMoved?.Invoke(fromRow, fromCol, oldEmptyRow, oldEmptyCol);
                
                // 检查是否获胜
                if (CheckWinCondition())
                {
                    _isGameWon = true;
                    OnGameWon?.Invoke();
                    Debug.Log("Puzzle solved! Game won!");
                }
            }
        }
        
        private bool CheckWinCondition()
        {
            int expectedNumber = 1;
            
            for (int row = 0; row < _gridSize; row++)
            {
                for (int col = 0; col < _gridSize; col++)
                {
                    if (row == _gridSize - 1 && col == _gridSize - 1)
                    {
                        // 最后一个位置应该是空白(0)
                        if (_puzzleBoard[row, col] != 0)
                            return false;
                    }
                    else
                    {
                        if (_puzzleBoard[row, col] != expectedNumber)
                            return false;
                        expectedNumber++;
                    }
                }
            }
            
            return true;
        }
    }
}
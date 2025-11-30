using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using SlidingPuzzle.Model;
using SlidingPuzzle.View;
using GameHall.UI;
using GameHall;
using YUEngine.Runtime;

namespace SlidingPuzzle.Presenter
{
    /// <summary>
    /// 游戏玩法Presenter - 负责拼图玩法逻辑的MVP
    /// </summary>
    public class SlidingPuzzleplayPresenter : MonoBehaviour
    {
        // 主Presenter引用
        private SlidingPuzzlePresenter _slidingPuzzlePresenter;

        private SlidingPuzzleplayModel _gameplayModel;

        [SerializeField]
        private ISlidingPuzzleplayView _gameplayView;
        
        public void Init(SlidingPuzzlePresenter slidingPuzzlePresenter)
        {
            _slidingPuzzlePresenter = slidingPuzzlePresenter;

            _gameplayModel = new SlidingPuzzleplayModel();
            _gameplayView = GetComponentInChildren<ISlidingPuzzleplayView>();
            
            // 设置事件监听
            _gameplayModel.OnGameWon += HandleGameWon;
            _gameplayModel.OnTileMoved += HandleTileMoved;
            
            // 设置视图回调
            _gameplayView.onTileClicked += HandleTileClicked;
        }
        
        public async void StartGame(int gridSize = 3, int shuffleMoves = 100, string imagePath = null)
        {
            // 初始化游戏玩法模型
            _gameplayModel.OnStart(gridSize, shuffleMoves);

            // 初始化游戏玩法视图
            _gameplayView.SetGridSize(_gameplayModel.GridSize);
            Texture2D puzzleImage = await Helper.LoadTexture2DFromAddressablesAsync(imagePath);
            _gameplayView.SetPuzzleImage(puzzleImage);
            // 初始化视图
            _gameplayView.OnStart();
            
            // 更新视图显示
            UpdatePuzzleDisplay();
            // UpdateMovableTilesHighlight();
        }
        
        /// <summary>
        /// 处理拼图块点击
        /// </summary>
        private void HandleTileClicked(int row, int col)
        {
            if (!App.Instance.IsRunning || _gameplayModel.IsGameWon)
                return;
            
            _gameplayModel.TryMoveTile(row, col);
        }
        
        /// <summary>
        /// 处理拼图块移动
        /// </summary>
        private void HandleTileMoved(int fromRow, int fromCol, int toRow, int toCol)
        {
            // 播放移动动画
            _gameplayView.AnimateTileMove(fromRow, fromCol, toRow, toCol);
            
            // 更新显示
            UpdatePuzzleDisplay(); // TODO: 优化为只更新受影响的拼图块
            // UpdateMovableTilesHighlight();
        }
        
        /// <summary>
        /// 处理游戏胜利
        /// </summary>
        private void HandleGameWon()
        {
            // _gameplayView.ClearHighlights();
            
            App.Instance.StopGame();
            
            Debug.Log("游戏胜利");
            
            // 等待2秒后打开结束页
            StartCoroutine(ShowGameOverUIAfterDelay(2f)); // TODO: 改成task
        }
        
        /// <summary>
        /// 延迟显示结束页UI
        /// </summary>
        private IEnumerator ShowGameOverUIAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            
            // 打开结束页UI
            DynamicUIManager.Instance.OpenPopupUI<GameOverUI>((gameOverUI) =>
            {
                if (gameOverUI == null)
                {
                    Debug.LogError("Failed to load GameOverUI");
                    return;
                }

                // TODO: 不使用存字符串
                YUEvent.Once("ContinueGame" + "from GameOverUI", new Action(() =>
                {
                    Debug.Log("ContinueGame" + "from GameOverUI");

                    _slidingPuzzlePresenter.StartGame();
                }));
            });
        }
        
        /// <summary>
        /// 更新拼图显示
        /// </summary>
        private void UpdatePuzzleDisplay()
        {
            int gridSize = _gameplayModel.GridSize;
            
            for (int row = 0; row < gridSize; row++)
            {
                for (int col = 0; col < gridSize; col++)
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
        /// 暂时不使用高亮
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
                _gameplayModel.OnGameWon -= HandleGameWon;
                _gameplayModel.OnTileMoved -= HandleTileMoved;
            }

            if (_gameplayView != null)
            {
                _gameplayView.onTileClicked -= HandleTileClicked;
            }
        }
    }
}
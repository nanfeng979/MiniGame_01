using UnityEngine;
using UnityEngine.UI;
using SlidingPuzzle.View;
using System.Collections.Generic;
using System.Collections;

namespace SlidingPuzzle.View
{
    /// <summary>
    /// 游戏玩法视图实现 - 拼图板UI实现
    /// </summary>
    public class SlidingPuzzleplayView : MonoBehaviour, ISlidingPuzzleplayView
    {
        [Header("Puzzle Board")]
        [SerializeField] private Transform puzzleBoardParent;
        [SerializeField] private GameObject tilePrefab;
        [SerializeField] private AnimationCurve moveAnimationCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        
        [Header("Effects")]
        [SerializeField] private GameObject winEffectPrefab;
        [SerializeField] private Color highlightColor = Color.yellow;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private float tileSpacing = 5f;
        
        private GameObject[,] _tileObjects;
        private Button[,] _tileButtons;
        private Image[,] _tileImages;
        private int _gridSize;
        private System.Action<int, int> _onTileClicked;
        private GameObject _winEffect;
        private RectTransform _puzzleBoardRect;
        private Vector2 _tileSize;
        private Dictionary<int, Sprite> _tileSprites = new Dictionary<int, Sprite>();

        public void SetGridSize(int gridSize)
        {
            _gridSize = gridSize;
        }
        
        public void SetPuzzleImage(Texture2D puzzleImage)
        {
            _tileSprites.Clear();
            if (puzzleImage == null) return;
            
            // 切割图片
            int tileWidth = puzzleImage.width / _gridSize;
            int tileHeight = puzzleImage.height / _gridSize;
            
            int id = 1;
            // 注意：纹理坐标原点在左下角，而我们的网格(0,0)在左上角
            // 所以行遍历要从上到下（y从大到小）
            for (int row = 0; row < _gridSize; row++)
            {
                for (int col = 0; col < _gridSize; col++)
                {
                    // 最后一个位置留空，不需要图片
                    if (row == _gridSize - 1 && col == _gridSize - 1)
                    {
                        continue;
                    }
                    
                    // 计算纹理坐标
                    // y坐标：总高度 - (当前行+1)*块高度
                    int y = puzzleImage.height - (row + 1) * tileHeight;
                    int x = col * tileWidth;
                    
                    Rect rect = new Rect(x, y, tileWidth, tileHeight);
                    Sprite sprite = Sprite.Create(puzzleImage, rect, new Vector2(0.5f, 0.5f));
                    sprite.name = $"TileSprite_{id}";
                    
                    _tileSprites[id] = sprite;
                    id++;
                }
            }
        }

        public void InitPuzzleBoard()
        {
            _puzzleBoardRect = puzzleBoardParent != null ? puzzleBoardParent.GetComponent<RectTransform>() : null;
            
            if (_puzzleBoardRect == null)
            {
                Debug.LogWarning("GameplayView: Puzzle board parent must have a RectTransform.");
                return;
            }
            
            _tileSize = CalculateTileSize();
            
            // 清理旧的拼图块
            ClearExistingTiles();
            
            // 初始化拼图块数组
            _tileObjects = new GameObject[_gridSize, _gridSize];
            _tileButtons = new Button[_gridSize, _gridSize];
            _tileImages = new Image[_gridSize, _gridSize];
            
            // 创建拼图块
            for (int row = 0; row < _gridSize; row++)
            {
                for (int col = 0; col < _gridSize; col++)
                {
                    CreateTile(row, col);
                }
            }
            
            Debug.Log($"GameplayView: Puzzle board initialized with {_gridSize}x{_gridSize} grid");
        }
        
        public void ShowPuzzleTile(int row, int col, int tileNumber)
        {
            if (!IsValidPosition(row, col)) return;
            
            var tileObj = _tileObjects[row, col];
            var button = _tileButtons[row, col];
            var image = _tileImages[row, col];
            
            if (tileObj != null)
            {
                tileObj.SetActive(true);
                
                // 设置拼图块显示的数字（可选，如果有了图片可能不需要数字，或者作为辅助显示）
                var text = tileObj.GetComponentInChildren<Text>();
                if (text != null)
                {
                    // 如果有图片，隐藏数字，否则显示数字
                    bool hasImage = _tileSprites.ContainsKey(tileNumber);
                    text.text = hasImage ? "" : tileNumber.ToString();
                }
                
                // 设置图片
                if (image != null && _tileSprites.ContainsKey(tileNumber))
                {
                    image.sprite = _tileSprites[tileNumber];
                    image.color = Color.white; // 确保图片可见
                }
                else if (image != null)
                {
                    // 如果没有对应的图片，恢复默认状态（比如显示背景色）
                    image.sprite = null; 
                }
                
                // 确保按钮可以交互
                if (button != null)
                {
                    button.interactable = true;
                }
            }
        }
        
        public void HidePuzzleTile(int row, int col)
        {
            if (!IsValidPosition(row, col)) return;
            
            var tileObj = _tileObjects[row, col];
            var button = _tileButtons[row, col];
            
            if (tileObj != null)
            {
                tileObj.SetActive(false);
                
                // 确保隐藏的位置（空白位置）的按钮不可交互
                if (button != null)
                {
                    button.interactable = false;
                }
            }
        }
        
        public void AnimateTileMove(int fromRow, int fromCol, int toRow, int toCol, float duration = 0.2f)
        {
            if (!IsValidPosition(fromRow, fromCol) || !IsValidPosition(toRow, toCol)) return;
            
            var fromTile = _tileObjects[fromRow, fromCol];
            if (fromTile == null || _puzzleBoardRect == null) return;

            var fromRect = fromTile.GetComponent<RectTransform>();
            if (fromRect != null)
            {
                Vector3 targetWorldPosition = CalculateWorldPosition(toRow, toCol);
                Vector2 targetAnchoredPosition = GetTileAnchoredPosition(toRow, toCol);
                StartCoroutine(AnimateTileCoroutine(fromRect, targetWorldPosition, targetAnchoredPosition, duration));
            }

            // 交换数组中的位置并同步隐藏块的位置
            SwapTileObjects(fromRow, fromCol, toRow, toCol);
        }
        
        private Vector3 CalculateWorldPosition(int row, int col)
        {
            if (_puzzleBoardRect == null) return Vector3.zero;
            Vector2 anchored = GetTileAnchoredPosition(row, col);
            Vector3 localPosition = new Vector3(anchored.x, anchored.y, 0f);
            return _puzzleBoardRect.TransformPoint(localPosition);
        }
        
        public void HighlightMovableTiles(int[] movablePositions)
        {
            ClearHighlights();
            
            for (int i = 0; i < movablePositions.Length; i += 2)
            {
                if (i + 1 < movablePositions.Length)
                {
                    int row = movablePositions[i];
                    int col = movablePositions[i + 1];
                    
                    if (IsValidPosition(row, col) && _tileImages[row, col] != null)
                    {
                        _tileImages[row, col].color = highlightColor;
                    }
                }
            }
        }
        
        public void ClearHighlights()
        {
            for (int row = 0; row < _gridSize; row++)
            {
                for (int col = 0; col < _gridSize; col++)
                {
                    if (_tileImages[row, col] != null)
                    {
                        _tileImages[row, col].color = normalColor;
                    }
                }
            }
        }
        
        public void ShowWinAnimation()
        {
            if (winEffectPrefab != null && _winEffect == null)
            {
                _winEffect = Instantiate(winEffectPrefab, puzzleBoardParent);
            }
        }
        
        public void HideWinAnimation()
        {
            if (_winEffect != null)
            {
                Destroy(_winEffect);
                _winEffect = null;
            }
        }
        
        public void SetTileClickCallback(System.Action<int, int> onTileClicked)
        {
            _onTileClicked = onTileClicked;
        }
        
        private void CreateTile(int row, int col)
        {
            if (tilePrefab == null || puzzleBoardParent == null) return;
            
            var tileObj = Instantiate(tilePrefab, puzzleBoardParent);
            tileObj.name = $"Tile_{row}_{col}";
            
            // 计算网格位置
            CalculateAndSetTilePosition(tileObj, row, col);
            
            // 设置按钮回调
            var button = tileObj.GetComponent<Button>();
            if (button != null)
            {
                // 关键修复：捕获GameObject引用而不是坐标
                // 因为Tile移动后坐标会变，但GameObject引用不变
                GameObject capturedObj = tileObj;
                button.onClick.AddListener(() => HandleTileObjectClicked(capturedObj));
            }
            
            // 获取组件引用
            _tileObjects[row, col] = tileObj;
            _tileButtons[row, col] = button;
            _tileImages[row, col] = tileObj.GetComponent<Image>();
        }
        
        private void HandleTileObjectClicked(GameObject tileObj)
        {
            // 遍历查找当前点击的Tile在网格中的位置
            for (int r = 0; r < _gridSize; r++)
            {
                for (int c = 0; c < _gridSize; c++)
                {
                    if (_tileObjects[r, c] == tileObj)
                    {
                        _onTileClicked?.Invoke(r, c);
                        return;
                    }
                }
            }
        }
        
        private void CalculateAndSetTilePosition(GameObject tileObj, int row, int col)
        {
            if (_puzzleBoardRect == null) return;
            RectTransform tileRect = tileObj.GetComponent<RectTransform>();
            if (tileRect == null) return;

            if (_tileSize == Vector2.zero)
            {
                _tileSize = CalculateTileSize();
            }

            tileRect.sizeDelta = _tileSize;
            tileRect.anchoredPosition = GetTileAnchoredPosition(row, col);
        }

        private Vector2 CalculateTileSize()
        {
            if (_puzzleBoardRect == null || _gridSize <= 0) return Vector2.zero;

            float parentWidth = _puzzleBoardRect.rect.width;
            float parentHeight = _puzzleBoardRect.rect.height;

            float totalSpacing = tileSpacing * Mathf.Max(0, _gridSize - 1);
            float availableWidth = Mathf.Max(0f, parentWidth - totalSpacing);
            float availableHeight = Mathf.Max(0f, parentHeight - totalSpacing);
            float tileWidth = (_gridSize > 0) ? availableWidth / _gridSize : 0f;
            float tileHeight = (_gridSize > 0) ? availableHeight / _gridSize : 0f;

            return new Vector2(tileWidth, tileHeight);
        }

        private Vector2 GetTileAnchoredPosition(int row, int col)
        {
            if (_puzzleBoardRect == null) return Vector2.zero;

            if (_tileSize == Vector2.zero)
            {
                _tileSize = CalculateTileSize();
            }

            float parentWidth = _puzzleBoardRect.rect.width;
            float parentHeight = _puzzleBoardRect.rect.height;

            float startX = -(parentWidth - _tileSize.x) * 0.5f;
            float startY = (parentHeight - _tileSize.y) * 0.5f;

            float posX = startX + col * (_tileSize.x + tileSpacing);
            float posY = startY - row * (_tileSize.y + tileSpacing);

            return new Vector2(posX, posY);
        }
        
        private void OnTileClicked(int row, int col)
        {
            _onTileClicked?.Invoke(row, col);
        }
        
        private void ClearExistingTiles()
        {
            if (puzzleBoardParent == null) return;
            
            for (int i = puzzleBoardParent.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(puzzleBoardParent.GetChild(i).gameObject);
            }

            _tileSize = Vector2.zero;
        }
        
        private bool IsValidPosition(int row, int col)
        {
            return row >= 0 && row < _gridSize && col >= 0 && col < _gridSize;
        }
        
        private void SwapTileObjects(int fromRow, int fromCol, int toRow, int toCol)
        {
            // 交换GameObject引用
            var tempObj = _tileObjects[fromRow, fromCol];
            _tileObjects[fromRow, fromCol] = _tileObjects[toRow, toCol];
            _tileObjects[toRow, toCol] = tempObj;
            
            // 交换Button引用
            var tempButton = _tileButtons[fromRow, fromCol];
            _tileButtons[fromRow, fromCol] = _tileButtons[toRow, toCol];
            _tileButtons[toRow, toCol] = tempButton;
            
            // 交换Image引用
            var tempImage = _tileImages[fromRow, fromCol];
            _tileImages[fromRow, fromCol] = _tileImages[toRow, toCol];
            _tileImages[toRow, toCol] = tempImage;

            // 将新的空白tile同步到正确位置，避免后续目标位置计算错误
            var emptyTile = _tileObjects[fromRow, fromCol];
            if (emptyTile != null)
            {
                var emptyRect = emptyTile.GetComponent<RectTransform>();
                if (emptyRect != null)
                {
                    if (_tileSize == Vector2.zero)
                    {
                        _tileSize = CalculateTileSize();
                    }
                    emptyRect.sizeDelta = _tileSize;
                    emptyRect.anchoredPosition = GetTileAnchoredPosition(fromRow, fromCol);
                }
            }
        }
        
        private IEnumerator AnimateTileCoroutine(RectTransform tileRect, Vector3 targetWorldPosition, Vector2 targetAnchoredPosition, float duration)
        {
            Vector3 startPosition = tileRect.position;
            float elapsed = 0f;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float progress = moveAnimationCurve.Evaluate(elapsed / duration);
                tileRect.position = Vector3.Lerp(startPosition, targetWorldPosition, progress);
                yield return null;
            }
            
            tileRect.position = targetWorldPosition;
            tileRect.anchoredPosition = targetAnchoredPosition;
        }
    }
}
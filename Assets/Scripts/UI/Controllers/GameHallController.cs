using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GameHall;
using GameHall.Games;

namespace GameHall
{
    /// <summary>
    /// 游戏大厅控制器，管理游戏列表和界面
    /// </summary>
    public class GameHallController : MonoBehaviour
    {
        private static GameHallController _instance;
        public static GameHallController Instance => _instance;

        [Header("UI References")]
        [SerializeField]
        private ScrollRect gameListScrollRect;
        [SerializeField]
        private Transform gameListContainer;
        [SerializeField]
        private GameItemUI gameItemPrefab;

        [Header("Game Configuration")]
        [SerializeField]
        private List<GameInfo> availableGames = new List<GameInfo>();

        private List<GameItemUI> _instantiatedGameItems = new List<GameItemUI>();

        void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            InitializeGameList();
        }

        /// <summary>
        /// 初始化游戏列表
        /// </summary>
        private void InitializeGameList()
        {
            if (gameItemPrefab == null || gameListContainer == null)
            {
                Debug.LogError("GameHallController: Missing required references!");
                return;
            }

            // 清空现有项
            ClearGameItems();

            // 如果没有配置游戏，添加示例游戏
            if (availableGames.Count == 0)
            {
                SetupDefaultGames();
            }

            // 创建游戏项UI
            foreach (var gameInfo in availableGames)
            {
                CreateGameItem(gameInfo);
            }
        }

        /// <summary>
        /// 设置默认游戏列表（用于测试）
        /// </summary>
        private void SetupDefaultGames()
        {
            availableGames.Add(new GameInfo("rhythm_demo", "节拍游戏", "测试节拍反应的音乐游戏"));
            availableGames.Add(new GameInfo("slidePuzzle_game", "滑块拼图游戏", "经典益智滑块拼图游戏"));
            availableGames.Add(new GameInfo("memory_game", "记忆游戏", "挑战你的记忆力"));
        }

        /// <summary>
        /// 创建游戏项UI
        /// </summary>
        private void CreateGameItem(GameInfo gameInfo)
        {
            var gameItem = Instantiate(gameItemPrefab, gameListContainer);
            gameItem.SetGameInfo(gameInfo);
            gameItem.OnGameSelected += OnGameSelected;
            _instantiatedGameItems.Add(gameItem);
        }

        /// <summary>
        /// 清空游戏项
        /// </summary>
        private void ClearGameItems()
        {
            foreach (var item in _instantiatedGameItems)
            {
                if (item != null)
                {
                    item.OnGameSelected -= OnGameSelected;
                    DestroyImmediate(item.gameObject);
                }
            }
            _instantiatedGameItems.Clear();
        }

        /// <summary>
        /// 处理游戏选择事件
        /// </summary>
        private void OnGameSelected(GameInfo gameInfo)
        {
            Debug.Log($"Selected game: {gameInfo.gameName} (ID: {gameInfo.gameId})");
            
            // 这里将来实现游戏启动逻辑
            StartGame(gameInfo);
        }

        /// <summary>
        /// 启动选中的游戏
        /// </summary>
        private void StartGame(GameInfo gameInfo)
        {
            // 隐藏游戏大厅
            UILayerManager.Instance?.ShowLayer(UILayer.GameHall, false);
            
            // 显示游戏层
            UILayerManager.Instance?.ShowLayer(UILayer.Game, true);
            
            // 根据游戏ID启动对应游戏
            switch (gameInfo.gameId)
            {
                case "rhythm_demo":
                    StartRhythmGame();
                    break;
                case "slidePuzzle_game":
                    StartSlidePuzzleGame();
                    break;
                default:
                    Debug.LogWarning($"Game '{gameInfo.gameId}' not implemented yet!");
                    // 暂时回到大厅
                    ReturnToHall();
                    break;
            }
        }

        /// <summary>
        /// 启动节拍游戏
        /// </summary>
        private void StartRhythmGame()
        {
            // 使用动态UI管理器异步打开示例游戏UI
            var uiManager = FindObjectOfType<GameHall.UI.DynamicUIManager>();
            if (uiManager == null)
            {
                Debug.LogError("DynamicUIManager instance not found!");
                ReturnToHall();
                return;
            }

            var gameCanvas = UILayerManager.Instance?.GetCanvas(UILayer.Game);
            
            // 异步加载UI
            uiManager.OpenUI<RhythmGameUI>((exampleGameUI) =>
            {
                if (exampleGameUI == null)
                {
                    Debug.LogError("Failed to start Example Game!");
                    ReturnToHall();
                    return;
                }
                
                Debug.Log("Example Game started successfully via DynamicUIManager!");
            }, gameCanvas?.transform);
        }

        /// <summary>
        /// 启动滑块拼图游戏
        /// </summary>
        private void StartSlidePuzzleGame()
        {
            // 使用动态UI管理器异步打开拼图游戏UI
            var uiManager = FindObjectOfType<GameHall.UI.DynamicUIManager>();
            if (uiManager == null)
            {
                Debug.LogError("DynamicUIManager instance not found!");
                ReturnToHall();
                return;
            }

            var gameCanvas = UILayerManager.Instance?.GetCanvas(UILayer.Game);
            
            // 异步加载UI
            uiManager.OpenUI<SlidingPuzzleUI>((slidingPuzzleUI) =>
            {
                if (slidingPuzzleUI == null)
                {
                    Debug.LogError("Failed to start Slide Puzzle Game!");
                    ReturnToHall();
                    return;
                }
                
                Debug.Log("Slide Puzzle Game started successfully via DynamicUIManager!");
            }, gameCanvas?.transform);
        }

        /// <summary>
        /// 返回游戏大厅
        /// </summary>
        public void ReturnToHall()
        {
            UILayerManager.Instance?.ShowLayer(UILayer.Game, false);
            UILayerManager.Instance?.ShowLayer(UILayer.GameHall, true);
        }

        private void OnDestroy()
        {
            ClearGameItems();
        }
    }
}
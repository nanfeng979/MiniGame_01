using UnityEngine;
using YUEngine.Runtime;

namespace GameHall
{
    /// <summary>
    /// 游戏大厅入口脚本，负责初始化整个大厅系统
    /// </summary>
    public class GameHallEntry : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private UILayerManager uiLayerManager;
        
        [SerializeField]
        private GameHallController gameHallController;

        private void Awake()
        {
            // 确保UI层级管理器优先初始化
            if (uiLayerManager == null)
            {
                uiLayerManager = FindObjectOfType<UILayerManager>();
            }

            if (uiLayerManager == null)
            {
                Debug.LogError("GameHallEntry: UILayerManager not found!");
                enabled = false;
                return;
            }

            YUObjectPool.SetHelper(new DefaultObjectPoolHelperGeneric());
            YUAssetsHandle.SetLoader(new AddressableAssetLoader());
            YUEvent.SetHelper(new DefaultEventHelper());
        }

        private void Start()
        {
            // 初始化时显示游戏大厅，隐藏其他层级
            uiLayerManager.ShowLayer(UILayer.GameHall, true);
            uiLayerManager.ShowLayer(UILayer.Game, false);
            uiLayerManager.ShowLayer(UILayer.Popup, false);
            uiLayerManager.ShowLayer(UILayer.Toast, false);
        }

        /// <summary>
        /// 返回大厅（供其他系统调用）
        /// </summary>
        public void ReturnToHall()
        {
            if (gameHallController != null)
            {
                gameHallController.ReturnToHall();
            }
        }
    }
}
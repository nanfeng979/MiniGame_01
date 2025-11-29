using UnityEngine;

namespace GameHall
{
    /// <summary>
    /// 游戏大厅入口脚本，负责初始化整个大厅系统
    /// </summary>
    public class GameHallEntry : MonoBehaviour
    {
        [Header("References")]
        
        [SerializeField]
        private GameHallController gameHallController;

        private void Start()
        {
            // 初始化时显示游戏大厅，隐藏其他层级
            UILayerManager.Instance.HideLayersAbove(UILayer.GameHall);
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
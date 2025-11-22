using UnityEngine;

namespace GameHall
{
    /// <summary>
    /// UI层级枚举，数值越大层级越高
    /// </summary>
    public enum UILayer
    {
        Background = 0,    // 背景层
        GameHall = 100,    // 游戏大厅层
        Game = 200,        // 游戏层  
        Dialog = 300,      // 弹窗层
        Toast = 400        // 提示层（最顶层）
    }

    /// <summary>
    /// UI层级管理器，负责管理不同层级的Canvas
    /// </summary>
    public class UILayerManager : MonoBehaviour
    {
        [Header("Canvas References")]
        [SerializeField]
        private Canvas backgroundCanvas;
        [SerializeField]
        private Canvas gameHallCanvas;
        [SerializeField]
        private Canvas gameCanvas;
        [SerializeField]
        private Canvas dialogCanvas;
        [SerializeField]
        private Canvas toastCanvas;

        private static UILayerManager _instance;
        
        public static UILayerManager Instance => _instance;

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeLayers();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitializeLayers()
        {
            SetCanvasLayer(backgroundCanvas, UILayer.Background);
            SetCanvasLayer(gameHallCanvas, UILayer.GameHall);
            SetCanvasLayer(gameCanvas, UILayer.Game);
            SetCanvasLayer(dialogCanvas, UILayer.Dialog);
            SetCanvasLayer(toastCanvas, UILayer.Toast);
        }

        private void SetCanvasLayer(Canvas canvas, UILayer layer)
        {
            if (canvas != null)
            {
                canvas.sortingOrder = (int)layer;
            }
        }

        public Canvas GetCanvas(UILayer layer)
        {
            return layer switch
            {
                UILayer.Background => backgroundCanvas,
                UILayer.GameHall => gameHallCanvas,
                UILayer.Game => gameCanvas,
                UILayer.Dialog => dialogCanvas,
                UILayer.Toast => toastCanvas,
                _ => gameHallCanvas
            };
        }

        public void ShowLayer(UILayer layer, bool show = true)
        {
            var canvas = GetCanvas(layer);
            if (canvas != null)
            {
                canvas.gameObject.SetActive(show);
            }
        }
    }
}
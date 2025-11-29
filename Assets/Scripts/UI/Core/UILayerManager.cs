using System.Collections.Generic;
using UnityEngine;
using GameHall.UI;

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
        Popup = 300,      // 弹窗层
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
        private Canvas popupCanvas;
        [SerializeField]
        private Canvas toastCanvas;

        // 记录每个layer下的所有UI
        private readonly Dictionary<UILayer, List<IDynamicUI>> _layerUIs = new Dictionary<UILayer, List<IDynamicUI>>
        {
            { UILayer.Background, new List<IDynamicUI>() },
            { UILayer.GameHall, new List<IDynamicUI>() },
            { UILayer.Game, new List<IDynamicUI>() },
            { UILayer.Popup, new List<IDynamicUI>() },
            { UILayer.Toast, new List<IDynamicUI>() }
        };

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
            SetCanvasLayer(popupCanvas, UILayer.Popup);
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
                UILayer.Popup => popupCanvas,
                UILayer.Toast => toastCanvas,
                _ => gameHallCanvas
            };
        }

        /// <summary>
        /// 注册UI到指定层级
        /// </summary>
        public void RegisterUI(UILayer layer, IDynamicUI ui)
        {
            if (ui != null && !_layerUIs[layer].Contains(ui))
            {
                _layerUIs[layer].Add(ui);
            }
        }

        /// <summary>
        /// 从指定层级移除UI
        /// </summary>
        public void UnregisterUI(UILayer layer, IDynamicUI ui)
        {
            if (ui != null && _layerUIs.ContainsKey(layer))
            {
                _layerUIs[layer].Remove(ui);
            }
        }

        /// <summary>
        /// 隐藏指定层级下的所有UI
        /// </summary>
        public void HideLayerUIs(UILayer layer)
        {
            if (_layerUIs.TryGetValue(layer, out var uiList))
            {
                // 使用ToArray避免在遍历时修改集合
                foreach (var ui in uiList.ToArray())
                {
                    if (ui != null && ui.IsVisible)
                    {
                        ui.HideUI();
                    }
                }
            }
        }

        /// <summary>
        /// 隐藏指定层级之后的所有层级的所有UI
        /// 例如：指定GameHall层，则Game、Popup、Toast层的所有UI都会被隐藏
        /// </summary>
        public void HideLayersAbove(UILayer layer)
        {
            int layerValue = (int)layer;
            
            foreach (UILayer targetLayer in System.Enum.GetValues(typeof(UILayer)))
            {
                if ((int)targetLayer > layerValue)
                {
                    HideLayerUIs(targetLayer);
                }
            }
        }
    }
}
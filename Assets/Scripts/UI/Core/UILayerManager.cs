using System.Collections.Generic;
using GameHall.UI;
using UnityEngine;

namespace GameHall
{
    /// <summary>
    /// UI层级管理器，负责管理不同层级的Canvas
    /// </summary>
    public class UILayerManager : MonoBehaviour
    {
        // 缓存各层级的UILayerComponent
        private readonly Dictionary<UILayer, UILayerComponent> _layerComponents = new Dictionary<UILayer, UILayerComponent>();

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

        /// <summary>
        /// 遍历子节点初始化各层级的Canvas和UILayerComponent
        /// </summary>
        private void InitializeLayers()
        {
            // 清空缓存
            _layerComponents.Clear();

            // 获取所有子节点的Canvas和UILayerComponent
            var layerComponents = GetComponentsInChildren<UILayerComponent>(true);
            
            foreach (var layerComponent in layerComponents)
            {
                var canvas = layerComponent.GetComponent<Canvas>();
                if (canvas != null)
                {
                    // 设置Canvas的sortingOrder
                    canvas.sortingOrder = (int)layerComponent.Layer;
                    
                    // 缓存UILayerComponent
                    if (!_layerComponents.ContainsKey(layerComponent.Layer))
                    {
                        _layerComponents[layerComponent.Layer] = layerComponent;
                    }
                }
            }
        }

        /// <summary>
        /// 获取指定层级的UILayerComponent
        /// </summary>
        public UILayerComponent GetLayerComponent(UILayer layer)
        {
            _layerComponents.TryGetValue(layer, out var layerComponent);
            return layerComponent;
        }

        /// <summary>
        /// 注册UI到指定层级
        /// </summary>
        public void RegisterUI(UILayer layer, IDynamicUI ui)
        {
            var layerComponent = GetLayerComponent(layer);
            layerComponent?.RegisterUI(ui);
        }

        /// <summary>
        /// 从指定层级移除UI
        /// </summary>
        public void UnregisterUI(UILayer layer, IDynamicUI ui)
        {
            var layerComponent = GetLayerComponent(layer);
            layerComponent?.UnregisterUI(ui);
        }

        /// <summary>
        /// 隐藏指定层级下的所有UI
        /// </summary>
        public void HideLayerUIs(UILayer layer)
        {
            var layerComponent = GetLayerComponent(layer);
            layerComponent?.HideAllUIs();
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
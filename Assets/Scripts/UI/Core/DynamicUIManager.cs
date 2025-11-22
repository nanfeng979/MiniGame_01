using System;
using System.Collections.Generic;
using UnityEngine;
using YUEngine.Runtime;

namespace GameHall.UI
{
    /// <summary>
    /// 动态UI管理器，负责加载、缓存和管理UI预制体
    /// </summary>
    public class DynamicUIManager : MonoBehaviour
    {
        private static DynamicUIManager _instance;
        public static DynamicUIManager Instance => _instance;

        // UI缓存字典，key为UI类型，value为UI实例
        private readonly Dictionary<Type, IDynamicUI> _uiCache = new Dictionary<Type, IDynamicUI>();

        // 默认UI父节点
        [Header("UI Container")]
        [SerializeField]
        private Transform defaultUIContainer;

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
                
                if (YUAssetsHandle.GetCurrentLoader() == null)
                {
                    YUAssetsHandle.UseAddressableLoader();
                    Debug.Log("[DynamicUIManager] Initialized with default Addressable loader");
                }
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// 异步打开UI（如果未加载则加载，如果已加载则显示）
        /// </summary>
        /// <typeparam name="T">UI组件类型</typeparam>
        /// <param name="onLoaded">加载完成回调</param>
        /// <param name="parent">指定父节点，null则使用默认容器</param>
        public void OpenUI<T>(System.Action<T> onLoaded, Transform parent = null) where T : DynamicUIBase
        {
            var uiType = typeof(T);

            // 检查缓存中是否已有该UI
            if (_uiCache.TryGetValue(uiType, out var cachedUI))
            {
                // 如果已经初始化，直接显示
                if (cachedUI.IsInitialized)
                {
                    cachedUI.ShowUI();
                    onLoaded?.Invoke(cachedUI as T);
                    return;
                }
            }

            // 需要异步加载新的UI
            LoadUIAsync<T>(parent, onLoaded);
        }

        /// <summary>
        /// 同步打开UI（保留给需要同步加载的场景）
        /// </summary>
        /// <typeparam name="T">UI组件类型</typeparam>
        /// <param name="parent">指定父节点，null则使用默认容器</param>
        /// <returns>UI实例</returns>
        public T OpenUISync<T>(Transform parent = null) where T : DynamicUIBase
        {
            var uiType = typeof(T);

            // 检查缓存中是否已有该UI
            if (_uiCache.TryGetValue(uiType, out var cachedUI))
            {
                // 如果已经初始化，直接显示
                if (cachedUI.IsInitialized)
                {
                    cachedUI.ShowUI();
                    return cachedUI as T;
                }
            }

            // 需要加载新的UI
            return LoadUISync<T>(parent);
        }

        /// <summary>
        /// 关闭UI（隐藏但不销毁）
        /// </summary>
        /// <typeparam name="T">UI组件类型</typeparam>
        public void CloseUI<T>() where T : DynamicUIBase
        {
            var uiType = typeof(T);
            if (_uiCache.TryGetValue(uiType, out var ui))
            {
                ui.HideUI();
            }
        }

        /// <summary>
        /// 销毁UI（从缓存中移除并销毁GameObject）
        /// </summary>
        /// <typeparam name="T">UI组件类型</typeparam>
        public void DestroyUI<T>() where T : DynamicUIBase
        {
            var uiType = typeof(T);
            if (_uiCache.TryGetValue(uiType, out var ui))
            {
                _uiCache.Remove(uiType);
                if (ui.UIRoot != null)
                {
                    // 获取UI路径用于资源卸载
                    var uiPathAttribute = uiType.GetCustomAttributes(typeof(UIPathAttribute), false);
                    if (uiPathAttribute.Length > 0)
                    {
                        var pathAttribute = uiPathAttribute[0] as UIPathAttribute;
                        YUAssetsHandle.Unload(pathAttribute.uiPath);
                    }
                    
                    Destroy(ui.UIRoot);
                }
            }
        }

        /// <summary>
        /// 获取已缓存的UI实例
        /// </summary>
        /// <typeparam name="T">UI组件类型</typeparam>
        /// <returns>UI实例，如果未缓存则返回null</returns>
        public T GetUI<T>() where T : MonoBehaviour, IDynamicUI
        {
            var uiType = typeof(T);
            return _uiCache.TryGetValue(uiType, out var ui) ? ui as T : null;
        }

        /// <summary>
        /// 检查UI是否已加载并可见
        /// </summary>
        /// <typeparam name="T">UI组件类型</typeparam>
        /// <returns>true如果UI已加载且可见</returns>
        public bool IsUIVisible<T>() where T : MonoBehaviour, IDynamicUI
        {
            var ui = GetUI<T>();
            return ui != null && ui.IsVisible;
        }

        /// <summary>
        /// 异步加载UI预制体
        /// </summary>
        private void LoadUIAsync<T>(Transform parent, System.Action<T> onLoaded) where T : MonoBehaviour, IDynamicUI
        {
            // 使用反射获取UIPathAttribute
            var uiType = typeof(T);
            var uiPathAttribute = uiType.GetCustomAttributes(typeof(UIPathAttribute), false);
            
            if (uiPathAttribute.Length == 0)
            {
                Debug.LogError($"DynamicUIManager: UI class {uiType.Name} is missing UIPathAttribute!");
                onLoaded?.Invoke(null);
                return;
            }

            var pathAttribute = uiPathAttribute[0] as UIPathAttribute;
            var uiPath = pathAttribute.uiPath;

            // 使用YUAssetsHandle异步加载预制体
            YUAssetsHandle.LoadAsync<GameObject>(uiPath, (prefab) =>
            {
                if (prefab == null)
                {
                    Debug.LogError($"DynamicUIManager: Failed to async load UI prefab at path: {uiPath} using {YUAssetsHandle.GetLoaderName()} loader");
                    onLoaded?.Invoke(null);
                    return;
                }

                // 在主线程中实例化预制体
                var container = parent != null ? parent : defaultUIContainer;
                if (container == null)
                {
                    Debug.LogWarning("DynamicUIManager: No UI container specified, using scene root.");
                    container = null;
                }

                var uiInstance = Instantiate(prefab, container);
                var uiComponent = uiInstance.GetComponent<T>();

                if (uiComponent == null)
                {
                    Debug.LogError($"DynamicUIManager: Prefab at {uiPath} does not have component {typeof(T).Name}");
                    Destroy(uiInstance);
                    onLoaded?.Invoke(null);
                    return;
                }

                // 缓存UI实例
                _uiCache[typeof(T)] = uiComponent;

                // 初始化UI
                uiComponent.InitUI();
                uiComponent.ShowUI();

                onLoaded?.Invoke(uiComponent);
            });
        }

        /// <summary>
        /// 同步加载UI预制体（重命名原有的LoadUI方法）
        /// </summary>
        private T LoadUISync<T>(Transform parent = null) where T : MonoBehaviour, IDynamicUI
        {
            // 使用反射获取UIPathAttribute
            var uiType = typeof(T);
            var uiPathAttribute = uiType.GetCustomAttributes(typeof(UIPathAttribute), false);
            
            if (uiPathAttribute.Length == 0)
            {
                Debug.LogError($"DynamicUIManager: UI class {uiType.Name} is missing UIPathAttribute!");
                return null;
            }

            var pathAttribute = uiPathAttribute[0] as UIPathAttribute;
            var uiPath = pathAttribute.uiPath;

            // 使用YUAssetsHandle加载预制体
            var prefab = YUAssetsHandle.Load<GameObject>(uiPath);
            if (prefab == null)
            {
                Debug.LogError($"DynamicUIManager: Failed to load UI prefab at path: {uiPath} using {YUAssetsHandle.GetLoaderName()} loader");
                return null;
            }

            // 实例化预制体
            var container = parent != null ? parent : defaultUIContainer;
            if (container == null)
            {
                Debug.LogWarning("DynamicUIManager: No UI container specified, using scene root.");
                container = null;
            }

            var uiInstance = Instantiate(prefab, container);
            var uiComponent = uiInstance.GetComponent<T>();

            if (uiComponent == null)
            {
                Debug.LogError($"DynamicUIManager: Prefab at {uiPath} does not have component {typeof(T).Name}");
                Destroy(uiInstance);
                return null;
            }

            // 缓存UI实例
            _uiCache[typeof(T)] = uiComponent;

            // 初始化UI
            uiComponent.InitUI();
            uiComponent.ShowUI();

            return uiComponent;
        }

        /// <summary>
        /// 清空所有UI缓存
        /// </summary>
        public void ClearAllUI()
        {
            foreach (var ui in _uiCache.Values)
            {
                if (ui.UIRoot != null)
                {
                    Destroy(ui.UIRoot);
                }
            }
            _uiCache.Clear();
            
            // 卸载所有资源
            YUAssetsHandle.UnloadAll();
            Debug.Log("[DynamicUIManager] All UI and assets cleared");
        }

        private void OnDestroy()
        {
            ClearAllUI();
        }
    }
}
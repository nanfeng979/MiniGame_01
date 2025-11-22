using System;
using UnityEngine;

namespace YUEngine.Runtime
{
    /// <summary>
    /// YUEngine 资源处理系统，支持多种资源加载方式
    /// 可以通过切换不同的helper来使用不同的资源加载策略
    /// </summary>
    public static class YUAssetsHandle
    {
        private static IAssetLoader s_AssetLoader;

        /// <summary>
        /// 设置资源加载器
        /// </summary>
        /// <param name="assetLoader">资源加载器实例</param>
        public static void SetLoader(IAssetLoader assetLoader)
        {
            if (s_AssetLoader != null && s_AssetLoader != assetLoader)
            {
                Debug.Log($"[YUAssetsHandle] Switching from {s_AssetLoader.LoaderName} to {assetLoader?.LoaderName ?? "null"}");
                s_AssetLoader.UnloadAll();
            }

            s_AssetLoader = assetLoader;
            
            if (s_AssetLoader != null)
            {
                Debug.Log($"[YUAssetsHandle] Asset loader set to: {s_AssetLoader.LoaderName}");
            }
        }

        /// <summary>
        /// 获取当前使用的资源加载器
        /// </summary>
        /// <returns>当前资源加载器</returns>
        public static IAssetLoader GetCurrentLoader()
        {
            return s_AssetLoader;
        }

        /// <summary>
        /// 同步加载资源
        /// </summary>
        /// <typeparam name="T">资源类型</typeparam>
        /// <param name="path">资源路径</param>
        /// <returns>加载的资源对象</returns>
        public static T Load<T>(string path) where T : UnityEngine.Object
        {
            if (s_AssetLoader == null)
            {
                Debug.LogError($"[YUAssetsHandle] Asset loader not set! Please call SetLoader first.");
                return null;
            }

            if (string.IsNullOrEmpty(path))
            {
                Debug.LogError($"[YUAssetsHandle] Asset path is null or empty!");
                return null;
            }

            try
            {
                return s_AssetLoader.Load<T>(path);
            }
            catch (Exception e)
            {
                Debug.LogError($"[YUAssetsHandle] Failed to load asset '{path}': {e.Message}");
                return null;
            }
        }

        /// <summary>
        /// 异步加载资源
        /// </summary>
        /// <typeparam name="T">资源类型</typeparam>
        /// <param name="path">资源路径</param>
        /// <param name="onLoaded">加载完成回调</param>
        public static void LoadAsync<T>(string path, Action<T> onLoaded) where T : UnityEngine.Object
        {
            if (s_AssetLoader == null)
            {
                Debug.LogError($"[YUAssetsHandle] Asset loader not set! Please call SetLoader first.");
                onLoaded?.Invoke(null);
                return;
            }

            if (string.IsNullOrEmpty(path))
            {
                Debug.LogError($"[YUAssetsHandle] Asset path is null or empty!");
                onLoaded?.Invoke(null);
                return;
            }

            try
            {
                s_AssetLoader.LoadAsync<T>(path, onLoaded);
            }
            catch (Exception e)
            {
                Debug.LogError($"[YUAssetsHandle] Failed to async load asset '{path}': {e.Message}");
                onLoaded?.Invoke(null);
            }
        }

        /// <summary>
        /// 卸载指定资源
        /// </summary>
        /// <param name="path">资源路径</param>
        public static void Unload(string path)
        {
            if (s_AssetLoader == null)
            {
                Debug.LogWarning($"[YUAssetsHandle] Asset loader not set, cannot unload '{path}'");
                return;
            }

            try
            {
                s_AssetLoader.Unload(path);
            }
            catch (Exception e)
            {
                Debug.LogError($"[YUAssetsHandle] Failed to unload asset '{path}': {e.Message}");
            }
        }

        /// <summary>
        /// 卸载所有资源
        /// </summary>
        public static void UnloadAll()
        {
            if (s_AssetLoader == null)
            {
                Debug.LogWarning($"[YUAssetsHandle] Asset loader not set, cannot unload all assets");
                return;
            }

            try
            {
                s_AssetLoader.UnloadAll();
                Debug.Log($"[YUAssetsHandle] All assets unloaded");
            }
            catch (Exception e)
            {
                Debug.LogError($"[YUAssetsHandle] Failed to unload all assets: {e.Message}");
            }
        }

        /// <summary>
        /// 检查资源是否已加载
        /// </summary>
        /// <param name="path">资源路径</param>
        /// <returns>是否已加载</returns>
        public static bool IsLoaded(string path)
        {
            if (s_AssetLoader == null)
            {
                return false;
            }

            try
            {
                return s_AssetLoader.IsLoaded(path);
            }
            catch (Exception e)
            {
                Debug.LogError($"[YUAssetsHandle] Failed to check if asset '{path}' is loaded: {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// 获取当前加载器的名称
        /// </summary>
        /// <returns>加载器名称</returns>
        public static string GetLoaderName()
        {
            return s_AssetLoader?.LoaderName ?? "None";
        }

        /// <summary>
        /// 使用Resources加载器（便捷方法）
        /// </summary>
        public static void UseResourcesLoader()
        {
            SetLoader(new ResourcesAssetLoader());
        }

        /// <summary>
        /// 使用Addressable加载器（便捷方法）
        /// </summary>
        public static void UseAddressableLoader()
        {
            SetLoader(new AddressableAssetLoader());
        }
    }
}
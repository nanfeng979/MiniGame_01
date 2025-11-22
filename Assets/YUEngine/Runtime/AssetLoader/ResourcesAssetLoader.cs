using System;
using System.Collections.Generic;
using UnityEngine;

namespace YUEngine.Runtime
{
    /// <summary>
    /// Resources资源加载器，使用Unity的Resources系统加载资源
    /// </summary>
    public class ResourcesAssetLoader : IAssetLoader
    {
        private readonly Dictionary<string, UnityEngine.Object> _loadedAssets = new Dictionary<string, UnityEngine.Object>();

        public string LoaderName => "Resources";

        /// <summary>
        /// 同步加载资源
        /// </summary>
        public T Load<T>(string path) where T : UnityEngine.Object
        {
            if (string.IsNullOrEmpty(path))
            {
                Debug.LogError($"[ResourcesAssetLoader] Path is null or empty!");
                return null;
            }

            // 检查缓存
            if (_loadedAssets.TryGetValue(path, out var cachedAsset))
            {
                if (cachedAsset != null && cachedAsset is T)
                {
                    return cachedAsset as T;
                }
                else
                {
                    // 缓存的资源无效，移除
                    _loadedAssets.Remove(path);
                }
            }

            // 从Resources加载
            var asset = Resources.Load<T>(path);
            if (asset != null)
            {
                _loadedAssets[path] = asset;
                Debug.Log($"[ResourcesAssetLoader] Loaded asset: {path}");
            }
            else
            {
                Debug.LogError($"[ResourcesAssetLoader] Failed to load asset: {path}");
            }

            return asset;
        }

        /// <summary>
        /// 异步加载资源
        /// </summary>
        public void LoadAsync<T>(string path, Action<T> onLoaded) where T : UnityEngine.Object
        {
            if (string.IsNullOrEmpty(path))
            {
                Debug.LogError($"[ResourcesAssetLoader] Path is null or empty!");
                onLoaded?.Invoke(null);
                return;
            }

            // 检查缓存
            if (_loadedAssets.TryGetValue(path, out var cachedAsset))
            {
                if (cachedAsset != null && cachedAsset is T)
                {
                    onLoaded?.Invoke(cachedAsset as T);
                    return;
                }
                else
                {
                    // 缓存的资源无效，移除
                    _loadedAssets.Remove(path);
                }
            }

            // 异步从Resources加载
            var request = Resources.LoadAsync<T>(path);
            if (request != null)
            {
                request.completed += (operation) =>
                {
                    var asset = request.asset as T;
                    if (asset != null)
                    {
                        _loadedAssets[path] = asset;
                        Debug.Log($"[ResourcesAssetLoader] Async loaded asset: {path}");
                    }
                    else
                    {
                        Debug.LogError($"[ResourcesAssetLoader] Failed to async load asset: {path}");
                    }
                    
                    onLoaded?.Invoke(asset);
                };
            }
            else
            {
                Debug.LogError($"[ResourcesAssetLoader] Failed to create async load request for: {path}");
                onLoaded?.Invoke(null);
            }
        }

        /// <summary>
        /// 卸载资源
        /// </summary>
        public void Unload(string path)
        {
            if (_loadedAssets.TryGetValue(path, out var asset))
            {
                _loadedAssets.Remove(path);
                if (asset != null)
                {
                    Resources.UnloadAsset(asset);
                    Debug.Log($"[ResourcesAssetLoader] Unloaded asset: {path}");
                }
            }
        }

        /// <summary>
        /// 卸载所有资源
        /// </summary>
        public void UnloadAll()
        {
            foreach (var kvp in _loadedAssets)
            {
                if (kvp.Value != null)
                {
                    Resources.UnloadAsset(kvp.Value);
                }
            }
            _loadedAssets.Clear();
            Resources.UnloadUnusedAssets();
            Debug.Log($"[ResourcesAssetLoader] Unloaded all assets");
        }

        /// <summary>
        /// 检查资源是否已加载
        /// </summary>
        public bool IsLoaded(string path)
        {
            return _loadedAssets.TryGetValue(path, out var asset) && asset != null;
        }
    }
}
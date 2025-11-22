using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace YUEngine.Runtime
{
    /// <summary>
    /// 使用 Addressables 进行加载的资源加载器。
    /// 支持缓存、异步加载、卸载、全局释放。
    /// </summary>
    public class AddressableAssetLoader : IAssetLoader
    {
        /// <summary>
        /// 资源缓存：path → 资源对象
        /// </summary>
        private readonly Dictionary<string, UnityEngine.Object> _loadedAssets = new Dictionary<string, UnityEngine.Object>();

        /// <summary>
        /// Addressables 的句柄缓存：path → 句柄
        /// 用于释放资源（Addressables.Release）
        /// </summary>
        private readonly Dictionary<string, AsyncOperationHandle> _handles = new Dictionary<string, AsyncOperationHandle>();

        public string LoaderName => "Addressable";

        // -------------------------------------------
        // 同步加载（不推荐） —— 通过 WaitForCompletion 强制阻塞
        // -------------------------------------------
        public T Load<T>(string path) where T : UnityEngine.Object
        {
            Debug.LogWarning($"[AddressableAssetLoader] 同步加载会阻塞主线程，不推荐！path = {path}");

            if (_loadedAssets.TryGetValue(path, out var cachedAsset) && cachedAsset is T)
                return cachedAsset as T;

            AsyncOperationHandle<T> handle;

            try
            {
                handle = Addressables.LoadAssetAsync<T>(path);
                T asset = handle.WaitForCompletion();

                if (asset != null)
                {
                    _loadedAssets[path] = asset;
                    _handles[path] = handle;
                    return asset;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[AddressableAssetLoader] 同步加载失败: {path} \n{e}");
            }

            Debug.LogError($"[AddressableAssetLoader] 同步加载失败，返回 null: {path}");
            return null;
        }

        // -------------------------------------------
        // 异步加载（推荐）
        // -------------------------------------------
        public void LoadAsync<T>(string path, Action<T> onLoaded) where T : UnityEngine.Object
        {
            if (string.IsNullOrEmpty(path))
            {
                Debug.LogError("[AddressableAssetLoader] path 为空");
                onLoaded?.Invoke(null);
                return;
            }

            // 如果已缓存，直接回调
            if (_loadedAssets.TryGetValue(path, out var cachedAsset) && cachedAsset is T)
            {
                onLoaded?.Invoke(cachedAsset as T);
                return;
            }

            // Addressables 异步加载
            AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(path);

            handle.Completed += (h) =>
            {
                if (h.Status == AsyncOperationStatus.Succeeded)
                {
                    T asset = h.Result;

                    _loadedAssets[path] = asset;
                    _handles[path] = handle;

                    onLoaded?.Invoke(asset);
                }
                else
                {
                    Debug.LogError($"[AddressableAssetLoader] 异步加载失败: {path}");
                    onLoaded?.Invoke(null);
                }
            };
        }

        // -------------------------------------------
        // 卸载单个资源
        // -------------------------------------------
        public void Unload(string path)
        {
            if (_handles.TryGetValue(path, out var handle))
            {
                // 使用 Addressables.Release 释放资源引用
                Addressables.Release(handle);

                _handles.Remove(path);
                _loadedAssets.Remove(path);

                Debug.Log($"[AddressableAssetLoader] Released asset: {path}");
            }
        }

        // -------------------------------------------
        // 卸载所有资源
        // -------------------------------------------
        public void UnloadAll()
        {
            foreach (var kvp in _handles)
            {
                Addressables.Release(kvp.Value);
            }

            _handles.Clear();
            _loadedAssets.Clear();

            Debug.Log("[AddressableAssetLoader] Released all assets");
        }

        public bool IsLoaded(string path)
        {
            return _loadedAssets.ContainsKey(path);
        }
    }
}

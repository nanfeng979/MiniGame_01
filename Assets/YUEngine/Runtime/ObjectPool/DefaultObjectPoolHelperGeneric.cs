using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace YUEngine.Runtime
{
    /// <summary>
    /// 默认泛型对象池辅助器。
    /// 基于 UnityEngine.Pool.ObjectPool 泛型实现。
    /// </summary>
    public class DefaultObjectPoolHelperGeneric : IObjectPoolHelperGeneric
    {
        // 每个 Key 对应一个泛型对象池（存储为 object，运行时再转换）
        private readonly Dictionary<string, object> _pools = new();

        /// <summary>
        /// 注册对象池。
        /// </summary>
        public void RegisterPool<T>(
            string key,
            Func<T> createFunc,
            Action<T> actionOnGet = null,
            Action<T> actionOnRelease = null,
            int maxSize = 50) where T : class
        {
            if (string.IsNullOrEmpty(key))
            {
                Debug.LogError("[DefaultObjectPoolHelperGeneric] 注册失败：Key 为空。");
                return;
            }

            if (_pools.ContainsKey(key))
            {
                Debug.LogWarning($"[DefaultObjectPoolHelperGeneric] 对象池已存在：{key}");
                return;
            }

            var pool = new ObjectPool<T>(
                createFunc,
                actionOnGet,
                actionOnRelease,
                null,      // destroyFunc 可为空
                false,
                10,
                maxSize
            );

            _pools[key] = pool;
        }

        /// <summary>
        /// 获取对象。
        /// </summary>
        public T Get<T>(string key) where T : class
        {
            if (!_pools.TryGetValue(key, out var poolObj))
            {
                Debug.LogError($"[DefaultObjectPoolHelperGeneric] 对象池不存在：{key}");
                return default;
            }

            if (poolObj is not ObjectPool<T> pool)
            {
                Debug.LogError($"[DefaultObjectPoolHelperGeneric] 类型不匹配：{key} 不是 {typeof(T).Name} 类型的池。");
                return default;
            }

            return pool.Get();
        }

        public void GetNoT<T>(string key, out T instance) where T : class
        {
            instance = Get<T>(key);
        }

        /// <summary>
        /// 释放对象。
        /// </summary>
        public void Release<T>(string key, T instance) where T : class
        {
            if (!_pools.TryGetValue(key, out var poolObj))
            {
                Debug.LogError($"[DefaultObjectPoolHelperGeneric] 对象池不存在：{key}");
                return;
            }

            if (poolObj is not ObjectPool<T> pool)
            {
                Debug.LogError($"[DefaultObjectPoolHelperGeneric] 类型不匹配：{key} 不是 {typeof(T).Name} 类型的池。");
                return;
            }

            pool.Release(instance);
        }

        /// <summary>
        /// 清除指定对象池。
        /// </summary>
        public void Clear(string key)
        {
            if (_pools.ContainsKey(key))
            {
                _pools.Remove(key);
            }
        }

        /// <summary>
        /// 清除所有对象池。
        /// </summary>
        public void ClearAll()
        {
            _pools.Clear();
        }
    }
}

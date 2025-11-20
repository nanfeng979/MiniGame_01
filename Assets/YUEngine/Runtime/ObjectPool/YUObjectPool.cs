using UnityEngine;

namespace YUEngine.Runtime
{
    /// <summary>
    /// YUEngine 对象池系统（支持任意类型）。
    /// 提供统一的泛型对象池管理入口。
    /// </summary>
    public static class YUObjectPool
    {
        private static IObjectPoolHelperGeneric s_HelperGeneric;

        /// <summary>
        /// 设置泛型对象池辅助器。
        /// </summary>
        public static void SetHelper(IObjectPoolHelperGeneric helper)
        {
            s_HelperGeneric = helper;
        }

        /// <summary>
        /// 注册一个泛型对象池。
        /// </summary>
        public static void RegisterPool<T>(
            string key,
            System.Func<T> createFunc,
            System.Action<T> actionOnGet = null,
            System.Action<T> actionOnRelease = null,
            int maxSize = 50) where T : class
        {
            if (s_HelperGeneric == null)
            {
                Debug.LogError($"[YUObjectPool] Helper 未设置，请先调用 SetHelper。");
                return;
            }

            s_HelperGeneric.RegisterPool(key, createFunc, actionOnGet, actionOnRelease, maxSize);
        }

        /// <summary>
        /// 获取对象。
        /// </summary>
        public static T Get<T>(string key) where T : class
        {
            if (s_HelperGeneric == null)
            {
                Debug.LogError($"[YUObjectPool] Helper 未设置，请先调用 SetHelper。");
                return default;
            }

            return s_HelperGeneric.Get<T>(key);
        }

        /// <summary>
        /// 获取对象。
        /// </summary>
        public static void GetNoT<T>(string key, out T instance) where T : class
        {
            if (s_HelperGeneric == null)
            {
                Debug.LogError($"[YUObjectPool] Helper 未设置，请先调用 SetHelper。");
                instance = default;
                return;
            }

            instance = s_HelperGeneric.Get<T>(key);
        }

        /// <summary>
        /// 释放对象。
        /// </summary>
        public static void Release<T>(string key, T instance) where T : class
        {
            if (s_HelperGeneric == null)
            {
                Debug.LogError($"[YUObjectPool] Helper 未设置，请先调用 SetHelper。");
                return;
            }

            s_HelperGeneric.Release(key, instance);
        }

        /// <summary>
        /// 清除指定对象池。
        /// </summary>
        public static void Clear(string key) => s_HelperGeneric?.Clear(key);

        /// <summary>
        /// 清除所有对象池。
        /// </summary>
        public static void ClearAll() => s_HelperGeneric?.ClearAll();
    }
}

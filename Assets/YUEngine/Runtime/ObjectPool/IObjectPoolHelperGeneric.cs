using System;

namespace YUEngine.Runtime
{
    /// <summary>
    /// 泛型对象池辅助器接口。
    /// 定义可复用对象的管理逻辑。
    /// </summary>
    public interface IObjectPoolHelperGeneric
    {
        /// <summary>
        /// 注册一个对象池。
        /// </summary>
        /// <typeparam name="T">对象类型。</typeparam>
        /// <param name="key">对象池标识字符串。</param>
        /// <param name="createFunc">创建实例的委托。</param>
        /// <param name="actionOnGet">对象取出时执行的操作。</param>
        /// <param name="actionOnRelease">对象释放时执行的操作。</param>
        /// <param name="maxSize">对象池最大数量。</param>
        void RegisterPool<T>(
            string key,
            Func<T> createFunc,
            Action<T> actionOnGet = null,
            Action<T> actionOnRelease = null,
            int maxSize = 50
        ) where T : class;

        /// <summary>
        /// 获取指定类型对象。
        /// </summary>
        /// <typeparam name="T">对象类型。</typeparam>
        /// <param name="key">对象池标识字符串。</param>
        /// <returns>获取的对象实例。</returns>
        T Get<T>(string key) where T : class;

        /// <summary>
        /// 释放对象回到池中。
        /// </summary>
        /// <typeparam name="T">对象类型。</typeparam>
        /// <param name="key">对象池标识字符串。</param>
        /// <param name="instance">要释放的对象。</param>
        void Release<T>(string key, T instance) where T : class;

        /// <summary>
        /// 清除指定对象池。
        /// </summary>
        void Clear(string key);

        /// <summary>
        /// 清除所有对象池。
        /// </summary>
        void ClearAll();
    }
}

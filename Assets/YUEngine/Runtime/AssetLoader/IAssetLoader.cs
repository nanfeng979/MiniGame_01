using System;
using UnityEngine;

namespace YUEngine.Runtime
{
    /// <summary>
    /// 资源加载器接口，支持不同的资源加载方式
    /// </summary>
    public interface IAssetLoader
    {
        /// <summary>
        /// 同步加载资源
        /// </summary>
        /// <typeparam name="T">资源类型</typeparam>
        /// <param name="path">资源路径</param>
        /// <returns>加载的资源对象</returns>
        T Load<T>(string path) where T : UnityEngine.Object;

        /// <summary>
        /// 异步加载资源
        /// </summary>
        /// <typeparam name="T">资源类型</typeparam>
        /// <param name="path">资源路径</param>
        /// <param name="onLoaded">加载完成回调</param>
        void LoadAsync<T>(string path, Action<T> onLoaded) where T : UnityEngine.Object;

        /// <summary>
        /// 卸载资源
        /// </summary>
        /// <param name="path">资源路径</param>
        void Unload(string path);

        /// <summary>
        /// 卸载所有资源
        /// </summary>
        void UnloadAll();

        /// <summary>
        /// 检查资源是否已加载
        /// </summary>
        /// <param name="path">资源路径</param>
        /// <returns>是否已加载</returns>
        bool IsLoaded(string path);

        /// <summary>
        /// 获取加载器类型名称
        /// </summary>
        string LoaderName { get; }
    }
}
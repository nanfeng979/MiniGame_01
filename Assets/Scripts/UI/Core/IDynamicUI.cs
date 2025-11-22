using UnityEngine;

namespace GameHall.UI
{
    /// <summary>
    /// 可动态加载的UI接口
    /// 所有需要动态加载的UI都必须实现此接口，并使用UIPathAttribute标记资源路径
    /// </summary>
    public interface IDynamicUI
    {
        /// <summary>
        /// 初始化UI，只会执行一次
        /// </summary>
        void InitUI();

        /// <summary>
        /// 显示UI
        /// </summary>
        void ShowUI();

        /// <summary>
        /// 隐藏UI（不销毁）
        /// </summary>
        void HideUI();

        /// <summary>
        /// 获取UI是否已经初始化
        /// </summary>
        bool IsInitialized { get; }

        /// <summary>
        /// 获取UI是否正在显示
        /// </summary>
        bool IsVisible { get; }

        /// <summary>
        /// 获取UI的根GameObject
        /// </summary>
        GameObject UIRoot { get; }
    }
}
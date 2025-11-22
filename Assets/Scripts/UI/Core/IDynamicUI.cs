using UnityEngine;

namespace GameHall.UI
{
    /// <summary>
    /// 可动态加载的UI接口
    /// 所有需要动态加载的UI都必须实现此接口
    /// </summary>
    public interface IDynamicUI
    {
        /// <summary>
        /// 获取UI预制体在Resources文件夹中的路径
        /// </summary>
        /// <returns>Resources路径，如 "UI/GameUI/RhythmGameUI"</returns>
        string GetUrl();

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
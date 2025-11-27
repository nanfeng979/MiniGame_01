using UnityEngine;
using GameHall.UI;

namespace GameHall
{
    /// <summary>
    /// DynamicUIManager扩展方法，提供便捷的UI操作
    /// </summary>
    public static class DynamicUIManagerExtensions
    {
        /// <summary>
        /// 在Popup层异步打开UI的扩展方法，会自动激活Popup层并使用Popup Canvas作为父容器
        /// </summary>
        /// <typeparam name="T">UI组件类型</typeparam>
        /// <param name="manager">DynamicUIManager实例</param>
        /// <param name="onLoaded">加载完成回调</param>
        public static void OpenPopupUI<T>(this DynamicUIManager manager, System.Action<T> onLoaded) where T : DynamicUIBase
        {
            // 确保Popup层是激活的
            UILayerManager.Instance?.ShowLayer(UILayer.Popup, true);
            
            // 获取Popup Canvas作为父容器
            var popupCanvas = UILayerManager.Instance?.GetCanvas(UILayer.Popup);
            Transform parent = popupCanvas != null ? popupCanvas.transform : null;
            
            // 使用普通OpenUI方法，但指定Popup Canvas作为父容器
            manager.OpenUI<T>(onLoaded, parent);
        }

        public static void OpenGameUI<T>(this DynamicUIManager manager, System.Action<T> onLoaded) where T : DynamicUIBase
        {
            // 确保Game层是激活的
            UILayerManager.Instance?.ShowLayer(UILayer.Game, true);
            
            // 获取Game Canvas作为父容器
            var gameCanvas = UILayerManager.Instance?.GetCanvas(UILayer.Game);
            Transform parent = gameCanvas != null ? gameCanvas.transform : null;
            
            // 使用普通OpenUI方法，但指定Game Canvas作为父容器
            manager.OpenUI<T>(onLoaded, parent);
        }
    }
}
using System.Collections.Generic;
using UnityEngine;
using GameHall.UI;

namespace GameHall
{
    /// <summary>
    /// UI层级组件，绑定UI实例与其所属层级，并管理该层级下的所有UI
    /// </summary>
    public class UILayerComponent : MonoBehaviour
    {
        public UILayer Layer;

        // 管理当前层级下的所有UI
        private readonly List<IDynamicUI> _managedUIs = new List<IDynamicUI>();

        /// <summary>
        /// 注册UI到当前层级
        /// </summary>
        public void RegisterUI(IDynamicUI ui)
        {
            if (ui != null && !_managedUIs.Contains(ui))
            {
                _managedUIs.Add(ui);
            }
        }

        /// <summary>
        /// 从当前层级移除UI
        /// </summary>
        public void UnregisterUI(IDynamicUI ui)
        {
            if (ui != null)
            {
                _managedUIs.Remove(ui);
            }
        }

        /// <summary>
        /// 隐藏当前层级下的所有UI
        /// </summary>
        public void HideAllUIs()
        {
            // 使用ToArray避免在遍历时修改集合
            foreach (var ui in _managedUIs.ToArray())
            {
                if (ui != null && ui.IsVisible)
                {
                    ui.HideUI();
                }
            }
        }

        /// <summary>
        /// 获取当前层级下的UI数量
        /// </summary>
        public int GetUICount()
        {
            return _managedUIs.Count;
        }
    }
}
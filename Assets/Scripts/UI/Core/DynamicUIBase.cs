using UnityEngine;

namespace GameHall.UI
{
    /// <summary>
    /// 动态UI基类，提供IDynamicUI接口的通用实现
    /// 继承此类的UI组件只需要重写GetUrl()方法即可
    /// </summary>
    public abstract class DynamicUIBase : MonoBehaviour, IDynamicUI
    {
        [Header("UI State")]
        [SerializeField]
        private bool _isInitialized = false;
        [SerializeField]
        private bool _isVisible = false;

        public bool IsInitialized => _isInitialized;
        public bool IsVisible => _isVisible;
        public GameObject UIRoot => gameObject;

        /// <summary>
        /// 获取UI预制体在Resources文件夹中的路径
        /// 子类必须重写此方法
        /// </summary>
        public abstract string GetUrl();

        /// <summary>
        /// 初始化UI，只会执行一次
        /// 子类可以重写此方法添加自定义初始化逻辑
        /// </summary>
        public virtual void InitUI()
        {
            if (_isInitialized)
            {
                return;
            }

            OnInitUI();
            _isInitialized = true;
            
            Debug.Log($"[DynamicUI] {GetType().Name} initialized.");
        }

        /// <summary>
        /// 显示UI
        /// 子类可以重写此方法添加自定义显示逻辑
        /// </summary>
        public virtual void ShowUI()
        {
            if (!_isInitialized)
            {
                Debug.LogWarning($"[DynamicUI] {GetType().Name} is not initialized yet!");
                return;
            }

            gameObject.SetActive(true);
            _isVisible = true;
            OnShowUI();
            
            Debug.Log($"[DynamicUI] {GetType().Name} shown.");
        }

        /// <summary>
        /// 隐藏UI
        /// 子类可以重写此方法添加自定义隐藏逻辑
        /// </summary>
        public virtual void HideUI()
        {
            gameObject.SetActive(false);
            _isVisible = false;
            OnHideUI();
            
            Debug.Log($"[DynamicUI] {GetType().Name} hidden.");
        }

        /// <summary>
        /// 子类重写此方法实现自定义初始化逻辑
        /// </summary>
        protected virtual void OnInitUI()
        {
            // 子类可以重写此方法
        }

        /// <summary>
        /// 子类重写此方法实现自定义显示逻辑
        /// </summary>
        protected virtual void OnShowUI()
        {
            // 子类可以重写此方法
        }

        /// <summary>
        /// 子类重写此方法实现自定义隐藏逻辑
        /// </summary>
        protected virtual void OnHideUI()
        {
            // 子类可以重写此方法
        }

        /// <summary>
        /// 便捷方法：关闭当前UI
        /// </summary>
        protected void CloseSelf()
        {
            HideUI();
        }

        /// <summary>
        /// 便捷方法：打开其他UI
        /// </summary>
        /// <typeparam name="T">要打开的UI类型</typeparam>
        /// <param name="parent">父节点</param>
        /// <returns>UI实例</returns>
        protected T OpenOtherUI<T>(Transform parent = null) where T : MonoBehaviour, IDynamicUI
        {
            return DynamicUIManager.Instance?.OpenUI<T>(parent);
        }

        /// <summary>
        /// 便捷方法：关闭其他UI
        /// </summary>
        /// <typeparam name="T">要关闭的UI类型</typeparam>
        protected void CloseOtherUI<T>() where T : MonoBehaviour, IDynamicUI
        {
            DynamicUIManager.Instance?.CloseUI<T>();
        }
    }
}
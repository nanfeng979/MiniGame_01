using System;

namespace YUEngine.Runtime
{
    /// <summary>
    /// YUEngine 框架事件系统入口类。
    /// </summary>
    public static partial class YUEvent
    {
        private static IEventHelper s_Helper;

        /// <summary>
        /// 设置事件辅助器。
        /// </summary>
        public static void SetHelper(IEventHelper helper)
        {
            s_Helper = helper;
        }

        /// <summary>
        /// 注册事件。
        /// </summary>
        public static void On(string eventName, Delegate callback)
        {
            s_Helper?.On(eventName, callback);
        }

        /// <summary>
        /// 注册一次性事件。
        /// </summary>
        public static void Once(string eventName, Delegate callback)
        {
            s_Helper?.Once(eventName, callback);
        }

        /// <summary>
        /// 移除指定事件的指定回调。
        /// </summary>
        public static void Off(string eventName, Delegate callback)
        {
            s_Helper?.Off(eventName, callback);
        }

        /// <summary>
        /// 清空指定事件的所有回调。
        /// </summary>
        public static void Clear(string eventName)
        {
            s_Helper?.Clear(eventName);
        }

        /// <summary>
        /// 触发事件（支持任意参数）。
        /// </summary>
        public static void Emit(string eventName, params object[] args)
        {
            s_Helper?.Emit(eventName, args);
        }
    }
}

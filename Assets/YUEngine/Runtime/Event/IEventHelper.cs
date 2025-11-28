using System;

namespace YUEngine.Runtime
{
    /// <summary>
    /// 事件系统辅助器接口。
    /// 定义事件订阅、分发、移除等行为。
    /// </summary>
    public interface IEventHelper
    {
        void On(string eventName, Delegate callback);
        void Once(string eventName, Delegate callback);
        void Off(string eventName, Delegate callback);
        void Clear(string eventName);
        void Emit(string eventName, params object[] args);
    }
}

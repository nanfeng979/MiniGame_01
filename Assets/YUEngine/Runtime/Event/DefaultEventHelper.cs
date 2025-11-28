using System;
using System.Collections.Generic;
using UnityEngine;

namespace YUEngine.Runtime
{
    /// <summary>
    /// 默认事件系统实现类（带参数类型匹配）。
    /// </summary>
    public class DefaultEventHelper : IEventHelper
    {
        private readonly Dictionary<string, List<Delegate>> m_Events = new();
        private readonly HashSet<Delegate> m_OnceCallbacks = new();

        public void On(string eventName, Delegate callback)
        {
            if (string.IsNullOrEmpty(eventName) || callback == null)
                return;

            if (!m_Events.TryGetValue(eventName, out var list))
            {
                list = new List<Delegate>();
                m_Events[eventName] = list;
            }

            if (!list.Contains(callback))
                list.Add(callback);
        }

        public void Once(string eventName, Delegate callback)
        {
            if (callback == null) return;
            On(eventName, callback);
            m_OnceCallbacks.Add(callback);
        }

        public void Off(string eventName, Delegate callback)
        {
            if (string.IsNullOrEmpty(eventName) || callback == null)
                return;

            if (m_Events.TryGetValue(eventName, out var list))
            {
                list.Remove(callback);
                m_OnceCallbacks.Remove(callback);
                if (list.Count == 0)
                    m_Events.Remove(eventName);
            }
        }

        public void Clear(string eventName)
        {
            if (string.IsNullOrEmpty(eventName))
                return;
            m_Events.Remove(eventName);
        }

        public void Emit(string eventName, params object[] args)
        {
            if (string.IsNullOrEmpty(eventName))
                return;

            if (!m_Events.TryGetValue(eventName, out var list))
                return;

            var tempList = new List<Delegate>(list);

            foreach (var callback in tempList)
            {
                var parameters = callback.Method.GetParameters();

                // 1️⃣ 参数数量不一致：跳过
                if (parameters.Length != args.Length)
                    continue;

                bool typeMatch = true;

                // 2️⃣ 检查参数类型匹配
                for (int i = 0; i < parameters.Length; i++)
                {
                    if (args[i] == null)
                        continue; // null 可以兼容引用类型参数

                    Type expectedType = parameters[i].ParameterType;
                    Type actualType = args[i].GetType();

                    // 如果类型不兼容，跳过
                    if (!expectedType.IsAssignableFrom(actualType))
                    {
                        typeMatch = false;
                        break;
                    }
                }

                // 3️⃣ 仅调用参数类型完全匹配的回调
                if (!typeMatch)
                    continue;

                try
                {
                    callback.DynamicInvoke(args);

                    if (m_OnceCallbacks.Contains(callback))
                        Off(eventName, callback);
                }
                catch (Exception e)
                {
                    Debug.LogError($"[YUEvent] 执行事件 {eventName} 出错: {e.Message}");
                }
            }
        }
    }
}

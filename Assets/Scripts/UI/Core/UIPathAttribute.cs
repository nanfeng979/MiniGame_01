using System;

namespace GameHall.UI
{
    /// <summary>
    /// UI资源路径特性，用于标记UI类在文件夹中的路径
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public class UIPathAttribute : Attribute
    {
        /// <summary>
        /// 文件夹中的资源路径
        /// </summary>
        public string uiPath { get; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="path">文件夹中的资源路径，如 "UI/Games/ExampleGameUI"</param>
        public UIPathAttribute(string path)
        {
            uiPath = path ?? throw new ArgumentNullException(nameof(path));
        }
    }
}
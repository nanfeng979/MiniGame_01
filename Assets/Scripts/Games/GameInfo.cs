using System;
using UnityEngine;

namespace GameHall
{
    /// <summary>
    /// 子游戏信息数据
    /// </summary>
    [Serializable]
    public class GameInfo
    {
        [Header("Basic Info")]
        public string gameId;
        public string gameName;
        public string gameDescription;
        
        [Header("Visual")]
        public Sprite coverImage;
        public Color backgroundColor = Color.white;
        
        [Header("Config")]
        public string sceneName;
        public string entryPrefabPath;
        public bool isAvailable = true;

        public GameInfo()
        {
            gameId = "";
            gameName = "New Game";
            gameDescription = "";
            sceneName = "";
            entryPrefabPath = "";
        }

        public GameInfo(string id, string name, string description = "")
        {
            gameId = id;
            gameName = name;
            gameDescription = description;
            sceneName = "";
            entryPrefabPath = "";
        }
    }
}
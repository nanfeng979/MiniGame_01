using System.Collections.Generic;

public static class SlidingPuzzleLevelConfig
{
    public static readonly string Texture2DPathPrefix = "SlidingPuzzle/Level/";

    private static int _DefaultGridSize = 3;

    private static int _DefaultShuffleMoves = 2;

    // 关卡配置数据
    public static readonly Dictionary<int, SlidingPuzzleLevelData> Levels = new Dictionary<int, SlidingPuzzleLevelData>{
        { 1, new SlidingPuzzleLevelData { LevelNumber = 1, GridSize = _DefaultGridSize, ShuffleMoves = _DefaultShuffleMoves, Texture2DPath = "1" } },
        { 2, new SlidingPuzzleLevelData { LevelNumber = 2, GridSize = _DefaultGridSize, ShuffleMoves = _DefaultShuffleMoves, Texture2DPath = "2" } },
        { 3, new SlidingPuzzleLevelData { LevelNumber = 3, GridSize = _DefaultGridSize, ShuffleMoves = _DefaultShuffleMoves, Texture2DPath = "3" } },
    };
}

public struct SlidingPuzzleLevelData
{
    public int LevelNumber;
    public int GridSize;
    public int ShuffleMoves;
    public string Texture2DPath; // 图片分包路径
}
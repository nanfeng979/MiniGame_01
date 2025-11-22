namespace RhythmDemo.Model
{
    /// <summary>
    /// 节拍判定等级
    /// </summary>
    public enum JudgementType
    {
        Miss = -1,
        Bad = 0,
        Good = 1,
        Great = 2,
        Perfect = 3
    }

    /// <summary>
    /// 判定结果数据
    /// </summary>
    public struct JudgementResult
    {
        public JudgementType Type;
        public int ScoreValue;
        public float Accuracy; // 重叠百分比 0.0 ~ 1.0

        public JudgementResult(JudgementType type, int scoreValue, float accuracy)
        {
            Type = type;
            ScoreValue = scoreValue;
            Accuracy = accuracy;
        }

        public static JudgementResult Miss => new JudgementResult(JudgementType.Miss, -2, 0f);
        public static JudgementResult Bad => new JudgementResult(JudgementType.Bad, 0, 0f);
        public static JudgementResult Good(float accuracy) => new JudgementResult(JudgementType.Good, 1, accuracy);
        public static JudgementResult Great(float accuracy) => new JudgementResult(JudgementType.Great, 2, accuracy);
        public static JudgementResult Perfect(float accuracy) => new JudgementResult(JudgementType.Perfect, 3, accuracy);
    }
}
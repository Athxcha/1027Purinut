using UnityEngine;

[System.Serializable]
public class StageData
{
    public string stageName;

    [Header("Wave")]
    public WaveData[] waves;

    [Header("Boss")]
    public bool hasBoss;
    public EnemyData bossData;

    [Header("Reward")]
    public int rewardCoins = 100;
}

[CreateAssetMenu(fileName = "NewChapter", menuName = "Game Data/Chapter Data")]
public class ChapterData : ScriptableObject
{
    public int chapterIndex;
    public string chapterName;

    public StageData[] stages;

    public Sprite background;
}
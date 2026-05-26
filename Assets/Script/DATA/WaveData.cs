using UnityEngine;

[System.Serializable]
public class WaveEnemyData
{
    public EnemyData enemyData;
    public int count = 3;
}

[System.Serializable]
public class WaveData
{
    public string waveName;
    public WaveEnemyData[] enemies;
}
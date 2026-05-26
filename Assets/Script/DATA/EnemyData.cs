using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "Game Data/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string enemyName;

    public GameObject enemyPrefab;

    public int maxHP = 30;
    public int damage = 5;
    public float speed = 2f;

    public int coinDrop = 10;
}
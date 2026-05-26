using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "Game Data/Character Data")]
public class CharacterData : ScriptableObject
{
    public string characterId;
    public string characterName;

    public GameObject playerPrefab;

    public int price = 100;
    public int maxHP = 100;
    public int damage = 10;
    public float speed = 5f;
}
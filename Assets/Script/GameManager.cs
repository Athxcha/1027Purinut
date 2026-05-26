using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("All Chapters")]
    public ChapterData[] chapters;

    [Header("All Characters")]
    public CharacterData[] characters;

    [Header("Default Character")]
    public string defaultCharacterId = "newbie";

    [Header("Scene Load")]
    public float sceneLoadDelay = 0.15f;

    public ChapterData selectedChapter;
    public CharacterData selectedCharacter;

    public int Coins
    {
        get
        {
            if (SaveManager.Instance == null || SaveManager.Instance.Data == null)
                return 0;

            return SaveManager.Instance.Data.coins;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        UnlockCharacter(defaultCharacterId);
        LoadSelectedCharacter();
    }

    public void SelectChapter(ChapterData chapter)
    {
        selectedChapter = chapter;
    }

    public void SelectCharacter(CharacterData character)
    {
        selectedCharacter = character;

        PlayerPrefs.SetString("SelectedCharacterId", character.characterId);
        PlayerPrefs.Save();
    }

    public void LoadSelectedCharacter()
    {
        string savedId = PlayerPrefs.GetString("SelectedCharacterId", defaultCharacterId);

        foreach (CharacterData character in characters)
        {
            if (character.characterId == savedId)
            {
                selectedCharacter = character;
                return;
            }
        }

        if (characters.Length > 0)
            selectedCharacter = characters[0];
    }

    public void ResetCharactersToDefault()
    {
        PlayerPrefs.DeleteKey("SelectedCharacterId");

        foreach (CharacterData character in characters)
        {
            PlayerPrefs.DeleteKey("Character_" + character.characterId);
        }

        UnlockCharacter(defaultCharacterId);
        LoadSelectedCharacter();

        PlayerPrefs.Save();
    }

    public void AddCoins(int amount)
    {
        SaveManager.Instance.AddCoins(amount);
    }

    public bool SpendCoins(int amount)
    {
        if (Coins < amount)
            return false;

        SaveManager.Instance.Data.coins -= amount;
        SaveManager.Instance.SaveGame();

        return true;
    }

    public bool IsChapterUnlocked(int chapterIndex)
    {
        return SaveManager.Instance.IsChapterUnlocked(chapterIndex);
    }

    public void UnlockNextChapter(int currentChapterIndex)
    {
        SaveManager.Instance.UnlockChapter(currentChapterIndex + 1);
    }

    public bool IsCharacterUnlocked(string characterId)
    {
        return PlayerPrefs.GetInt("Character_" + characterId, 0) == 1;
    }

    public void UnlockCharacter(string characterId)
{
    PlayerPrefs.SetInt("Character_" + characterId, 1);
    PlayerPrefs.Save();
}

public bool BuyOrSelectCharacter(CharacterData character)
{
    
    if (IsCharacterUnlocked(character.characterId))
    {
        SelectCharacter(character);
        return true;
    }

    
    if (!SpendCoins(character.price))
    {
        return false;
    }

    
    UnlockCharacter(character.characterId);
    SelectCharacter(character);

    return true;
}

    public void GoToScene(string sceneName)
    {
        StartCoroutine(LoadSceneCoroutine(sceneName));
    }

    IEnumerator LoadSceneCoroutine(string sceneName)
    {
        yield return new WaitForSeconds(sceneLoadDelay);

        SceneManager.LoadScene(sceneName);
    }
}
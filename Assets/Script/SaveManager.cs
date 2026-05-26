using UnityEngine;
using System.IO;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    private string savePath;
    public SaveData Data { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        savePath = Path.Combine(Application.persistentDataPath, "save.json");

        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            Data = JsonUtility.FromJson<SaveData>(json);
        }
        else
        {
            NewGame();
        }
    }

    public void NewGame()
{
    Data = new SaveData();

    Data.coins = 0;
    Data.lastChapterIndex = 0;

    Data.unlockedChapters.Clear();
    Data.unlockedChapters.Add(0);

    PlayerPrefs.SetInt("ChapterRunCoins", 0);
    PlayerPrefs.SetInt("ChapterStartCoins", 0);
    PlayerPrefs.SetInt("CurrentStageIndex", 0);
    PlayerPrefs.SetInt("StageStartRunCoins", 0);
    PlayerPrefs.SetInt("CurrentChapterIndex", 0);

    if (GameManager.Instance != null)
    {
        GameManager.Instance.ResetCharactersToDefault();
    }

    PlayerPrefs.Save();

    SaveGame();

    Debug.Log("NEW GAME RESET DONE");
}

    public void SaveGame()
    {
        string json = JsonUtility.ToJson(Data, true);
        File.WriteAllText(savePath, json);
    }

    public bool IsChapterUnlocked(int chapterIndex)
    {
        return Data.unlockedChapters.Contains(chapterIndex);
    }

    public void UnlockChapter(int chapterIndex)
    {
        if (!Data.unlockedChapters.Contains(chapterIndex))
        {
            Data.unlockedChapters.Add(chapterIndex);
            SaveGame();
        }
    }

    public void SetLastChapter(int chapterIndex)
    {
        Data.lastChapterIndex = chapterIndex;
        SaveGame();
    }

    public void AddCoins(int amount)
    {
        Data.coins += amount;
        SaveGame();
    }
}
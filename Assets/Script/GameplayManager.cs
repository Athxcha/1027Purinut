using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;

public class GameplayManager : MonoBehaviour
{
    public static GameplayManager Instance;

    public Transform playerSpawnPoint;

    [Header("Dead UI")]
    public GameObject deadPanel;

    [Header("Run Coin")]
    public int runCoins = 0;

    private bool isGameOver = false;
    private int chapterStartCoins;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;

        if (deadPanel != null)
            deadPanel.SetActive(false);
    }

    private void Start()
    {
        int chapterIndex = GameManager.Instance.selectedChapter.chapterIndex;
        AnalyticsManager.I.StartLevel("Chapter_" + chapterIndex);
        int savedChapter = PlayerPrefs.GetInt("CurrentChapterIndex", -1);

        if (savedChapter != chapterIndex)
        {
            PlayerPrefs.SetInt("CurrentChapterIndex", chapterIndex);
            PlayerPrefs.SetInt("CurrentStageIndex", 0);
            PlayerPrefs.SetInt("ChapterStartCoins", SaveManager.Instance.Data.coins);
            PlayerPrefs.SetInt("ChapterRunCoins", 0);
            PlayerPrefs.SetInt("StageStartRunCoins", 0);
            PlayerPrefs.Save();
        }

        chapterStartCoins = SaveManager.Instance.Data.coins;

        runCoins = PlayerPrefs.GetInt("ChapterRunCoins", 0);

        if (runCoins < 0)
            runCoins = 0;
        if (GameplayUI.Instance != null)
            GameplayUI.Instance.UpdateCoin(chapterStartCoins + runCoins);

        GameObject oldPlayer = GameObject.FindGameObjectWithTag("Player");
        if (oldPlayer != null)
            Destroy(oldPlayer);

        CharacterData character = GameManager.Instance.selectedCharacter;

        GameObject playerObj = Instantiate(
            character.playerPrefab,
            playerSpawnPoint.position,
            Quaternion.identity
        );

        playerObj.tag = "Player";

        Rigidbody2D rb = playerObj.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        PlayerController player = playerObj.GetComponent<PlayerController>();

        if (player != null)
            player.Setup(character);

        CinemachineCamera cam = FindFirstObjectByType<CinemachineCamera>();

        if (cam != null)
            cam.Target.TrackingTarget = playerObj.transform;
    }

    public void AddRunCoins(int amount)
    {
        if (isGameOver) return;

        runCoins += amount;

        PlayerPrefs.SetInt("ChapterRunCoins", runCoins);
        PlayerPrefs.Save();

        if (GameplayUI.Instance != null)
            GameplayUI.Instance.UpdateCoin(chapterStartCoins + runCoins);
    }

    public void PlayerDead()
    {
        isGameOver = true;

        Time.timeScale = 0f;

        if (deadPanel != null)
            deadPanel.SetActive(true);
    }

    public void RestartChapter()
    {
        Time.timeScale = 1f;

        int stageStartRunCoins = PlayerPrefs.GetInt("StageStartRunCoins", 0);

        PlayerPrefs.SetInt("ChapterRunCoins", stageStartRunCoins);
        PlayerPrefs.Save();

        GameManager.Instance.GoToScene(SceneManager.GetActiveScene().name);
    }

    public void BackToChapterSelect()
    {
        Time.timeScale = 1f;
       GameManager.Instance.GoToScene("ChapterSelect");
    }

    public void ClearChapter()
{
    Time.timeScale = 1f;

    SaveManager.Instance.AddCoins(runCoins);

    PlayerPrefs.DeleteKey("CurrentChapterIndex");
    PlayerPrefs.DeleteKey("CurrentStageIndex");
    PlayerPrefs.DeleteKey("ChapterRunCoins");
    PlayerPrefs.DeleteKey("ChapterStartCoins");
    PlayerPrefs.DeleteKey("StageStartRunCoins");
    PlayerPrefs.Save();

    int currentIndex = GameManager.Instance.selectedChapter.chapterIndex;
    AnalyticsManager.I.CompleteLevel(
    "Chapter_" + currentIndex);
    SaveManager.Instance.UnlockChapter(currentIndex + 1);

    // แสดง Quest Complete + เล่นเพลง
    if (GameplayUI.Instance != null)
    {
        GameplayUI.Instance.ShowQuestComplete();
    }
}
}
using UnityEngine;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;

    [Header("Spawn Settings")]
    public float spawnDelay = 0.3f;
    public float nextWaveDelay = 3f;

    [Header("Effects")]
    public GameObject spawnEffectPrefab;
    public float spawnEffectDelay = 0.4f;

    [Header("Boss Warning")]
    public float bossWarningTime = 3f;

    private ChapterData chapter;
    private int currentStageIndex = 0;
    private int currentWaveIndex = 0;
    private int aliveEnemies = 0;

    private bool isBossFight = false;
    private bool isChangingStage = false;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        chapter = GameManager.Instance.selectedChapter;

        currentStageIndex = PlayerPrefs.GetInt("CurrentStageIndex", 0);
        currentWaveIndex = 0;
        aliveEnemies = 0;
        isBossFight = false;
        isChangingStage = false;

        StartCoroutine(StartNextWaveWithCountdown());
    }

    IEnumerator StartNextWaveWithCountdown()
    {
        yield return StartCoroutine(GameplayUI.Instance.ShowCountdown(nextWaveDelay));
        StartCoroutine(StartNextWave());
    }

    IEnumerator StartNextWave()
    {
        StageData stage = chapter.stages[currentStageIndex];

        if (currentWaveIndex >= stage.waves.Length)
        {
            if (stage.hasBoss && stage.bossData != null && !isBossFight)
                StartCoroutine(BossWarningThenSpawn(stage.bossData));
            else
                CompleteStage();

            yield break;
        }

        GameplayUI.Instance.UpdateWave(currentWaveIndex + 1);

        WaveData wave = stage.waves[currentWaveIndex];

        foreach (WaveEnemyData enemyInfo in wave.enemies)
        {
            for (int i = 0; i < enemyInfo.count; i++)
            {
                StartCoroutine(SpawnEnemyWithEffect(enemyInfo.enemyData));
                yield return new WaitForSeconds(spawnDelay);
            }
        }
    }

    IEnumerator SpawnEnemyWithEffect(EnemyData enemyData)
    {
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];

        if (spawnEffectPrefab != null)
        {
            GameObject effect = Instantiate(spawnEffectPrefab, point.position, Quaternion.identity);
            Destroy(effect, 1.5f);
        }

        yield return new WaitForSeconds(spawnEffectDelay);

        SpawnEnemy(enemyData, point.position);
    }

    private void SpawnEnemy(EnemyData enemyData, Vector3 position)
    {
        GameObject enemyObj = Instantiate(enemyData.enemyPrefab, position, Quaternion.identity);

        Enemy enemy = enemyObj.GetComponent<Enemy>();

        if (enemy != null)
            enemy.Setup(enemyData);

        aliveEnemies++;
    }

    IEnumerator BossWarningThenSpawn(EnemyData bossData)
    {
        isBossFight = true;

        GameplayUI.Instance.ShowBossWarning(true);

        yield return new WaitForSeconds(bossWarningTime);

        GameplayUI.Instance.ShowBossWarning(false);
        GameplayUI.Instance.UpdateWave("Boss");

        StartCoroutine(SpawnEnemyWithEffect(bossData));
    }

    public void EnemyDefeated()
    {
        if (isChangingStage) return;

        aliveEnemies--;

        if (aliveEnemies <= 0)
        {
            if (isBossFight)
            {
                CompleteStage();
            }
            else
            {
                currentWaveIndex++;
                StartCoroutine(StartNextWaveWithCountdown());
            }
        }
    }

    private void CompleteStage()
    {
        if (isChangingStage) return;
        isChangingStage = true;

        GameplayUI.Instance.ShowQuestComplete();

        StageData stage = chapter.stages[currentStageIndex];

        GameplayManager.Instance.AddRunCoins(stage.rewardCoins);

        PlayerPrefs.SetInt("StageStartRunCoins", GameplayManager.Instance.runCoins);

        currentStageIndex++;

        PlayerPrefs.SetInt("CurrentStageIndex", currentStageIndex);
        PlayerPrefs.Save();

        if (currentStageIndex >= chapter.stages.Length)
        {
            CompleteChapter();
        }
        else
        {
            StartCoroutine(ReturnToGameplayScene());
        }
    }

    private void CompleteChapter()
    {
        PlayerPrefs.SetInt("CurrentStageIndex", 0);
        PlayerPrefs.Save();

        GameplayManager.Instance.ClearChapter();
    }

    IEnumerator ReturnToGameplayScene()
    {
        yield return new WaitForSeconds(2f);

        Time.timeScale = 1f;
        GameManager.Instance.GoToScene("GameplayScene");
    }
}
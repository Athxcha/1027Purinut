using UnityEngine;
using TMPro;
using System.Collections;

public class GameplayUI : MonoBehaviour
{
    public static GameplayUI Instance;

    [Header("Gameplay Text")]
    public TMP_Text hpText;
    public TMP_Text coinText;
    public TMP_Text waveText;

    [Header("Countdown")]
    public TMP_Text countdownText;

    [Header("Panels")]
    public GameObject questCompletePanel;
    public GameObject bossWarningPanel;

    [Header("Boss Audio")]
    public AudioClip warningMusic;
    public AudioClip bossMusic;

    [Header("Quest Complete")]
    public AudioClip clearMusic;

    [Header("Boss Warning")]
    public float warningDuration = 3f;

    private void Awake()
    {
        Instance = this;

        if (questCompletePanel != null)
            questCompletePanel.SetActive(false);

        if (bossWarningPanel != null)
            bossWarningPanel.SetActive(false);

        if (countdownText != null)
            countdownText.gameObject.SetActive(false);
    }

    public void UpdateHP(int currentHP, int maxHP)
    {
        if (hpText != null)
            hpText.text = "HP: " + currentHP + " / " + maxHP;
    }

    public void UpdateCoin(int coin)
    {
        if (coinText != null)
            coinText.text = "Coin: " + coin;
    }

    public void UpdateWave(int wave)
    {
        if (waveText != null)
            waveText.text = "Wave: " + wave;
    }

    public void UpdateWave(string text)
    {
        if (waveText != null)
            waveText.text = "Wave: " + text;
    }

    public void ShowQuestComplete()
{
    StartCoroutine(QuestCompleteCoroutine());
}

IEnumerator QuestCompleteCoroutine()
{
    // เปิด Panel
    if (questCompletePanel != null)
        questCompletePanel.SetActive(true);

    // เล่นเพลงเคลียร์ด่าน
    if (clearMusic != null)
    {
        AudioManager.Instance.PlayBGM(clearMusic, false);

        // รอจนเพลงจบ
        yield return new WaitForSeconds(clearMusic.length);
    }

    // ไปหน้าเลือกด่าน
    GameManager.Instance.GoToScene("ChapterSelect");
}

    public IEnumerator ShowCountdown(float time)
    {
        if (countdownText == null)
            yield break;

        countdownText.gameObject.SetActive(true);

        float timer = time;

        while (timer > 0)
        {
            countdownText.text = "Next Wave: " + Mathf.CeilToInt(timer);

            timer -= Time.deltaTime;

            yield return null;
        }

        countdownText.gameObject.SetActive(false);
    }

    public void ShowBossWarning(bool show)
    {
        if (show)
        {
            StartCoroutine(BossWarningCoroutine());
        }
        else
        {
            if (bossWarningPanel != null)
                bossWarningPanel.SetActive(false);
        }
    }

    IEnumerator BossWarningCoroutine()
    {
        // เปิด Panel
        if (bossWarningPanel != null)
            bossWarningPanel.SetActive(true);

        // เล่นเพลง Warning
        AudioManager.Instance.PlayBGM(warningMusic, false);

        // รอ
        yield return new WaitForSeconds(warningDuration);

        // ปิด Panel
        if (bossWarningPanel != null)
            bossWarningPanel.SetActive(false);

        // เล่นเพลงบอส
        AudioManager.Instance.PlayBGM(bossMusic, true);
    }
}
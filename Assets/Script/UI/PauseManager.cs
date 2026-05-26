using UnityEngine;
using System.Collections;

public class PauseUI : MonoBehaviour
{
    public GameObject pausePanel;

    public string chapterSelectSceneName = "ChapterSelect";
    public string mainMenuSceneName = "MainMenu";

    [Header("Sound")]
    public AudioClip clickSound;

    private bool isPaused;

    void Start()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void OpenPause()
    {
        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ContinueGame()
    {
        SFXManager.Instance.PlaySFX(clickSound);

        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ExitToChapterSelect()
    {
        StartCoroutine(ExitChapterCoroutine());
    }

    public void ExitToMainMenu()
    {
        StartCoroutine(ExitMenuCoroutine());
    }

    IEnumerator ExitChapterCoroutine()
    {
        Time.timeScale = 1f;

        SFXManager.Instance.PlaySFX(clickSound);

        yield return new WaitForSeconds(0.15f);

        GameManager.Instance.GoToScene(chapterSelectSceneName);
    }

    IEnumerator ExitMenuCoroutine()
    {
        Time.timeScale = 1f;

        SFXManager.Instance.PlaySFX(clickSound);

        yield return new WaitForSeconds(0.15f);

        GameManager.Instance.GoToScene(mainMenuSceneName);
    }
}
using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    public void NewGame()
    {
        SaveManager.Instance.NewGame();

        GameManager.Instance.selectedChapter =
            GameManager.Instance.chapters[0];

        GameManager.Instance.GoToScene("ChapterSelect");
    }

    public void ContinueGame()
{
    int savedChapterIndex =
        SaveManager.Instance.Data.lastChapterIndex;

    ChapterData targetChapter = null;

    foreach (ChapterData chapter in GameManager.Instance.chapters)
    {
        if (chapter.chapterIndex == savedChapterIndex)
        {
            targetChapter = chapter;
            break;
        }
    }

    // ถ้าไม่เจอ ใช้ chapter แรก
    if (targetChapter == null)
    {
        targetChapter = GameManager.Instance.chapters[0];
    }

    GameManager.Instance.selectedChapter = targetChapter;

    GameManager.Instance.GoToScene("ChapterSelect");
}
    public void OpenShop()
    {
        GameManager.Instance.GoToScene("Shop");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
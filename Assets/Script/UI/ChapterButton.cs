using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChapterButton : MonoBehaviour
{
    public ChapterData chapterData;

    public TMP_Text chapterNameText;
    public Button button;
    public GameObject lockedPanel;

    void Start()
    {
        RefreshButton();
    }

    public void RefreshButton()
    {
        if (chapterData == null)
        {
            Debug.LogError("No ChapterData on " + gameObject.name);
            return;
        }

        if (chapterNameText != null)
            chapterNameText.text = chapterData.chapterName;

        if (button == null)
            button = GetComponent<Button>();

        bool unlocked = SaveManager.Instance.IsChapterUnlocked(chapterData.chapterIndex);

        button.interactable = unlocked;

        if (lockedPanel != null)
            lockedPanel.SetActive(!unlocked);
    }

    public void SelectChapter()
{
    if (!SaveManager.Instance.IsChapterUnlocked(chapterData.chapterIndex))
        return;

    GameManager.Instance.SelectChapter(chapterData);
    SaveManager.Instance.SetLastChapter(chapterData.chapterIndex);
    
    PlayerPrefs.SetInt("CurrentStageIndex", 0);
    PlayerPrefs.SetInt("ChapterStartCoins", SaveManager.Instance.Data.coins);
    PlayerPrefs.SetInt("ChapterRunCoins", 0);
    PlayerPrefs.Save();

    GameManager.Instance.GoToScene("GameplayScene");
}
}
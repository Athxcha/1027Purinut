using UnityEngine;

public class ChapterSelectManager : MonoBehaviour
{
    public string backSceneName = "MainMenu";

    public AudioClip clickSound;

    public void BackToMenu()
    {
        StartCoroutine(BackCoroutine());
    }

    System.Collections.IEnumerator BackCoroutine()
    {
        // เล่นเสียงปุ่ม
        SFXManager.Instance.PlaySFX(clickSound);

        // รอให้เสียงเล่นก่อน
        yield return new WaitForSeconds(0.15f);

        // เปลี่ยน Scene
        GameManager.Instance.GoToScene(backSceneName);
    }
}
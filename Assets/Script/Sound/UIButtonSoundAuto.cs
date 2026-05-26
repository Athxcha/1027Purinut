using UnityEngine;
using UnityEngine.UI;

public class UIButtonSoundAuto : MonoBehaviour
{
    public AudioClip clickSound;

    private void Start()
    {
        Button[] buttons = FindObjectsOfType<Button>();

        foreach (Button btn in buttons)
        {
            btn.onClick.AddListener(() =>
            {
                SFXManager.Instance.PlaySFX(clickSound);
            });
        }
    }
}
using UnityEngine;

public class SceneBGM : MonoBehaviour
{
    public AudioClip bgm;

    private void Start()
    {
        AudioSource audio = AudioManager.Instance.bgmSource;

        audio.clip = bgm;
        audio.loop = true;
        audio.Play();

        Debug.Log("PLAY MUSIC");
    }
}
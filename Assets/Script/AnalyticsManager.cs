using UnityEngine;
using Unity.Services.Analytics;

public class AnalyticsManager : MonoBehaviour
{
    public static AnalyticsManager I;

    private float levelStartTime;

    private void Awake()
    {
        if (I == null)
        {
            I = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // เริ่มด่าน
    public void StartLevel(string levelName)
    {
        levelStartTime = Time.time;

        CustomEvent startEvent = new CustomEvent("level_start")
        {
            { "level_name", levelName }
        };

        AnalyticsService.Instance.RecordEvent(startEvent);

        Debug.Log("Start Level: " + levelName);
    }

    // ผ่านด่าน
    public void CompleteLevel(string levelName)
    {
        float playTime = Time.time - levelStartTime;

        CustomEvent completeEvent = new CustomEvent("level_complete")
        {
            { "level_name", levelName },
            { "play_time", playTime }
        };

        AnalyticsService.Instance.RecordEvent(completeEvent);

        Debug.Log("Complete Level: " + levelName);
        Debug.Log("Play Time: " + playTime);
    }

    // ซื้อ Character
    public void TrackCharacterPurchase(string characterId, int price)
    {
        CustomEvent purchaseEvent =
            new CustomEvent("character_purchase")
        {
            { "character_id", characterId },
            { "price", price }
        };

        AnalyticsService.Instance.RecordEvent(purchaseEvent);

        Debug.Log("Character Purchased: " + characterId);
    }
}
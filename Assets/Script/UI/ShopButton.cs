using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ShopButton : MonoBehaviour
{
    public CharacterData characterData;

    public TMP_Text priceText;
    public Button actionButton;

    [Header("Warning UI")]
    public Image notEnoughImage;
    public float showTime = 1.2f;

    private Coroutine warningCoroutine;

    private void Start()
    {
        if (notEnoughImage == null)
        {
            GameObject obj = GameObject.Find("NotEnough");

            if (obj != null)
                notEnoughImage = obj.GetComponent<Image>();
        }

        actionButton.onClick.AddListener(OnClickButton);

        Refresh();
    }

    void Refresh()
    {
        bool unlocked =
            GameManager.Instance.IsCharacterUnlocked(characterData.characterId);

        bool selected =
            GameManager.Instance.selectedCharacter == characterData;

        // ใช้อยู่
        if (selected)
        {
            priceText.text = "SELECTED";
        }
        // ซื้อแล้ว
        else if (unlocked)
        {
            priceText.text = "USE";
        }
        // ยังไม่มี
        else
        {
            priceText.text = characterData.price + " COINS";
        }
    }

   public void OnClickButton()
    {
        bool wasUnlocked =
            GameManager.Instance.IsCharacterUnlocked(
                characterData.characterId
            );

        bool success =
            GameManager.Instance.BuyOrSelectCharacter(characterData);

        // เงินไม่พอ
        if (!success)
        {
            ShowNotEnoughMoney();
            return;
        }

        // ซื้อใหม่สำเร็จ
        if (!wasUnlocked)
        {
            AnalyticsManager.I.TrackCharacterPurchase(
                characterData.characterId,
                characterData.price
            );
        }

        ShopUI shopUI = FindFirstObjectByType<ShopUI>();

        if (shopUI != null)
            shopUI.UpdateCoinText();

        Refresh();
    }

    void ShowNotEnoughMoney()
    {
        if (notEnoughImage == null)
        {
            Debug.LogError("หา Image ชื่อ NotEnough ไม่เจอ");
            return;
        }

        if (warningCoroutine != null)
            StopCoroutine(warningCoroutine);

        warningCoroutine = StartCoroutine(ShowWarning());
    }

    IEnumerator ShowWarning()
    {
        notEnoughImage.gameObject.SetActive(true);

        notEnoughImage.transform.SetAsLastSibling();

        yield return new WaitForSeconds(showTime);

        notEnoughImage.gameObject.SetActive(false);
    }
}
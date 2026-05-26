using UnityEngine;
using TMPro;

public class ShopUI : MonoBehaviour
{
    public TMP_Text coinText;

    private void Start()
    {
        UpdateCoinText();
    }

    public void UpdateCoinText()
    {
        coinText.text = "Coin: " + GameManager.Instance.Coins;
    }

    public void BackToMenu()
    {
        GameManager.Instance.GoToScene("MainMenu");
    }
}
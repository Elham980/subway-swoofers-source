using TMPro;
using UnityEngine;

public class CoinCounter : MonoBehaviour
{
    public TMP_Text coinText;

    private int coinCount = 0;

    private void Start()
    {
        UpdateCoinText();
    }

    public void AddCoin()
    {
        coinCount++;
        UpdateCoinText();
    }

    public void ResetCoins()
    {
        coinCount = 0;
        UpdateCoinText();
    }

    private void UpdateCoinText()
    {
        coinText.text = "Coins: " + coinCount;
    }
}
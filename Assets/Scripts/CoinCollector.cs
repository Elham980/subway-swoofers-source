using UnityEngine;

public class CoinCollector : MonoBehaviour
{
    public RewardManager rewardManager;
    public CoinCounter coinCounter;

    private void Update()
    {
        GameObject[] coins = GameObject.FindGameObjectsWithTag("Coin");

        foreach (GameObject coin in coins)
        {
            float distance = Vector3.Distance(transform.position, coin.transform.position);

            if (distance < 1.5f)
            {
                if (rewardManager != null)
                {
                    rewardManager.GiveCoinReward();
                }

                if (coinCounter != null)
                {
                    coinCounter.AddCoin();
                }

                coin.SetActive(false);
            }
        }
    }
}
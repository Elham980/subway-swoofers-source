using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    public CoinCounter coinCounter;

    private void Update()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.transform.position);

        if (distance < 1.5f)
        {
            if (coinCounter != null)
            {
                coinCounter.AddCoin();
            }

            gameObject.SetActive(false);
        }
    }
}
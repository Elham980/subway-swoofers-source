using UnityEngine;
using Unity.MLAgents;

public class RewardManager : MonoBehaviour
{
    [Header("Agent Reference")]
    public Agent agent;

    [Header("Reward Values")]
    public float coinReward = 0.25f;
    public float obstaclePenalty = -1.0f;
    public float caughtPenalty = -1.0f;
    public float survivalReward = 0.0005f;
    public float laneChangePenalty = 0f;
    public float missedCoinPenalty = -0.02f;

    [Header("Score")]
    public int coinsCollected;
    public float totalReward;

    public void ResetRewards()
    {
        coinsCollected = 0;
        totalReward = 0f;
    }

    public void GiveSurvivalReward()
    {
        AddReward(survivalReward);
    }

    public void GiveCoinReward()
    {
        coinsCollected++;
        AddReward(coinReward);
    }

    public void GiveLaneChangePenalty()
    {
        AddReward(laneChangePenalty);
    }

    public void GiveMissedCoinPenalty()
    {
        AddReward(missedCoinPenalty);
    }

    public void GiveObstaclePenalty()
{
    AddReward(obstaclePenalty);

    if (agent != null)
    {
        agent.EndEpisode();
    }
}

    public void GiveCaughtPenalty()
    {
        AddReward(caughtPenalty);

        if (agent != null)
        {
            agent.EndEpisode();
        }
    }

    private void AddReward(float amount)
    {
        if (agent == null) return;

        agent.AddReward(amount);
        totalReward += amount;
    }
}
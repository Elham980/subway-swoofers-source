using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    public PlayerMovement playerMovement;
    public RewardManager rewardManager;
    public ObstacleSpawner obstacleSpawner;
    public EndlessGround endlessGround;

    [Header("Police")]
    public Transform police;
    public float policeStartDistance = 10f;
    public float policeForwardSpeed = 8f;
    public float policeLaneFollowSpeed = 6f;
    public float catchDistance = 1.5f;

    [Header("Obstacle Slowdown")]
    public float obstacleSlowSpeed = 4f;
    public float obstacleSlowDuration = 1.5f;

    [Header("Start Settings")]
    public Vector3 playerStartPosition = new Vector3(0f, 1f, 0f);

    private bool episodeEnding;

    private void Update()
    {
        UpdatePolicePosition();
        CheckIfPoliceCaughtPlayer();
    }

    public void ResetEnvironment()
{
    CoinCounter coinCounter = GetComponent<CoinCounter>();
    if (coinCounter != null)
    {
        coinCounter.ResetCoins();
    }
    episodeEnding = false;

    if (rewardManager != null)
    {
        rewardManager.ResetRewards();
    }

    // Reset ground BEFORE resetting player
    if (endlessGround != null)
    {
        endlessGround.ResetGround();
    }

    // Make sure physics updates the ground collider positions
    Physics.SyncTransforms();

    // Reset player above the middle lane
    if (playerMovement != null)
    {
        Vector3 safeStartPosition = new Vector3(
            playerMovement.GetLaneX(1),
            playerStartPosition.y,
            playerStartPosition.z
        );

        playerMovement.ResetPlayer(safeStartPosition);
    }

    // Reset spawner after ground/player reset
    if (obstacleSpawner != null)
    {
        obstacleSpawner.ResetSpawner(playerStartPosition.z);
    }

    if (police != null && playerMovement != null)
    {
        police.position = new Vector3(
            playerMovement.transform.position.x,
            playerMovement.transform.position.y,
            playerMovement.transform.position.z - policeStartDistance
        );
    }

    Physics.SyncTransforms();
}

    public void PlayerHitObstacle()
    {
        if (rewardManager != null)
        {
            rewardManager.GiveObstaclePenalty();
        }

        if (playerMovement != null)
        {
            playerMovement.SlowDown(obstacleSlowSpeed, obstacleSlowDuration);
        }
    }

    private void UpdatePolicePosition()
    {
        if (police == null || playerMovement == null) return;

        Transform player = playerMovement.transform;

        Vector3 policePosition = police.position;

        // Police moves forward at its own constant speed.
        policePosition.z += policeForwardSpeed * Time.deltaTime;

        // Police slowly follows the player's lane, but does not teleport.
        policePosition.x = Mathf.MoveTowards(
            policePosition.x,
            player.position.x,
            policeLaneFollowSpeed * Time.deltaTime
        );

        policePosition.y = playerStartPosition.y;

        police.position = policePosition;

        police.LookAt(new Vector3(
            player.position.x,
            police.position.y,
            player.position.z
        ));
    }

    private void CheckIfPoliceCaughtPlayer()
    {
        if (episodeEnding) return;
        if (police == null || playerMovement == null || rewardManager == null) return;

        float distance = playerMovement.transform.position.z - police.position.z;

        if (distance <= catchDistance)
        {
            episodeEnding = true;
            rewardManager.GiveCaughtPenalty();
        }
    }
}
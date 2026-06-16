using UnityEngine;

public class ObstacleDetector : MonoBehaviour
{
    [Header("References")]
    public PlayerMovement playerMovement;
    public RewardManager rewardManager;
    public GameManager gameManager;

    [Header("Detection Settings")]
    public float lookAheadDistance = 30f;
    public float rayHeight = 1f;
    public LayerMask obstacleLayer;
    public LayerMask coinLayer;

    private void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("Obstacle"))
    {
        Debug.Log(
            "Player hit obstacle: " + other.gameObject.name +
            " | Position: " + other.transform.position +
            " | Bounds Center: " + other.bounds.center +
            " | Bounds Size: " + other.bounds.size,
            other.gameObject
        );

        if (gameManager != null)
        {
            gameManager.PlayerHitObstacle();
        }
        else if (rewardManager != null)
        {
            rewardManager.GiveObstaclePenalty();
        }

        other.gameObject.SetActive(false);
    }
}
    public float GetNearestObstacleDistanceNormalized(int lane)
    {
        return GetNearestObjectDistanceNormalized(lane, obstacleLayer);
    }

    public float GetNearestCoinDistanceNormalized(int lane)
    {
        return GetNearestObjectDistanceNormalized(lane, coinLayer);
    }

    private float GetNearestObjectDistanceNormalized(int lane, LayerMask layerMask)
    {
        float laneX = playerMovement.GetLaneX(lane);

        Vector3 origin = new Vector3(
            laneX,
            transform.position.y + rayHeight,
            transform.position.z
        );

        if (Physics.Raycast(
            origin,
            Vector3.forward,
            out RaycastHit hit,
            lookAheadDistance,
            layerMask,
            QueryTriggerInteraction.Collide))
        {
            return hit.distance / lookAheadDistance;
        }

        return 1f;
    }
    

    private void OnDrawGizmosSelected()
    {
        if (playerMovement == null) return;

        Gizmos.color = Color.red;

        for (int lane = 0; lane < 3; lane++)
        {
            float laneX = playerMovement.GetLaneX(lane);

            Vector3 origin = new Vector3(
                laneX,
                transform.position.y + rayHeight,
                transform.position.z
            );

            Gizmos.DrawLine(origin, origin + Vector3.forward * lookAheadDistance);
        }
    }
}
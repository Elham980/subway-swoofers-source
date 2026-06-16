using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;

public class RunnerAgent : Agent
{
    [Header("References")]
    public PlayerMovement playerMovement;
    public ObstacleDetector obstacleDetector;
    public RewardManager rewardManager;
    public GameManager gameManager;
    public Transform police;

    [Header("Observation Settings")]
    public float maxPoliceDistance = 12f;
    public float maxForwardSpeed = 20f;

    public override void Initialize()
    {
        if (rewardManager != null)
        {
            rewardManager.agent = this;
        }
    }

    public override void OnEpisodeBegin()
    {
        gameManager.ResetEnvironment();
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        // Current lane: -1, 0, or 1.
        sensor.AddObservation(playerMovement.CurrentLaneNormalized);

        // Grounded state.
        sensor.AddObservation(playerMovement.IsGrounded ? 1f : 0f);

        // Forward speed.
        sensor.AddObservation(playerMovement.forwardSpeed / maxForwardSpeed);

        // Obstacle distances for left, middle, right lanes.
        for (int lane = 0; lane < 3; lane++)
        {
            sensor.AddObservation(
                obstacleDetector.GetNearestObstacleDistanceNormalized(lane)
            );
        }

        // Coin distances for left, middle, right lanes.
        for (int lane = 0; lane < 3; lane++)
        {
            sensor.AddObservation(
                obstacleDetector.GetNearestCoinDistanceNormalized(lane)
            );
        }

        // Police distance behind the player.
        if (police != null)
        {
            float policeDistance = transform.position.z - police.position.z;
            sensor.AddObservation(Mathf.Clamp01(policeDistance / maxPoliceDistance));
        }
        else
        {
            sensor.AddObservation(1f);
        }
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        int action = actions.DiscreteActions[0];

        playerMovement.ApplyAction(action);

        rewardManager.GiveSurvivalReward();

        if (action == 1 || action == 2)
        {
            rewardManager.GiveLaneChangePenalty();
        }

        if (transform.position.y < -2f)
        {
            AddReward(-1f);
            EndEpisode();
        }
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var discreteActions = actionsOut.DiscreteActions;

        discreteActions[0] = 0;

        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            discreteActions[0] = 1;
        }
        else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            discreteActions[0] = 2;
        }
        else if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W))
        {
            discreteActions[0] = 3;
        }
    }
}
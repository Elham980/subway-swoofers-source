using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Lane")]
    public float middleLaneX = 0f;
    public float laneWidth = 3f;
    public int currentLane = 1;
    public float laneSwitchSpeed = 10f;

    [Header("Running")]
    public float forwardSpeed = 6f;

    [Header("Jump")]
    public float jumpForce = 7f;
    public GroundChecker groundChecker;

    private Rigidbody rb;
    private bool isChangingLane;

    private float normalForwardSpeed;
    private Coroutine slowDownRoutine;

    public bool IsGrounded => groundChecker != null && groundChecker.IsGrounded;
    public float CurrentLaneNormalized => currentLane - 1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        normalForwardSpeed = forwardSpeed;
    }

    private void FixedUpdate()
    {
        MoveForwardAndTowardLane();
    }

    private void MoveForwardAndTowardLane()
    {
        float targetX = GetLaneX(currentLane);

        Vector3 currentPosition = rb.position;

        float newX = Mathf.MoveTowards(
            currentPosition.x,
            targetX,
            laneSwitchSpeed * Time.fixedDeltaTime
        );

        if (Mathf.Abs(newX - targetX) < 0.05f)
        {
            newX = targetX;
            isChangingLane = false;
        }

        Vector3 nextPosition = new Vector3(
            newX,
            currentPosition.y,
            currentPosition.z + forwardSpeed * Time.fixedDeltaTime
        );

        rb.MovePosition(nextPosition);
    }

    public void ApplyAction(int action)
    {
        if (action == 1)
        {
            MoveLeft();
        }
        else if (action == 2)
        {
            MoveRight();
        }
        else if (action == 3)
        {
            Jump();
        }
    }

    private void MoveLeft()
    {
        if (isChangingLane) return;

        if (currentLane > 0)
        {
            currentLane--;
            isChangingLane = true;
        }
    }

    private void MoveRight()
    {
        if (isChangingLane) return;

        if (currentLane < 2)
        {
            currentLane++;
            isChangingLane = true;
        }
    }

    private void Jump()
    {
        Debug.Log("Jump attempted. IsGrounded = " + IsGrounded);
        if (!IsGrounded) return;

        rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
    }

    public float GetLaneX(int lane)
    {
        return middleLaneX + (lane - 1) * laneWidth;
    }

    public void SlowDown(float slowedSpeed, float duration)
    {
        if (slowDownRoutine != null)
        {
            StopCoroutine(slowDownRoutine);
        }

        slowDownRoutine = StartCoroutine(SlowDownRoutine(slowedSpeed, duration));
    }

    private IEnumerator SlowDownRoutine(float slowedSpeed, float duration)
    {
        forwardSpeed = slowedSpeed;

        yield return new WaitForSeconds(duration);

        forwardSpeed = normalForwardSpeed;
        slowDownRoutine = null;
    }
    
    public void ResetPlayer(Vector3 startPosition)
{
    StopAllCoroutines();

    currentLane = 1;
    isChangingLane = false;
    forwardSpeed = normalForwardSpeed;
    slowDownRoutine = null;

    rb.linearVelocity = Vector3.zero;
    rb.angularVelocity = Vector3.zero;

    rb.position = startPosition;
    transform.position = startPosition;

    Physics.SyncTransforms();
}
}
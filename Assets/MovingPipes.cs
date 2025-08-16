using UnityEngine;

public class MovingPipes : MonoBehaviour
{
    [Header("Movement Settings")]
    public float initialMoveSpeed = 5f; // Initial movement speed of the pipes
    public float deadZone = -45f; // The position at which the pipe will be destroyed
    [Range(0, 1)] public float speedIncreaseFactor = 0.2f; // The power factor to increase speed over time

    private float currentMoveSpeed; // Variable to hold the current movement speed
    private float timeAlive = 1f; // Time that the pipe has been alive

    // Start is called before the first frame update
    void Start()
    {
        InitializePipe();
    }

    // Update is called once per frame
    void Update()
    {
        MovePipe();
        CheckForDestruction();
        UpdateSpeed();
    }

    // Initialize the pipe's speed and alive time
    private void InitializePipe()
    {
        timeAlive = 1f;
        currentMoveSpeed = initialMoveSpeed;
    }

    // Moves the pipe to the left based on the current speed
    private void MovePipe()
    {
        transform.position += Vector3.left * currentMoveSpeed * Time.deltaTime;
    }

    // Checks if the pipe is beyond the dead zone and destroys it if true
    private void CheckForDestruction()
    {
        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }

    // Updates the speed of the pipe based on the time it has been alive
    private void UpdateSpeed()
    {
        timeAlive += Time.deltaTime;
        currentMoveSpeed = initialMoveSpeed * Mathf.Pow(timeAlive, speedIncreaseFactor);
    }
}

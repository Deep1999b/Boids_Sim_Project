using UnityEngine;

public class ObstacleAvoidance : MonoBehaviour
{
    [SerializeField] private Raycaster raycaster;

    public Vector3 DesiredDirection { get; set; } = Vector3.forward;
    public float speed = 2f;
    [SerializeField] private float smoothing = 5f;

    private Vector3 currentVelocity;

    private void Update()
    {
        Vector3 safeDirection = GetDirection();

        Vector3 targetVelocity = safeDirection * speed;
        currentVelocity = Vector3.Lerp(currentVelocity, targetVelocity, smoothing * Time.deltaTime);

        transform.position += currentVelocity * Time.deltaTime;

        if (currentVelocity.sqrMagnitude > 0.01f)
        {
            // Smoothly blend forward vector to avoid Y-axis gimbal lock spinning when swimming up/down
            transform.forward = Vector3.Slerp(transform.forward, currentVelocity.normalized, smoothing * Time.deltaTime);
        }
    }

    public Vector3 GetDirection()
    {
        // 1. Is our desired path clear? 
        // If it is, there is no obstacle in our way, just fly towards the flock!
        if (!Physics.Raycast(transform.position, DesiredDirection, raycaster.RayLength, raycaster.Mask))
        {
            return DesiredDirection;
        }

        // 2. The direct path is blocked! We need to dodge.
        // We use Sebastian's approach: loop through the spiral and pick the FIRST clear ray.
        RaycastResult[] results = raycaster.Hitresults;
        
        for (int i = 0; i < results.Length; i++)
        {
            // Because the points spiral outward from the front, the first one that doesn't hit 
            // is the smallest possible course correction needed to clear the obstacle.
            if (!results[i].hit)
            {
                return results[i].direction;
            }
        }

        // 3. If we are completely boxed in on all 500 rays, reverse direction to escape.
        return -transform.forward;
    }
}
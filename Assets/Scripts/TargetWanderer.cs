using UnityEngine;

public class TargetWanderer : MonoBehaviour
{
    [Tooltip("How often the target picks a new random direction to wander in.")]
    public float directionChangeInterval = 3f;
    
    private ObstacleAvoidance obstacleAvoidance;

    private void Awake()
    {
        obstacleAvoidance = GetComponent<ObstacleAvoidance>();
        
        // Pick a new random direction repeatedly
        InvokeRepeating(nameof(PickNewDirection), 0f, directionChangeInterval);
    }

    private void PickNewDirection()
    {
        Vector3 random = Random.insideUnitSphere;
        Vector3 newDirection = new Vector3(random.x, random.y, random.z).normalized;

        if (newDirection == Vector3.zero)
            newDirection = transform.forward;
            
        obstacleAvoidance.DesiredDirection = newDirection;
    }
}

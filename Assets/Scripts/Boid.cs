using UnityEngine;

[RequireComponent(typeof(ObstacleAvoidance))]
public class Boid : MonoBehaviour
{
    private ObstacleAvoidance obstacleAvoidance;

    private void Awake()
    {
        obstacleAvoidance = GetComponent<ObstacleAvoidance>();
    }

    private void OnEnable()
    {
        if (BoidsManager.Instance != null)
            BoidsManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        if (BoidsManager.Instance != null)
            BoidsManager.Instance.Unregister(this);
    }

    private void Update()
    {
        if (BoidsManager.Instance == null) return;

        Vector3 separation = Vector3.zero;
        Vector3 alignment = Vector3.zero;
        Vector3 cohesion = Vector3.zero;
        int neighbors = 0;
        int separationNeighbors = 0;

        foreach (Boid other in BoidsManager.Instance.Boids)
        {
            if (other == this) continue;

            Vector3 offsetToNeighbor = other.transform.position - transform.position;
            float distance = offsetToNeighbor.magnitude;

            if (distance < BoidsManager.Instance.neighborRadius && distance > 0.001f)
            {
                // Field of View check (Blind spot behind)
                float angle = Vector3.Angle(transform.forward, offsetToNeighbor);
                if (angle < BoidsManager.Instance.fieldOfView / 2f)
                {
                    alignment += other.transform.forward;
                    cohesion += other.transform.position;
                    neighbors++;

                    if (distance < BoidsManager.Instance.avoidanceRadius)
                    {
                        // Scale inversely by distance, point away from neighbor
                        separation -= (offsetToNeighbor.normalized / distance);
                        separationNeighbors++;
                    }
                }
            }
        }

        Vector3 targetForce = Vector3.zero;
        if (BoidsManager.Instance.target != null)
        {
            targetForce = (BoidsManager.Instance.target.position - transform.position).normalized;
        }

        Vector3 desiredDirection = transform.forward; // Default to moving forward

        if (neighbors > 0)
        {
            alignment = (alignment / neighbors).normalized;
            cohesion = (cohesion / neighbors - transform.position).normalized;
            
            if (separationNeighbors > 0)
            {
                separation = (separation / separationNeighbors).normalized;
            }

            // Small random noise to keep the flock organic
            Vector3 wander = Random.insideUnitSphere.normalized;

            desiredDirection = (separation * BoidsManager.Instance.separationWeight) + 
                               (alignment * BoidsManager.Instance.alignmentWeight) + 
                               (cohesion * BoidsManager.Instance.cohesionWeight) +
                               (targetForce * BoidsManager.Instance.targetWeight) +
                               (wander * BoidsManager.Instance.wanderWeight);
            
            desiredDirection.Normalize();
        }
        else if (targetForce != Vector3.zero)
        {
            Vector3 wander = Random.insideUnitSphere.normalized;
            desiredDirection = (targetForce * BoidsManager.Instance.targetWeight) + (wander * BoidsManager.Instance.wanderWeight);
            desiredDirection.Normalize();
        }

        // Pass the calculated flocking direction to the obstacle avoidance component
        obstacleAvoidance.DesiredDirection = desiredDirection;
    }
}

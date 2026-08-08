using System.Collections.Generic;
using UnityEngine;

public class BoidsManager : MonoBehaviour
{
    public static BoidsManager Instance { get; private set; }
    
    [Header("Spawning")]
    [SerializeField] private List<GameObject> boidPrefabs = new List<GameObject>();
    public int spawnCount = 50;
    [SerializeField] private float spawnRadius = 10f;

    [Header("Target Seeking")]
    public Transform target;
    public float targetWeight = 1f;

    [Header("Flocking Weights")]
    public float separationWeight = 3f; // Heavily weighted as discussed
    public float alignmentWeight = 1f;
    public float cohesionWeight = 1f;
    public float wanderWeight = 0.2f;
    
    [Header("Settings")]
    public float neighborRadius = 5f;
    public float avoidanceRadius = 2f; // distance for separation
    public float fieldOfView = 270f; // Blind spot

    public List<Boid> Boids { get; private set; } = new List<Boid>();

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        SpawnInitialBoids();
    }

    private GameObject GetBoidPrefabToSpawn()
    {
        if (boidPrefabs != null && boidPrefabs.Count > 0)
        {
            List<GameObject> validPrefabs = boidPrefabs.FindAll(p => p != null);
            if (validPrefabs.Count > 0)
            {
                return validPrefabs[Random.Range(0, validPrefabs.Count)];
            }
        }
        return null;
    }

    private void SpawnInitialBoids()
    {
        for (int i = 0; i < spawnCount; i++)
        {
            GameObject prefabToSpawn = GetBoidPrefabToSpawn();
            if (prefabToSpawn != null)
            {
                Vector3 spawnPos = transform.position + Random.insideUnitSphere * spawnRadius;
                Instantiate(prefabToSpawn, spawnPos, Random.rotation, transform);
            }
        }
    }

    public void SetSpawnCount(int newCount)
    {
        if (newCount < 1) newCount = 1;
        spawnCount = newCount;

        // If we need more boids, spawn them using random prefabs
        while (Boids.Count < spawnCount)
        {
            GameObject prefabToSpawn = GetBoidPrefabToSpawn();
            if (prefabToSpawn == null) break;

            Vector3 spawnPos = transform.position + Random.insideUnitSphere * spawnRadius;
            Instantiate(prefabToSpawn, spawnPos, Random.rotation, transform);
        }

        // If we have too many boids, destroy the excess
        while (Boids.Count > spawnCount && Boids.Count > 0)
        {
            int lastIndex = Boids.Count - 1;
            Boid boidToDestroy = Boids[lastIndex];
            Boids.RemoveAt(lastIndex);
            if (boidToDestroy != null)
            {
                Destroy(boidToDestroy.gameObject);
            }
        }
    }

    public void RestartSimulation()
    {
        // Destroy all existing boids
        Boid[] activeBoids = Boids.ToArray();
        Boids.Clear();

        foreach (var boid in activeBoids)
        {
            if (boid != null)
            {
                Destroy(boid.gameObject);
            }
        }

        // Respawn boids with random prefabs from the list
        SpawnInitialBoids();
    }

    public void Register(Boid boid)
    {
        if (!Boids.Contains(boid)) Boids.Add(boid);
    }
    
    public void Unregister(Boid boid)
    {
        if (Boids.Contains(boid)) Boids.Remove(boid);
    }
}

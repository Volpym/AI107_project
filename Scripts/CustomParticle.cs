using UnityEngine;
using System.Collections.Generic;

public class CustomParticle : MonoBehaviour
{
    [Header("Simulation Setting")]
    public int NumberOfParticles = 10;
    public int SpawnRate = 2;
    public int SpawnInterval = 2;
    public Vector3 spawnPoint = Vector3.zero;

    [Header("Forces")]
    public Vector3 gravity = new Vector3(0, -9.81f, 0);
    public float windStrength = 1.0f;
    public Vector3 windVelocity = new Vector3(1, 0, 0);

    [Header("Bouncing")]
    [Range(0f, 1f)]
    public float restitution = 0.7f;

    [Header("Bounding Box")]
    public Vector3 boundsMin = new Vector3(-10, 0, -10);
    public Vector3 boundsMax = new Vector3(10, 10, 10);

    [Header("Particles")]
    public GameObject particlePrefab;

    [Header("Central Repulsion")]
    public float repulsionStrength = 10.0f;

    class Particle
    {
        public Vector3 position;
        public Vector3 velocity;
        public GameObject visual;
    }

    private List<Particle> particles = new List<Particle>();
    private float spawnParticles = 0;
    private Particle centerParticle;

    void Start()
    {
        Vector3 center = (boundsMin + boundsMax) * 0.5f;
        centerParticle = new Particle();
        centerParticle.position = center;
        centerParticle.velocity = Vector3.zero;
    }

    void Update()
    {
        float dt = Time.deltaTime;

        spawnParticles += SpawnRate * dt * SpawnInterval;
        int needToSpawn = Mathf.FloorToInt(spawnParticles);
        spawnParticles = spawnParticles - needToSpawn;

        for (int i = 0; i < needToSpawn; ++i)
        {
            if (particles.Count < NumberOfParticles)
            {
                SpawnParticle();
            }
        }

        int spawnedParticles = particles.Count;

        for (int i = spawnedParticles - 1; i >= 0; i--)
        {
            Particle p = particles[i];

            Vector3 wind = windStrength * windVelocity;

            // push back objects from center
            Vector3 vectorFromCenter = p.position - centerParticle.position;
            float dist = vectorFromCenter.magnitude;
            if (dist > 0.001f) {
                Vector3 repellingForce = repulsionStrength * vectorFromCenter.normalized / (dist * dist);
                p.velocity += repellingForce * dt;
            }

            // Apply gravity and wind
            p.velocity += (gravity + wind) * dt;

            // Calculate next position
            p.position += p.velocity * dt;

            // AABB boundary checks and bounce
            if (p.position.x < boundsMin.x)
            {
                p.position.x = boundsMin.x;
                p.velocity.x = -p.velocity.x * restitution;
            }
            if (p.position.x > boundsMax.x)
            {
                p.position.x = boundsMax.x;
                p.velocity.x = -p.velocity.x * restitution;
            }
            if (p.position.y < boundsMin.y)
            {
                p.position.y = boundsMin.y;
                p.velocity.y = -p.velocity.y * restitution;
            }
            if (p.position.y > boundsMax.y)
            {
                p.position.y = boundsMax.y;
                p.velocity.y = -p.velocity.y * restitution;
            }
            if (p.position.z < boundsMin.z)
            {
                p.position.z = boundsMin.z;
                p.velocity.z = -p.velocity.z * restitution;
            }
            if (p.position.z > boundsMax.z)
            {
                p.position.z = boundsMax.z;
                p.velocity.z = -p.velocity.z * restitution;
            }

            if (p.visual != null)
                p.visual.transform.position = p.position;
        }
    }

    void SpawnParticle()
    {
        Particle p = new Particle();
        p.position = spawnPoint;
        Vector3 dir = Random.onUnitSphere; dir.y = Mathf.Abs(dir.y);
        float speed = Random.Range(0, 10);
        p.velocity = dir * speed;
        if (particlePrefab != null)
            p.visual = Instantiate(particlePrefab, p.position, Quaternion.identity);
        particles.Add(p);
    }
}

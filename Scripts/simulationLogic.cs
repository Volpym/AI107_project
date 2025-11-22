using UnityEngine;
using System.Collections.Generic;

public class simulationLogic : MonoBehaviour
{
    [Header("Simulation Setting")]
    public int NumberOfParticles = 10;
    public int SpawnRate = 2;
    public int SpawnInterval = 2;
    public Vector3 spawnPoint = Vector3.zero;

    [Header("Bouncing")]
    [Range(0f, 1f)]
    public float restitution = 0.7f;

    [Header("Bounding Box")]
    public GameObject SphereAABB;

    [Header("Particles")]
    public GameObject particlePrefab;
    public float particleRadius = 0.5f; // Set this to match your particle's visual size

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
    private float sphereRadius;
    private Vector3 sphereCenter;

    void Start()
    {
        // Calculate bounds from SphereAABB
        if (SphereAABB != null)
        {
            sphereCenter = SphereAABB.transform.position;
            Vector3 scale = SphereAABB.transform.localScale;
            
            // Get radius (assuming uniform scale or use max)
            sphereRadius = Mathf.Max(scale.x, scale.y, scale.z) * 0.5f;
            
            Debug.Log("Sphere Center: " + sphereCenter);
            Debug.Log("Sphere Radius (distance to wall): " + sphereRadius);
            Debug.Log("Particle Radius: " + particleRadius);
            Debug.Log("Effective collision radius: " + (sphereRadius - particleRadius));
            
            // Create center particle at sphere center
            centerParticle = new Particle();
            centerParticle.position = sphereCenter;
            centerParticle.velocity = Vector3.zero;
            centerParticle.visual = null;
        }
    }

    void Update()
    {
        float dt = Time.deltaTime;

        // Update sphere properties if it moves or scales
        if (SphereAABB != null)
        {
            sphereCenter = SphereAABB.transform.position;
            Vector3 scale = SphereAABB.transform.localScale;
            sphereRadius = Mathf.Max(scale.x, scale.y, scale.z) * 0.5f;
            
            // Update center particle position
            centerParticle.position = sphereCenter;
        }

        // Particle spawn logic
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

            // Repulsion from center
            Vector3 vectorFromCenter = p.position - centerParticle.position;
            float dist = vectorFromCenter.magnitude;
            if (dist > 0.001f)
            {
                Vector3 repellingForce = repulsionStrength * vectorFromCenter.normalized / (dist * dist);
                p.velocity += repellingForce * dt;
            }

            // Calculate next position
            p.position += p.velocity * dt;

            // Spherical boundary collision and bounce
            // Account for particle radius - the particle center can only go to (sphereRadius - particleRadius)
            Vector3 offsetFromCenter = p.position - sphereCenter;
            float distanceFromCenter = offsetFromCenter.magnitude;
            
            float effectiveRadius = sphereRadius - particleRadius;
            
            if (distanceFromCenter > effectiveRadius)
            {
                // Particle's outer edge would be outside the sphere, push it back
                Vector3 normal = offsetFromCenter.normalized;
                
                // Place particle center at the correct distance so its edge touches the sphere
                p.position = sphereCenter + normal * effectiveRadius;
                
                // Reflect velocity along the normal (bounce)
                p.velocity = Vector3.Reflect(p.velocity, -normal) * restitution;
            }

            // Update visual position
            if (p.visual != null)
                p.visual.transform.position = p.position;
        }
    }

    void SpawnParticle()
    {
        Particle p = new Particle();
        p.position = spawnPoint;
        Vector3 dir = Random.onUnitSphere;
        dir.y = Mathf.Abs(dir.y);
        float speed = Random.Range(0, 10);
        p.velocity = dir * speed;
        if (particlePrefab != null)
            p.visual = Instantiate(particlePrefab, p.position, Quaternion.identity);
        particles.Add(p);
    }

    void OnDrawGizmos()
    {
        if (SphereAABB != null)
        {
            Gizmos.color = Color.yellow;
            Vector3 center = SphereAABB.transform.position;
            Vector3 scale = SphereAABB.transform.localScale;
            float radius = Mathf.Max(scale.x, scale.y, scale.z) * 0.5f;
            Gizmos.DrawWireSphere(center, radius);
            
            // Draw the effective collision boundary
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(center, radius - particleRadius);
            
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(center, 0.5f);
        }
    }
}

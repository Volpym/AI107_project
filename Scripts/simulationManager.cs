using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject seekPrefab;    // Assign Seek prefab with Seeker script attached
    public GameObject pursuePrefab;  // Assign Pursuer prefab with PursuerV2 script attached
    public GameObject target;        // Assign your Target GameObject (with Target script attached)
    public Vector3 minBounds = new Vector3(-100, 2, -80);
    public Vector3 maxBounds = new Vector3(100, 2, 80);

    void Start()
    {
        // Generate a random spawn in bounds
        Vector3 randomSpawn = new Vector3(
            Random.Range(minBounds.x, maxBounds.x),
            minBounds.y,
            Random.Range(minBounds.z, maxBounds.z)
        );

        // Instantiate both agents at the same random location
        GameObject seekObj = Instantiate(seekPrefab, randomSpawn, Quaternion.identity);
        GameObject pursueObj = Instantiate(pursuePrefab, randomSpawn, Quaternion.identity);

        // Get target's Transform and custom Target script for manual velocity
        Transform targetTransform = target.transform;
        Target targetScript = target.GetComponent<Target>();

        // Connect the Seeker agent to the target (seeking just needs position)
        SeekerV2 seekerScript = seekObj.GetComponent<SeekerV2>();
        if (seekerScript != null)
        {
            seekerScript.target = targetTransform;
        }

        // Connect the Pursuer agent to the target

        PursuerV2 pursuerScript = pursueObj.GetComponent<PursuerV2>();
        if (pursuerScript != null && targetScript != null)
        {
            pursuerScript.target = target.transform;
            pursuerScript.targetScript = targetScript; // Pass reference, not velocity value!
        }

    }
}
